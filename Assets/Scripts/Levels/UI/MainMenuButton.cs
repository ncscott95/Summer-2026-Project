using UnityEngine;

public class MainMenuButton : Button
{
    public void OnButtonClick()
    {
        SceneLoader.Instance.LoadScene(SceneIndex.LevelSelect);
    }
}
