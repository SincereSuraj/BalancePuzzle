using System.IO;
using UnityEngine;

namespace Helpers
{
    public static class JsonSaveLoad<T>
    {
	    public static void Save(string path, T objectToSave)
        {
            string jsonString = JsonUtility.ToJson(objectToSave, true);
            File.WriteAllText(path, jsonString);
        }

        public static T Load(string path)
        {
            string jsonString = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(jsonString);
        }
    }
}
