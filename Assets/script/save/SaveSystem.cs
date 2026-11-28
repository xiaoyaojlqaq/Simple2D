using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class SaveSystem
{
    public static event System.Action<string> SaveFailed;

    public static void SaveData(string fileName,object data)
    {
        if (data == null)
        {
            return;
        }

        try
        {
            string path = Path.Combine(Application.persistentDataPath, fileName);
            string jsonData = JsonUtility.ToJson(data);
            File.WriteAllText(path, jsonData);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("Could not save " + fileName + ": " + exception.Message);
            SaveFailed?.Invoke(fileName);
        }
    }

    public static T ReadData<T>(string fileName) where T : class
    {
        try
        {
            string path = Path.Combine(Application.persistentDataPath, fileName);
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
            {
                return null;
            }

            string jsonData = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(jsonData);
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("Could not load " + fileName + ": " + exception.Message);
            return null;
        }
    }

    public static void DeleteData(string fileName)
    {
        try
        {
            string path = Path.Combine(Application.persistentDataPath, fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning("Could not delete " + fileName + ": " + exception.Message);
        }
    }
}
