using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, ISaveable
{
    public static GameManager instance;
    private Vector3 lastPlayerPosition;

    // private string lastScenePlayed;
    // A new game skips LoadData, so Play needs a destination from the start.
    private const string FirstScene = "Level 0";
    private string lastScenePlayed = FirstScene;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    //public void SetLastPlayerPosition(Vector3 position) => lastPlayerPosition = position;

    public void ContinuePlay()
    {
        ChangeScene(lastScenePlayed, RespawnType.Nonspecific);
    }

    public void RestartScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        ChangeScene(sceneName, RespawnType.Nonspecific);
    }

    public void ChangeScene(string sceneName, RespawnType respawnType)
    {
        SaveManager.instance.SaveGame();
        
        Time.timeScale = 1;
        StartCoroutine(ChangeSceneCo(sceneName, respawnType));
    }

    private IEnumerator ChangeSceneCo(string sceneName, RespawnType respawnType)
    {
        yield return new WaitForSeconds(1);
        
        SceneManager.LoadScene(sceneName);

        
        yield return new WaitForSeconds(0.2f);
        
        Player player = Player.instance;

        if (player == null) yield break;
        
        Vector3 position = GetNewPlayerPosition(respawnType);
        
        if(position != Vector3.zero)
            Player.instance.TeleportPlayer(position);
    }

    private Vector3 GetNewPlayerPosition(RespawnType type)
    {
        if (type == RespawnType.Portal)
        {
            Object_Portal portal = Object_Portal.instance;
            
            Vector3 position = portal.GetPosition();

            portal.SetTrigger(false); //set cantriggered to false so only when player walk out of the trigger2d so the cantriggered be true again. avoid
            portal.DisableIfNeeded();
            return position;
        }
        
        if (type == RespawnType.Nonspecific)
        {
            var data = SaveManager.instance.GetGameData();
            var checkPoints = FindObjectsByType<Object_Checkpoint>(FindObjectsSortMode.None);
            var unlockedCheckpoints = checkPoints
                .Where(cp => data.unlockCheckpoints.TryGetValue(cp.getCheckpointId(), out bool unlocked) && unlocked)
                .Select(cp => cp.GetPosition())
                .ToList(); //find all unlockedCheckpoints add to a list

            var enterWaypoints = FindObjectsByType<Object_Waypoint>(FindObjectsSortMode.None)
                .Where(wp => wp.GetWaypointType() == RespawnType.Enter)
                .Select(wp => wp.GetPositionAndGetTriggerFalse())
                .ToList(); //find all enterWaypoints add to a list

            var selectedPosition = unlockedCheckpoints.Concat(enterWaypoints).ToList(); //combine 2 lists into one
            
            if(selectedPosition.Count == 0)
                return Vector3.zero;

            return selectedPosition.OrderBy(position => Vector3.Distance(position, lastPlayerPosition))
                .First(); //sort the overall list by order of distance from the checkpoint and the lastDeathPosition, pick the first one in the list which is the closest
        }

        return GetWaypointPosition(type);
    }

    private Vector3 GetWaypointPosition(RespawnType type)
    {
        var waypoint = FindObjectsByType<Object_Waypoint>(FindObjectsSortMode.None);

        foreach (var point in waypoint )
        {
            if (point.GetWaypointType() == type)
                return point.GetPositionAndGetTriggerFalse();
        }
        
        return Vector3.zero;
    }

    public void LoadData(GameData data)
    {
        lastScenePlayed = data.lastScenePlayed;
        lastPlayerPosition = data.lastPlayerPosition;

        if (string.IsNullOrEmpty(lastScenePlayed))
            // lastScenePlayed = "Level 0";
            lastScenePlayed = FirstScene;
    }

    public void SaveData(ref GameData data)
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Main Menu") return;

        data.lastPlayerPosition = Player.instance.transform.position;
        data.lastScenePlayed = currentScene;
    }
}
