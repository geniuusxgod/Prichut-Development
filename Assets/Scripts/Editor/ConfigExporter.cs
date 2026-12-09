#if UNITY_EDITOR
using System.IO;
using Prichut.Resort;
using UnityEditor;
using UnityEngine;

// Zapise aktualne predvolene hodnoty ResortConfig do spolocneho JSON suboru (PRIH-211).
public static class ConfigExporter
{
    public const string Path = "Assets/Resources/Config/resort-config.json";

    [MenuItem("Resort Empire/Export Default Config")]
    public static void Export()
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
        File.WriteAllText(Path, JsonUtility.ToJson(ResortConfig.CreateDefault(), true));
        AssetDatabase.ImportAsset(Path);
        Debug.Log("Config exported to " + Path);
    }
}
#endif
