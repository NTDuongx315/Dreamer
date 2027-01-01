using UnityEngine;

public class UI_DeathScreen : MonoBehaviour
{
    public void GoToBaseBTN()
    {
        GameManager.instance.ChangeScene("Level 0", RespawnType.Nonspecific);
    }

    public void GoToCheckpointBTN()
    {
        GameManager.instance.RestartScene();
    }

    public void GoToMainMenuBTN()
    {
        GameManager.instance.ChangeScene("Main Menu", RespawnType.Nonspecific);
    }
}
