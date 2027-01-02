using System.Collections;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    public LevelData CurrentLevelData { get; private set; }
    public SaveData SaveData { get; private set; }

    public override void Awake()
    {
        base.Awake();

        SaveData = new SaveData();
    }

    void Start()
    {
        SceneLoader.Instance.LoadScene(SceneIndex.Title);
    }

    public void StartGameplayLevel(LevelData levelData)
    {
        CurrentLevelData = levelData;
        StartCoroutine(LoadGameplayLevelCoroutine(levelData));
    }

    private IEnumerator LoadGameplayLevelCoroutine(LevelData levelData)
    {
        yield return SceneLoader.Instance.LoadScene(SceneIndex.Gameplay);
        LevelManager.Instance.LoadLevel(levelData);
    }
}
