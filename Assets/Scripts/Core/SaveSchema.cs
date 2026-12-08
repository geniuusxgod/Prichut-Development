using System.Collections.Generic;

namespace Prichut.Resort
{
    // Jedna verzovana schema save a snapshotu (PRIH-44): cely ResortProgress vratane beziacej vlny.
    // Kontrola odhali poskodeny alebo cudzi subor skor, nez by hru rozbil.
    public static class SaveSchema
    {
        public const int CurrentVersion = 1;

        public static List<string> Validate(ResortProgress progress, ResortConfig config)
        {
            var errors = new List<string>();
            if (progress == null)
            {
                errors.Add("empty save");
                return errors;
            }

            if (progress.saveVersion < 1 || progress.saveVersion > CurrentVersion) errors.Add("unknown version " + progress.saveVersion);
            if (progress.coins < 0 || progress.energy < 0 || progress.resortValue < 0) errors.Add("negative balance");
            if (progress.completedWaves < 0) errors.Add("negative wave count");
            if (progress.buildings == null || progress.buildings.Count != ResortCatalog.AllBuildings.Length) errors.Add("buildings missing");
            else
            {
                foreach (BuildingState b in progress.buildings)
                    if (b.level < 1 || b.level > config.MaxLevel) errors.Add(b.id + " level out of range");
                int owned = WorkerRoster.OwnedBuildings(progress);
                if (owned > 0 && WorkerRoster.WorkerCount(progress) != owned - 1) errors.Add("worker count must be buildings - 1");
            }

            bool running = progress.phase == WavePhase.WaveIncoming || progress.phase == WavePhase.WaveActive ||
                           progress.phase == WavePhase.WavePaused || progress.phase == WavePhase.WaveResolving;
            if (running && progress.wave == null) errors.Add("running wave without snapshot");
            if (progress.phase == WavePhase.WaveComplete && progress.result == null) errors.Add("result missing");
            if (progress.wave != null)
            {
                foreach (NeedRun run in progress.wave.needs)
                    if (run.filled > run.DemandArrived || run.Backlog != run.Waiting + run.Seated)
                        errors.Add(run.need + " counters do not match");
            }
            return errors;
        }
    }
}
