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
    private bool dataLoaded;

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
        UI_FadeScreen fadeScreen = FindfadeScreenUI();
        
        fadeScreen.DoFadeOut();
        yield return fadeScreen.fadeEffectCo;
        
        SceneManager.LoadScene(sceneName); //when this one activate, it loads the new scene so the fadeScreen above is no longer exist in the current scene

        dataLoaded = false; //dataLoaded is true at first(when just load to any level scene), when changeScene, the function activate SaveGame func and startCo(ChangeSceneCo) at the same frame 
        yield return null; //this accidentally jump into load scene even when the SaveGame func is not finish the last line which set dataLoaded = false
                           //because of that, this will force the dataLoaded = false also wait for 1 frame so the SaveGame funct could finish itself and continue.
        
        while (dataLoaded == false)
            yield return null;

        fadeScreen = FindfadeScreenUI(); //that's why need to reassigned
        fadeScreen.DoFadeIn();
        
        Player player = Player.instance;

        if (player == null) yield break;
        
        Vector3 position = GetNewPlayerPosition(respawnType);
        
        if(position != Vector3.zero)
            Player.instance.TeleportPlayer(position);
    }

    public UI_FadeScreen FindfadeScreenUI()
    {
        if (UI.instance != null)
            return UI.instance.fadeScreenUI;
        else
            return FindFirstObjectByType<UI_FadeScreen>();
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
        
        dataLoaded = true;
    }

    public void SaveData(ref GameData data)
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Main Menu") return;

        data.lastPlayerPosition = Player.instance.transform.position;
        data.lastScenePlayed = currentScene;
        dataLoaded = false;
    }
}
