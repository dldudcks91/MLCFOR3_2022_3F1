using UnityEngine;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

public class BinaryFomaManager : MonoSingleton<BinaryFomaManager>
{
    string filePath = string.Empty;
    //UserInfo person;

    void Start()
    {
        //filePath = Application.dataPath + "/MLC_UserInfo.bin";
        //person = new UserInfo { age = 29, name = "Ronnie" };
    }

    //void OnGUI()
    //{
    //    if (GUILayout.Button("Save"))
    //    {
    //        BinarySerialize<UserInfo>(UserDataManager.instance._UserInfo, filePath);
    //    }

    //    if (GUILayout.Button("Load"))
    //    {
    //        if (System.IO.File.Exists(filePath))
    //        {
    //            person = BinaryDeserialize<UserInfo>(filePath);
    //            Debug.Log(person);
    //        }
    //    }
    //}

    public void SaveUserData(string filename)
    {
        filePath = Application.dataPath + filename;
        BinarySerialize<UserInfo>(UserDataManager.instance._UserInfo, filePath);
    }

    public void LoadUserData(string filename)
    {
        //if (System.IO.File.Exists(filePath))
        //{
        //    //person = BinaryDeserialize<UserInfo>(filePath);
        //    UserDataManager.instance._UserInfo = BinaryDeserialize<UserInfo>(filePath);
        //    //Debug.Log(person);
        //}

        filePath = Application.dataPath + filename;
        UserDataManager.instance._UserInfo = BinaryDeserialize<UserInfo>(filePath);
    }

    public bool ConfirmUserDatafile(string filename)
    {
        filePath = Application.dataPath + filename;
        if (System.IO.File.Exists(filePath))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void BinarySerialize<T>(T t, string filePath)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(filePath, FileMode.Create);
        formatter.Serialize(stream, t);
        stream.Close();
    }

    public static T BinaryDeserialize<T>(string filePath)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        FileStream stream = new FileStream(filePath, FileMode.Open);
        T t = (T)formatter.Deserialize(stream);
        stream.Close();

        return t;
    }

    public byte[] BinarySerialize<T>(T t)
    {
        using(var memoryStream = new MemoryStream())
        {
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(memoryStream, t);
            memoryStream.Flush();
            memoryStream.Position = 0;

            return memoryStream.ToArray();
        }
    }

    public T Deserialize<T>(byte[] byteData)
    {
        using (var stream = new MemoryStream(byteData))
        {
            var formatter = new BinaryFormatter();
            stream.Seek(0, SeekOrigin.Begin);
            return (T)formatter.Deserialize(stream);
        }
    }
}
