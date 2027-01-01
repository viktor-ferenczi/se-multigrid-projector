using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Sandbox.Game.Entities;
using Sandbox.Game.Entities.Blocks;
using VRage.Plugins;
using VRage.Utils;

namespace PreviewProbe
{
    // Test only, for toolcore.py: logs every 2 seconds, per projector, how many preview blocks
    // have which Dithering and how many have their detector physics on.
    // ReSharper disable once UnusedType.Global
    public class Plugin : IPlugin
    {
        private int tick;

        public void Init(object gameInstance) { }

        public void Update()
        {
            if (++tick % 120 != 0)
                return;

            foreach (var grid in MyEntities.GetEntities().OfType<MyCubeGrid>().ToList())
            foreach (var projector in grid.GetFatBlocks().OfType<MyProjectorBase>())
                Report(projector);
        }

        private static void Report(MyProjectorBase projector)
        {
            if (projector.ProjectedGrid == null)
                return;

            var counts = new SortedDictionary<float, int>();
            var detectors = 0;
            foreach (var grid in projector.Clipboard.PreviewGrids)
            foreach (var block in grid.CubeBlocks)
            {
                counts[block.Dithering] = counts.TryGetValue(block.Dithering, out var n)
                    ? n + 1
                    : 1;
                if (block.FatBlock?.UseObjectsComponent?.DetectorPhysics?.Enabled == true)
                    detectors++;
            }

            var text = string.Join(
                " ",
                counts.Select(p => p.Key.ToString(CultureInfo.InvariantCulture) + "=" + p.Value)
            );
            MyLog.Default.WriteLineAndConsole(
                $"PreviewProbe: projector {projector.EntityId} detectors={detectors} {text}"
            );
        }

        public void Dispose() { }
    }
}
