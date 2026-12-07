using System;
using System.Collections.Generic;

namespace Prichut.Resort
{
    // Vsetky laditelne hodnoty prototypu na jednom mieste (Build §4.8). Cisla su TUNING, nie finalne.
    [Serializable]
    public sealed class ResortConfig
    {
        // Obsluha budov (PRIH-116): capacity podla levelu, spolocny service_time a utilization.
        public int[] capacityByLevel = { 3, 5, 7 };
        public float serviceTime = 12f;
        public float utilizationStaffed = 1f;
        public float utilizationEmpty = 0.33f;

        // Upgrade (PRIH-158): cena Lv1->2, Lv2->3 a prirastok Resort Value. Upgrade meni len pocet miest.
        public int[] upgradeCost = { 500, 1200 };
        public int[] upgradeResortValue = { 60, 140 };

        // Sudden rush (PRIH-24): jedenkrat vo vlne 2 okolo 45 s, +6 jednotiek pocas 10 s na neobsadenu budovu.
        public int rushWave = 2;
        public float rushTime = 45f;
        public int rushUnits = 6;
        public float rushDuration = 10f;

        // Energy boost (PRIH-30, Mode A): budova na chvilu obsluhuje rychlejsie. Volitelny bonus, nikdy gate.
        public int boostCost = 3;
        public float boostDuration = 15f;
        public float boostSpeedReduction = 0.5f;

        // Energy odmena za dokoncenu vlnu podla ratingu (1-5 hviezd, Perfect). Ziadny regen v case.
        public int[] energyDropByRating = { 0, 1, 2, 3, 5, 5 };

        // Unlock (PRIH-39/40): dvojkrokovy, gate (dokoncena vlna) spristupni, Coins kupia.
        public int poolGateWave = 3;
        public int poolCost = 1200;
        public int poolResortValue = 150;
        public int bungalowsGateWave = 6;
        public int bungalowsCost = 2500;
        public int bungalowsResortValue = 300;

        // Startovaci stav hraca.
        public int startCoins = 0;
        public int startEnergy = 6;
        public int startResortValue = 100;

        // Na starte su 3 budovy a 2 Workeri, tato budova zacina neobsadena.
        public BuildingId initiallyEmpty = BuildingId.Restaurant;

        // WAVE_INCOMING: lod/shuttle, hostia vystupuju (transient, ~2-4 s).
        public float incomingSeconds = 2.5f;

        // Prichod (PRIH-110): wave_timer zatvara prichod, nie vlnu.
        public float waveTimer = 90f;

        // Bottleneck (PRIH-121): warning sleduje len rad cakajucich, nie hosti na miestach.
        public int bottleneckThreshold = 4;
        public float bottleneckHysteresis = 3f;

        // Satisfaction (PRIH-142): cakanie = prichod -> usadenie, cas obsluhy sa nepocita.
        public float patienceGrace = 10f;
        public float patienceFloorAfter = 30f;
        public float unitFloor = 0.25f;
        public float waveFloor = 0.40f;
        public float oceanViewWeight = 1.5f;

        // Rating (PRIH-145): 1-5 hviezd a Perfect. Najnizsi vysledok je 1 hviezda.
        public float[] ratingThresholds = { 0.40f, 0.55f, 0.70f, 0.80f, 0.90f, 1.00f };

        // Odmena (PRIH-151): Coins = jednotky vlny * coins_per_unit * nasobic ratingu.
        public int coinsPerUnit = 16;
        public float[] coinsRatingMultiplier = { 0.4f, 0.6f, 0.8f, 1.0f, 1.2f, 1.3f };

        // Resort Value rastie z obsluzenych jednotiek vlny (status, nikdy sa neminie).
        public float resortValuePerUnit = 1f;

        // Osem skriptovanych vln prototypu (Build §4.8): hostia, Rooms, Drinks, Food, Relax, Ocean View.
        // W4 a W7 su debutove vlny (Relax, Ocean View), ostatne needy v nich nerastu.
        // Po poslednej vlne sa opakuje posledna (volna hra po finale).
        public WaveDefinition[] waves =
        {
            new WaveDefinition(12, 8, 8, 6, 0, 0),
            new WaveDefinition(18, 12, 16, 10, 0, 0),
            new WaveDefinition(24, 16, 18, 14, 0, 0),
            new WaveDefinition(26, 16, 18, 14, 8, 0),
            new WaveDefinition(34, 20, 22, 18, 16, 0),
            new WaveDefinition(40, 25, 28, 22, 20, 0),
            new WaveDefinition(42, 25, 28, 22, 20, 10),
            new WaveDefinition(52, 31, 35, 28, 25, 16)
        };

        public static ResortConfig CreateDefault()
        {
            return new ResortConfig();
        }

        public int CapacityForLevel(int level)
        {
            int index = Math.Max(0, Math.Min(capacityByLevel.Length - 1, level - 1));
            return capacityByLevel[index];
        }

        public int MaxLevel => capacityByLevel.Length;

        public int WaveCount => waves.Length;

        // Kontrola hard pravidiel konfiguracie (spec, nie tuning). Vrati zoznam poruseni.
        public List<string> Validate()
        {
            var errors = new List<string>();
            if (utilizationEmpty <= 0f) errors.Add("WR2: utilizationEmpty must be > 0");
            if (!(unitFloor < waveFloor && waveFloor < ratingThresholds[2]))
                errors.Add("WR1: unitFloor < waveFloor < 3-star threshold");
            if (waveTimer <= 0f) errors.Add("waveTimer must be > 0");
            for (int i = 0; i < waves.Length; i++)
            {
                foreach (NeedId need in ResortCatalog.AllNeeds)
                {
                    int demand = waves[i].Demand(need);
                    if (demand < 0 || demand > 100) errors.Add("Wave " + (i + 1) + " " + need + ": demand_total out of 0-100");
                }

                // Pravidlo rastu 3: vo vlne, ktora zavadza novy need, ostatne needy nerastu.
                if (i == 0) continue;
                bool debut = false;
                foreach (NeedId need in ResortCatalog.AllNeeds)
                    if (waves[i - 1].Demand(need) == 0 && waves[i].Demand(need) > 0) debut = true;
                if (!debut) continue;
                foreach (NeedId need in ResortCatalog.AllNeeds)
                    if (waves[i - 1].Demand(need) > 0 && waves[i].Demand(need) > waves[i - 1].Demand(need))
                        errors.Add("Wave " + (i + 1) + ": " + need + " grows in a debut wave");
            }
            return errors;
        }

        public WaveDefinition WaveAt(int waveNumber)
        {
            int index = Math.Max(0, Math.Min(waves.Length - 1, waveNumber - 1));
            return waves[index];
        }
    }

    public static class ServiceRules
    {
        // Rychlost postupu jednej obsluhy za sekundu = utilization / service_time.
        // Plati okamzite aj pre rozbehnute obsluhy (Build §4.4 "Obsluha je priebeh").
        public static float Speed(ResortConfig config, bool staffed, bool boosted = false)
        {
            float utilization = staffed ? config.utilizationStaffed : config.utilizationEmpty;
            float speed = utilization / config.serviceTime;
            // Boost znizi service_time o boostSpeedReduction (0.5 = polovicny cas), capacity nemeni (HR7).
            return boosted ? speed / (1f - config.boostSpeedReduction) : speed;
        }
    }
}
