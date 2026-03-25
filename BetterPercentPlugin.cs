using BepInEx;

namespace BetterPercent;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.briank1727.betterpercent")]
public partial class BetterPercentPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
