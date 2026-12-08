using System;
using System.IO;
using UnityEngine;

namespace Prichut.Resort.Game
{
    // Jedno lokalne ulozenie (PRIH-44). Zapis je bezpecny: najprv sa zapise docasny subor a az potom
    // nahradi platny save, takze vypnutie aplikacie pocas zapisu nikdy neznici posledny dobry stav.
    public sealed class SaveStore
    {
        public const string FileName = "resort-save.json";

        public SaveStore(string directory = null)
        {
            Directory = directory ?? Application.persistentDataPath;
        }

        public string Directory { get; }
        public string MainPath => Path.Combine(Directory, FileName);
        public string TempPath => MainPath + ".tmp";

        public bool Save(ResortProgress progress)
        {
            try
            {
                System.IO.Directory.CreateDirectory(Directory);
                string json = JsonUtility.ToJson(progress);
                File.WriteAllText(TempPath, json);
                if (File.Exists(MainPath)) File.Delete(MainPath);
                File.Move(TempPath, MainPath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Save failed: " + e.Message);
                return false;
            }
        }
    }
}
