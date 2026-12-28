using UnityEngine;

public class ReplayLevelButton : Button
{
    public void OnButtonClick()
    {
        GameManager.Instance.StartGameplayLevel(GameManager.Instance.CurrentLevelData);
    }
}
