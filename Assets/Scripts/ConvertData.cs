using UnityEngine;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

public class ConvertData
{
    public static string SaveData(object data)
    {
        BinaryFormatter bf = new BinaryFormatter();
        MemoryStream ms = new MemoryStream();

        bf.Serialize(ms, data);
        return System.Convert.ToBase64String(ms.GetBuffer());
    }

    public static byte[] GetByteData(object data)
    {
        BinaryFormatter bf = new BinaryFormatter();
        MemoryStream ms = new MemoryStream();

        bf.Serialize(ms, data);
        return ms.GetBuffer();
    }

    public static object LoadData(string data)
    {
        BinaryFormatter bf = new BinaryFormatter();
        MemoryStream ms = new MemoryStream(System.Convert.FromBase64String(data));
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%% 3     " + ms.ToString() + "       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        object _data = bf.Deserialize(ms);
        Debug.Log("%%%%%%%%%%%%%%%%%%%%%%%%%%%% 4     " + _data.ToString() + "       %%%%%%%%%%%%%%%%%%%%%%%%%%%%");
        return _data;
    }

    public static object LoadByteData(byte[] data)
    {
        BinaryFormatter bf = new BinaryFormatter();
        MemoryStream ms = new MemoryStream(data);
        object _data = bf.Deserialize(ms);

        return _data;
    }
}
