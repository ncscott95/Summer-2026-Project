using UnityEngine;

public class ReplayLevelButton : MonoBehaviour
{
    public void OnButtonClick()
    {
        GameManager.Instance.StartGameplayLevel(GameManager.Instance.CurrentLevelData);
    }
}
