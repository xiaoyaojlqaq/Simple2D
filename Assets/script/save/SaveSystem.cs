using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class SaveSystem
{
    //存储
    public static void SaveData(string fileName,object data)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        if (!File.Exists(path))
        {
            File.Create(path).Close();
        }
        Debug.Log(path);
        string jsonData = JsonUtility.ToJson(data);
        File.WriteAllText(path, jsonData);
    }

    //读取
    public static T ReadData<T>(string fileName) where T : class
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);

        if (File.Exists(path))
        {
            string jsonData = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(jsonData);
            return data;
        }
        return null;
    }

    //删除
    public static void DeleteData(string fileName)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        File.Delete(path);
    }
}
