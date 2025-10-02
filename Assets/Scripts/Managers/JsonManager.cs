using LitJson;
using System.IO;
using UnityEngine;

public enum JsonType
{
    JsonUtlity,
    LitJson,
}

public class JsonMgr
{
    private static JsonMgr instance = new JsonMgr();
    public static JsonMgr Instance => instance;

    private JsonMgr() { }

    // 保存数据（写入到 persistentDataPath）
    public void SaveData(object data, string fileName, JsonType type = JsonType.LitJson)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName + ".json");

        string jsonStr = type switch
        {
            JsonType.JsonUtlity => JsonUtility.ToJson(data, true),
            JsonType.LitJson => JsonMapper.ToJson(data),
            _ => ""
        };

        File.WriteAllText(path, jsonStr);
        Debug.Log($"✅ 数据已保存到 {path}");
    }

    // 加载数据（从 StreamingAssets 或 persistentDataPath）
    public T LoadData<T>(string fileName, JsonType type = JsonType.LitJson) where T : new()
    {
        string path = Path.Combine(Application.streamingAssetsPath, fileName + ".json");

        if (!File.Exists(path))
        {
            path = Path.Combine(Application.persistentDataPath, fileName + ".json");
        }

        if (!File.Exists(path))
        {
            Debug.LogWarning($"⚠️ 未找到文件 {path}，返回默认值");
            return new T();
        }

        string jsonStr = File.ReadAllText(path);

        return type switch
        {
            JsonType.JsonUtlity => JsonUtility.FromJson<T>(jsonStr),
            JsonType.LitJson => JsonMapper.ToObject<T>(jsonStr),
            _ => new T()
        };
    }
}
