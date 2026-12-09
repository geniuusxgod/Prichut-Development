using System.Collections.Generic;
using UnityEngine;

namespace Prichut.Resort.Game
{
    // Nacita spolocny konfiguracny subor pri starte hry (PRIH-212). Chybajuce kluce si necha
    // z predvolenych hodnot; subor, ktory porusuje hard pravidla (WR1, WR2...), sa nepouzije.
    public static class ConfigLoader
    {
        public const string ResourcePath = "Config/resort-config";

        public static ResortConfig Load()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null) return ResortConfig.CreateDefault();
            ResortConfig config = FromJson(asset.text, out List<string> errors);
            foreach (string error in errors) Debug.LogWarning("resort-config.json: " + error);
            return config;
        }

        public static ResortConfig FromJson(string json, out List<string> errors)
        {
            errors = new List<string>();
            ResortConfig config = ResortConfig.CreateDefault();
            try
            {
                JsonUtility.FromJsonOverwrite(json, config);
            }
            catch (System.Exception e)
            {
                errors.Add("cannot parse: " + e.Message);
                return ResortConfig.CreateDefault();
            }

            errors.AddRange(config.Validate());
            return errors.Count == 0 ? config : ResortConfig.CreateDefault();
        }
    }
}
