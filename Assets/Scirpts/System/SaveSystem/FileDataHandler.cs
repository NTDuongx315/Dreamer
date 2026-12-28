using System;
using System.IO;
using UnityEngine;

public class FileDataHandler
{
    public string fullPath;
    private bool encryptData;
    private string codeWord = "NTDuongx";
    public FileDataHandler(string dataDirPath, string dataFilePath,bool encryptData)
    {
        fullPath = Path.Combine(dataDirPath, dataFilePath);
        this.encryptData = encryptData;
    }

    public void SaveData(GameData gameData)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)); //create diractory if it does not exist

            string dataToSave = JsonUtility.ToJson(gameData, true); //convert GameData to JSON file
            
            if(encryptData)
                dataToSave = EncryptDecrypt(dataToSave);

            using (FileStream stream = new FileStream(fullPath, FileMode.Create)) //open/create a file itself
            {
                using (StreamWriter writer = new StreamWriter(stream)) //write the JSON text to the file
                {
                    writer.Write(dataToSave);
                }
            }
        }

        catch (Exception e)
        {
            //log any error that happens
            Debug.LogError("Error on trying to save data to file: " + fullPath + "\n" + e);
        }
    }

    public GameData LoadData()
    {
        GameData loadData = null;
        //check if file exist
        if (File.Exists(fullPath))
        {
            try
            {
                string dataLoad = "";
                //open file's text content
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {   //read file
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataLoad = reader.ReadToEnd();
                    }
                }
                
                if(encryptData)
                    dataLoad = EncryptDecrypt(dataLoad);
                //convert the JSON string back into a GameData object
                loadData = JsonUtility.FromJson<GameData>(dataLoad);
            }
            catch (Exception e)
            {
                Debug.LogError("Error on trying to save data to file: " + fullPath + "\n" + e);
            }
        }
        
        return loadData;
    }

    public void DeleteData()
    {
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public string EncryptDecrypt(string data)
    {
        string modifiedData = "";
        for (int i = 0; i < data.Length; i++)
        {
            modifiedData += (char)(data[i] ^ codeWord[i % codeWord.Length]);
        }
        return modifiedData;
    }
}
