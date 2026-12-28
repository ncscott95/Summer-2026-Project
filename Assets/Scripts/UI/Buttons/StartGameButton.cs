using UnityEngine;

public class StartGameButton : Button
{
    public void OnButtonClick()
    {
        SceneLoader.Instance.LoadScene(SceneIndex.LevelSelect);
    }
}
