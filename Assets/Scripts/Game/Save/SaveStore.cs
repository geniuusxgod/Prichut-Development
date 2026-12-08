using System;
using System.IO;
using UnityEngine;

namespace Prichut.Resort.Game
{
    // Jedno lokalne ulozenie (PRIH-44). Zapis je bezpecny: najprv sa zapise docasny subor a az potom
    // nahradi platny save, takze vypnutie aplikacie pocas zapisu nikdy neznici posledny dobry stav.
    public enum LoadOutcome
    {
        NewGame,
        Loaded,
        Corrupted,
        RestoredBackup
    }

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
        public string BackupPath => MainPath + ".bak";

        // Nacitanie: chybajuci subor = nova hra; poskodeny alebo neplatny subor sa nepouzije
        // a hra zacne odznova namiesto padu (hrac dostane spravu).
        public ResortProgress Load(ResortConfig config, out LoadOutcome outcome)
        {
            outcome = LoadOutcome.NewGame;
            if (!File.Exists(MainPath)) return null;
            ResortProgress progress = TryRead(MainPath, config);
            if (progress != null)
            {
                outcome = LoadOutcome.Loaded;
                return progress;
            }

            // Posledny platny stav pred poslednym zapisom (PRIH-206).
            progress = File.Exists(BackupPath) ? TryRead(BackupPath, config) : null;
            outcome = progress != null ? LoadOutcome.RestoredBackup : LoadOutcome.Corrupted;
            return progress;
        }

        public static ResortProgress TryRead(string path, ResortConfig config)
        {
            try
            {
                var progress = JsonUtility.FromJson<ResortProgress>(File.ReadAllText(path));
                return SaveSchema.Validate(progress, config).Count == 0 ? progress : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool Save(ResortProgress progress)
        {
            try
            {
                System.IO.Directory.CreateDirectory(Directory);
                string json = JsonUtility.ToJson(progress);
                File.WriteAllText(TempPath, json);
                if (File.Exists(MainPath)) File.Copy(MainPath, BackupPath, true);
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
