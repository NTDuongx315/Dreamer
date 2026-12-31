using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Object_Portal : MonoBehaviour, ISaveable //main idea is use some item to make up the portal that auto lead to base
{
    public static Object_Portal instance;
    
    public bool isActive {get; private set;}
    [SerializeField] private Vector2 defaulPosition; //the position of the portal that always appear in the base
    [SerializeField] private string townSceneName = "Level 0";
    
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private bool canBeTriggered;
    
    private string currentSceneName;
    private string returnSceneName;
    private bool returnFromBase;

    private void Awake()
    {
        instance = this;
        currentSceneName = SceneManager.GetActiveScene().name;
        transform.position = new Vector3(9999, 9999); //hide by default
    }

    public void ActivatePortal(Vector3 position, int facingDir = 1)
    {
        isActive = true;
        transform.position = position;
        SaveManager.instance.GetGameData().inScenePortals.Clear();

        if (facingDir == -1)
            transform.Rotate(0, 180, 0);
    }

    public void DisableIfNeeded() //if player just return the scene from the base, the journey continue and the portal disappear
    {
        if (returnFromBase == false)//else player just use portal to get back to the base so just return;
            return;
        
        SaveManager.instance.GetGameData().inScenePortals.Remove(currentSceneName);
        isActive = false;
        transform.position = new Vector3(9999, 9999);
    }

    private void UseTeleport()
    {
        string destinationScene = InTown() ? returnSceneName : townSceneName;
        GameManager.instance.ChangeScene(destinationScene, RespawnType.Portal);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canBeTriggered == false) return;
        UseTeleport();
    }

    private void OnTriggerExit2D(Collider2D other) => canBeTriggered = true;

    public void SetTrigger(bool trigger) => canBeTriggered = trigger;

    public Vector3 GetPosition() => respawnPoint != null ? respawnPoint.position : transform.position;

    private bool InTown() => currentSceneName == townSceneName;
    
    public void LoadData(GameData data)
    {
        if (InTown() && data.inScenePortals.Count > 0) //if player is back to the base and there are portal in another scene
        {
            transform.position = defaulPosition;
            isActive = true;
        }
        
        else if (data.inScenePortals.TryGetValue(currentSceneName, out Vector3 portalPosition)) //if player is place a portal in the currentscene but not go through it but continue his journey
        {
            transform.position = portalPosition;
            isActive = true;
        }

        returnFromBase = data.returnFromBase;
        returnSceneName = data.portaldestinationSceneName;
    }

    public void SaveData(ref GameData data)
    {
        data.returnFromBase = InTown();
        
        if (isActive && InTown() == false)
        {
            data.inScenePortals[currentSceneName] = transform.position;
            data.portaldestinationSceneName = currentSceneName; //when exit the current scene, save the name of the current scene to this var in order to remember name of the scene that was last
        }
        else
        {
            data.inScenePortals.Remove(currentSceneName);
        }
    }
}
