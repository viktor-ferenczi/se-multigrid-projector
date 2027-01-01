using PluginSdk.Config;
using MultigridProjector.Config;

namespace ServerPlugin;

// Server-side configuration, declared and persisted through Magnetar's PluginSdk. Admins edit it
// remotely via Quasar, which renders the UI from these attributes. It implements the shared
// IPluginConfig so code in the Shared project can read it without knowing the backing mechanism.
public class PluginConfig : PluginSdk.Config.PluginConfig, IPluginConfig
{
    [BoolOption(
        "Let the plugin update the projector's working sound and emissive (lit) state on the server as the " +
        "projection changes. Enabled by default. The server marks every not-yet-built (preview) block as " +
        "buildable, not buildable or hidden through its Dithering value whether this is on or off, because mods " +
        "read it: ToolCore's welders build only the blocks marked as buildable. How the projection looks is up to " +
        "each player's client and doesn't depend on this option.")]
    public bool PreviewBlockVisuals { get; set => SetField(ref field, value); } = true;

    [IntOption(0, 100000,
        "Limit on the PCU of the projections a player may load, in percent of the player's PCU limit. " +
        "A projection loads only if the PCU of the player's blocks, of their other projections and of the new " +
        "projection stays within this percentage; it counts until the projector stops projecting it. The player " +
        "is the one who built the projector. 200 lets a ship that uses all of the player's PCU load its own repair " +
        "projection. 0 (the default) turns the limit off: projections are neither checked nor counted.")]
    public int ProjectionPcuLimitPercent { get; set => SetField(ref field, value); }

    [IntOption(0, 600,
        "Seconds from a player joining to the first packet that tells their Multigrid Projector client plugin the server " +
        "has the plugin too. The client then switches from its vanilla compatible mode to the full feature set.")]
    public int PresenceDelaySeconds { get; set => SetField(ref field, value); } = 10;

    [IntOption(1, 3600,
        "Seconds between repeats of that packet to every connected player. The repeat covers lost packets and " +
        "players arriving without a join, like on a cluster node switch.")]
    public int PresenceIntervalSeconds { get; set => SetField(ref field, value); } = 300;

    [BoolOption(
        "Let projected blocks be built beside another subgrid of the same blueprint which the game finds in the way, " +
        "as long as that subgrid does not reach into the inner half of the block. The game refuses a block whose " +
        "shape touches a grid mounted at an angle, even with nothing visibly in the way, which can stop the building " +
        "of blueprints with subgrids close to each other. Enabled by default. Other grids, characters, floating " +
        "objects and voxels in the way keep blocking either way.")]
    public bool BuildBesideAngledSubgrids { get; set => SetField(ref field, value); } = true;
}
