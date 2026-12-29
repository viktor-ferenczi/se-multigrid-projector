using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MultigridProjector.Logic;
using MultigridProjector.Utilities;
using Sandbox.Game.Entities.Blocks;
using Sandbox.Game.Multiplayer;

namespace MultigridProjector.Patches
{
    // Disable the automatic building of top parts if the base block is built from a projection
    // and the projection has a subgrid defined for the top block

    // ReSharper disable once UnusedType.Global
    [HarmonyPatch(typeof(MyMechanicalConnectionBlockBase))]
    [HarmonyPatch(nameof(MyMechanicalConnectionBlockBase.OnBuildSuccess))]
    [EnsureOriginal("9d1cc43c")]
    // ReSharper disable once InconsistentNaming
    public static class MyMechanicalConnectionBlockBase_OnBuildSuccess
    {
        [ServerOnly]
        public static IEnumerable<CodeInstruction> Transpiler(
            IEnumerable<CodeInstruction> instructions,
            MethodBase patchedMethod
        )
        {
            var il = instructions.ToList();
            il.RecordOriginalCode(patchedMethod);

            // Earlier transpilers may widen branches or insert other checks before IsServer.
            var isServer = AccessTools.PropertyGetter(typeof(Sync), nameof(Sync.IsServer));
            var checks = il.FindAllIndex(i => i.Calls(isServer));
            if (checks.Count != 1)
                throw new CodeInstructionNotFound(
                    "Expected one Sync.IsServer check in OnBuildSuccess"
                );

            var j = checks[0] + 1;
            if (
                j >= il.Count
                || (il[j].opcode != OpCodes.Brfalse_S && il[j].opcode != OpCodes.Brfalse)
            )
                throw new CodeInstructionNotFound(
                    "Expected a false branch after Sync.IsServer in OnBuildSuccess"
                );

            var k = j + 1;
            il.Insert(k++, new CodeInstruction(OpCodes.Ldarg_0));
            il.Insert(
                k++,
                new CodeInstruction(
                    OpCodes.Call,
                    AccessTools.DeclaredMethod(
                        typeof(MultigridProjection),
                        nameof(MultigridProjection.ShouldAllowBuildingDefaultTopBlock)
                    )
                )
            );
            il.Insert(k, new CodeInstruction(OpCodes.Brfalse, il[j].operand));

            il.RecordPatchedCode(patchedMethod);
            return il.AsEnumerable();
        }
    }
}
