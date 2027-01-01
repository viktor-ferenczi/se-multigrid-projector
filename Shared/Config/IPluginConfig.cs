namespace MultigridProjector.Config
{
    // Shared configuration interface used by code that runs on both the client and the server
    // (and therefore lives in the Shared project). The client implements this over the in-game
    // settings dialog (ClientPlugin/Config.cs), the server over Magnetar's PluginSdk
    // (ServerPlugin/PluginConfig.cs).
    public interface IPluginConfig
    {
        // Whether the plugin manages the appearance of the not-yet-built (preview) blocks of a
        // multigrid projection. When true:
        //   - buildable blocks are rendered as semi-transparent "ghost" blocks,
        //   - blocks that cannot be built yet are rendered as holograms (or hidden when the
        //     projector's "show only buildable" option is set),
        //   - blocks that are already built are hidden (the real block is shown instead),
        //   - the projector's working sound and emissive (lit) state are updated accordingly.
        // Always true on the client; server-configurable via PluginSdk. A dedicated server renders
        // nothing: there it covers only the sound and emissive state, and the Dithering of the preview
        // blocks is set in any case, because mods read it (see SetPreviewTransparency).
        bool PreviewBlockVisuals { get; }

        // Limit on the PCU of the projections each player may load, in percent of the player's PCU
        // limit. 0 turns it off. Server-side only (ProjectionLimits), always 0 on the client.
        int ProjectionPcuLimitPercent { get; }

        // Seconds from a client showing up among the online players to the first presence packet
        // the server sends it (Comms), and between the repeats. Tests shorten them.
        int PresenceDelaySeconds { get; }
        int PresenceIntervalSeconds { get; }

        // Whether a projected block may be built beside another built subgrid of the same
        // projection that the game's placement test finds in the way, as long as that subgrid
        // does not reach into the inner half of the block. Without it blocks next to a subgrid
        // mounted at an angle cannot be built (MultigridProjection.IsBarelyTouchingOnlySiblingSubgrids,
        // SE-1402). On by default, on the client and on the server.
        bool BuildBesideAngledSubgrids { get; }
    }
}
