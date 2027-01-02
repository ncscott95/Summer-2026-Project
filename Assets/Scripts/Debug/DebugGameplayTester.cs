#if UNITY_EDITOR
using UnityEngine;

public class DebugGameplayTester : MonoBehaviour
{
    [SerializeField] private bool _loadLevelOnStart = true;
    [SerializeField] private LevelRegion _region;
    [SerializeField] private int _levelIndex;
    
    void Start()
    {
        if (!_loadLevelOnStart)
        {
            LevelManager.Instance.LoadLevel(new LevelData());
            return;
        }

        LevelData levelData = LevelDatabase.Instance.GetLevelListByRegion(_region).Levels[_levelIndex];
        if (levelData != null) LevelManager.Instance.LoadLevel(levelData);
    }
}
#endif
