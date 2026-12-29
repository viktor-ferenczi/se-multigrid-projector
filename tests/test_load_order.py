"""Start MGP after other plugins have rewritten methods it verifies."""

import pytest

import rig


@pytest.mark.parametrize(
    "name,plugin_id,folder,manifest,overlap",
    [
        (
            "Better Terminal",
            "viktor-ferenczi/se-better-terminal",
            rig.REPO.parent / "se-better-terminal",
            "BetterTerminal.xml",
            "MyGuiScreenGamePlay.HandleUnhandledInput is also transpiled by BetterTerminal",
        ),
        (
            "Wide Branch Probe",
            "mgp-test-wide-branch",
            rig.REPO / "tests/WideBranch",
            "WideBranch.xml",
            "MyMechanicalConnectionBlockBase.OnBuildSuccess is also transpiled by mgp-test-wide-branch",
        ),
    ],
)
def test_projector_loads_after_transpiler(name, plugin_id, folder, manifest, overlap):
    if not folder.is_dir():
        pytest.skip(f"Requires the {name} working copy")
    client = rig.Client(0)
    plugin = (plugin_id, folder.name, folder, manifest)
    try:
        rig.launch(client, plugins=[plugin])
        rig.wait_api(client)
        log = (client.pulsar / "Legacy/info.log").read_text()
        enabled = next(line for line in log.splitlines() if "Enabled Plugins:" in line)
        assert enabled.index(name) < enabled.index("Multigrid Projector")
        for failure in ("Failed to build", "Failed to load", "Failed to initialize"):
            assert failure not in log
        # A plugin that failed to build is still listed as enabled
        assert rig.plugin_loaded(client.log, overlap)
        assert rig.plugin_loaded(
            client.log, "Multigrid Projector: Client plugin loaded"
        )
    finally:
        rig.stop(client)
