using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public void OnStartButtonClick()
    {
        SceneLoader.Instance.LoadScene(SceneIndex.LevelSelect);
    }
}
