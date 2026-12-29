using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using Sandbox.Game.Entities.Blocks;
using VRage.Plugins;

[HarmonyPatch(
    typeof(MyMechanicalConnectionBlockBase),
    nameof(MyMechanicalConnectionBlockBase.OnBuildSuccess)
)]
public class Plugin : IPlugin
{
    public void Init(object gameInstance) =>
        new Harmony("mgp-test-wide-branch").PatchAll(typeof(Plugin).Assembly);

    public void Update() { }

    public void Dispose() { }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions
    )
    {
        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Brfalse_S)
                instruction.opcode = OpCodes.Brfalse;
            yield return instruction;
        }
    }
}
