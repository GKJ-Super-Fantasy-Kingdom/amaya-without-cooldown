using BepInEx;
using HarmonyLib;

namespace AmayaWithoutCooldown
{
    [BepInPlugin(Id, "Amaya Without Cooldown", "0.1.6")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "gkj.sfk.amayawithoutcooldown";
        private Harmony patches;

        private void Awake()
        {
            const string testedGameVersion = "0.8.071";
            var runningGameVersion = UnityEngine.Application.version;
            if (!System.Version.TryParse(runningGameVersion, out var gameVersion) ||
                gameVersion > new System.Version(testedGameVersion))
            {
                Logger.LogWarning($"Super Fantasy Kingdom {runningGameVersion} is untested for this mod. " +
                    $"Last tested on {testedGameVersion}. If you encounter an issue while playing with this mod, report it at https://github.com/GKJ-Super-Fantasy-Kingdom/amaya-without-cooldown/issues");
            }

            patches = new Harmony(Id);
            try
            {
                patches.PatchAll(typeof(Plugin).Assembly);
                Logger.LogInfo("Amaya Without Cooldown is ready.");
            }
            catch
            {
                patches.UnpatchSelf();
                throw;
            }
        }

        private void OnDestroy() => patches?.UnpatchSelf();
    }
}
