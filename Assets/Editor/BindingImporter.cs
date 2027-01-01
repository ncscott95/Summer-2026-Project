using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class BindingImporter : EditorWindow
{
    private string _sheetUrl = "https://docs.google.com/spreadsheets/d/1fxdsfb5c-fsNA_464f_SQK5uAzztmi_CekzrW8lMcHQ/edit?gid=879119331#gid=879119331";

    private string _outputPath = "Assets/Resources/BindingGraph.json";

    [MenuItem("Tools/Rope Dart/Binding Importer")]
    public static void ShowWindow()
    {
        GetWindow<BindingImporter>("Binding Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Rope Dart Binding Importer (Google Sheets)", EditorStyles.boldLabel);

        EditorGUILayout.Space();

        _sheetUrl = EditorGUILayout.TextField("Google Sheet URL", _sheetUrl);
        _outputPath = EditorGUILayout.TextField("Output JSON Path", _outputPath);

        EditorGUILayout.Space();

        if (GUILayout.Button("Fetch & Convert to JSON"))
        {
            SyncFromGoogleSheets();
        }
    }

    private async void SyncFromGoogleSheets()
    {
        try
        {
            string sheetId = "";
            string gid = "0";

            Match idMatch = Regex.Match(_sheetUrl, @"/d/([a-zA-Z0-9-_]+)");
            if (idMatch.Success) sheetId = idMatch.Groups[1].Value;

            Match gidMatch = Regex.Match(_sheetUrl, @"[#&]gid=([0-9]+)");
            if (gidMatch.Success) gid = gidMatch.Groups[1].Value;

            if (string.IsNullOrEmpty(sheetId))
            {
                EditorUtility.DisplayDialog("Error", "Could not find a valid Spreadsheet ID in the URL.", "OK");
                return;
            }

            string exportUrl = $"https://docs.google.com/spreadsheets/d/{sheetId}/export?format=csv&gid={gid}";

            EditorUtility.DisplayProgressBar("Downloading", "Fetching data from Google Sheets...", 0.5f);

            using (HttpClient client = new HttpClient())
            {
                string csvText = await client.GetStringAsync(exportUrl);
                EditorUtility.ClearProgressBar();
                ConvertCSVData(csvText);
            }
        }
        catch (Exception ex)
        {
            EditorUtility.ClearProgressBar();
            EditorUtility.DisplayDialog("Download Error", $"Failed to fetch data from Google Sheets.\n\nMake sure the sheet is set to 'Anyone with the link can view'.\n\nError: {ex.Message}", "OK");
            Debug.LogError(ex);
        }
    }

    private void ConvertCSVData(string csvText)
    {
        try
        {
            string[] lines = csvText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            List<BindingGraphNode> nodes = new List<BindingGraphNode>();
            BindingGraphNode currentNode = null;

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] columns = SplitCsvLine(line);
                if (columns.Length < 13) continue;

                string idString = columns[0].Trim();
                string nodeName = columns[1].Trim();

                if (!string.IsNullOrEmpty(idString) && int.TryParse(idString, out _))
                {
                    currentNode = new BindingGraphNode
                    {
                        ID = BindingGraphData.ParseNodeID(nodeName),
                        Connections = new List<BindingGraphConnection>()
                    };

                    AddConnectionIfValid(currentNode, columns);
                    nodes.Add(currentNode);
                }
                else if (nodeName == ".")
                {
                    if (currentNode != null)
                    {
                        AddConnectionIfValid(currentNode, columns);
                    }
                }
            }

            GraphWrapper wrapper = new GraphWrapper() { Nodes = nodes };
            string jsonOutput = JsonUtility.ToJson(wrapper, true);

            File.WriteAllText(_outputPath, jsonOutput);
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Success", $"Downloaded and converted successfully!\nSaved at: {_outputPath}", "OK");
        }
        catch (Exception ex)
        {
            EditorUtility.DisplayDialog("Parse Error", $"Failed to parse CSV data: {ex.Message}", "OK");
            Debug.LogError(ex);
        }
    }

    private void AddConnectionIfValid(BindingGraphNode node, string[] columns)
    {
        ConnectionID connectionID = BindingGraphData.ParseConnectionID(columns[2].Trim());
        if (connectionID == ConnectionID.Empty) return;

        BindingGraphConnection currentConnection = new BindingGraphConnection
        {
            ID = BindingGraphData.ParseConnectionID(columns[2].Trim()),
            Input = BindingGraphData.ParseInputType(columns[4].Trim()),
            UnitCost = int.TryParse(columns[5], out int totalCost) ? totalCost : 0,
            FlipsLeadAnchor = ParseBool(columns[6]),
            DefaultsToDark = ParseBool(columns[7]),
            ToNodeID = BindingGraphData.ParseNodeID(columns[8].Trim()),
            Animation = columns[10].Trim(),
            Nickname = columns[11].Trim(),
            BasePoints = int.TryParse(columns[12], out int basePoints) ? basePoints : 0,
        };

        node.Connections.Add(currentConnection);
    }

    private bool ParseBool(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        return value.Trim().Equals("TRUE", StringComparison.OrdinalIgnoreCase);
    }

    private string[] SplitCsvLine(string line)
    {
        List<string> result = new List<string>();
        bool inQuotes = false;
        string currentToken = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(currentToken);
                currentToken = "";
            }
            else
            {
                currentToken += c;
            }
        }
        result.Add(currentToken);
        return result.ToArray();
    }

    [Serializable]
    private class GraphWrapper
    {
        public List<BindingGraphNode> Nodes;
    }
}
