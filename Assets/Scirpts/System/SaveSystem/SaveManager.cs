using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;
    
    private FileDataHandler dataHandler;
    private GameData gameData;
    private List<ISaveable> allSavables;
    
    [SerializeField] private string fileName = "dreamer.json";
    [SerializeField] private bool encryptData = true;

    private void Awake()
    {
        instance = this;
    }

    //function with IEnumerator will automatically start with unity
    private IEnumerator Start() //find any same component and load the save data
    {
        Debug.Log(Application.persistentDataPath);
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        allSavables = FindISaveables();

        yield return null;
        LoadGame();
    }

    private void LoadGame()
    {
        gameData = dataHandler.LoadData();
        if (gameData == null)
        {
            Debug.Log("No save data found, creating new save");
            gameData = new GameData();
            return;
        }

        foreach(var saveable in allSavables)
            saveable.LoadData(gameData);
    }

    public void SaveGame()
    {
        foreach(var saveable in allSavables)
            saveable.SaveData(ref gameData);
        
        dataHandler.SaveData(gameData);
    }

    public GameData GetGameData() => gameData;

    [ContextMenu("Delete Save Data")]
    public void DeleteSaveData()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        dataHandler.DeleteData();
        
        LoadGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
    
    private List<ISaveable> FindISaveables()
    {
        return
            FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<ISaveable>().ToList();
    }
}
