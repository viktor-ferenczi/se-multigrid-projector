"""A ToolCore welder next to a projection on a server (GitHub issue #184).

ToolCore's welders build only the projected blocks whose Dithering is about
-0.25, the value a buildable preview block gets. The Omni Arc Beam Welder, a
turret with a range of 100 m, stands on a grid of its own beside the survival
bench. It starts switched on and tracking targets, with batteries and every
component the bench needs. A projector beside it shows a billboard that touches
no grid, so it stays unbuildable. Its definition brings detector physics, which
other preview blocks don't have: the game makes their grids without physics.

Needs the Workshop copies of both mods, see MGP_WORKSHOP in tests/README.md.
"""

from __future__ import annotations

import re
from pathlib import Path
from typing import NamedTuple

import pytest

import ds_rig
import rig
import survival
import world

MODS = {
    3040438530: "ToolCore",
    3412657089: "OmniCorp The OmniArc Project: Adv Tools",
}
PROBE = (
    "preview-probe",
    "preview-probe",
    Path(__file__).parent / "preview-probe",
    "PreviewProbe.xml",
)
LOCAL_MODS = (
    "local-mods",
    "local-mods",
    Path(__file__).parent / "local-mods",
    "LocalMods.xml",
)
TOOL_GRID = survival.STATION + 1000
BILLBOARD_PROJECTOR = TOOL_GRID + 20
# 20 m in front of the bench's floor strip, in its plane
TOOL_CELL = (6, 1, -8)
# ToolCore's saved settings: activated, mode weld, all target types, tracking
# targets (protobuf of its ToolRepo)
SETTINGS = "CAEQABgIIAAoDzAAQAE="

BUILDABLE, NOT_BUILDABLE, HIDDEN = -0.25, -0.5, -1.0

needs_mods = pytest.mark.skipif(
    not all((rig.WORKSHOP / str(i)).is_dir() for i in MODS),
    reason=f"No Workshop copies of ToolCore and Omni Arc in {rig.WORKSHOP}",
)


def _inventory_and_settings() -> str:
    storage = (
        "<ComponentData><TypeId>MyModStorageComponentBase</TypeId>"
        '<Component xsi:type="MyObjectBuilder_ModStorageComponent"><Storage><dictionary>'
        "<item><Key>75bbb4f5-4fb9-4230-aaaa-bb79c9811618</Key>"
        f"<Value>{SETTINGS}</Value></item></dictionary></Storage></Component></ComponentData>"
    )
    return survival.inventory(survival.STOCK).replace(
        "</Components></ComponentContainer>",
        storage + "</Components></ComponentContainer>",
    )


def tool_grid() -> str:
    """SECTOR_OBJECTS of the test files"""
    _, forward, up = survival.station_frame()
    blocks = world.block(
        "ConveyorSorter",
        "OmniArcBeam",
        (0, 0, 0),
        TOOL_GRID + 1,
        survival.OWNED + "<Enabled>true</Enabled>" + _inventory_and_settings(),
    )
    # 45 MW at work, 12 MW from each battery. Below the tool, out of its way.
    for i in range(6):
        blocks += world.block(
            "BatteryBlock",
            "LargeBlockBatteryBlock",
            (i, -1, 0),
            TOOL_GRID + 10 + i,
            survival.OWNED + "<Enabled>true</Enabled>"
            "<CurrentStoredPower>3</CurrentStoredPower>",
        )
    preview = world.grid(
        "Billboard",
        TOOL_GRID + 30,
        world.block("LCDPanelsBlock", "LargeBlockBillboard", (0, 0, 0), TOOL_GRID + 31),
        (0, 0, 0),
        (0, 0, -1),
        (0, 1, 0),
        False,
        tag="MyObjectBuilder_CubeGrid",
    )
    blocks += world.projector(
        (6, -1, 0), BILLBOARD_PROJECTOR, "Billboard Projector", preview
    ).replace(
        "<KeepProjection>",
        "<ProjectionOffset><X>0</X><Y>-5</Y><Z>0</Z></ProjectionOffset><KeepProjection>",
    )
    position = survival.cell_to_world(TOOL_CELL)
    return world.grid("ToolCore Welder", TOOL_GRID, blocks, position, forward, up, True)


class Preview(NamedTuple):
    """The server's preview blocks in one line of the probe: how many have
    detector physics, how many have it on, and the blocks by Dithering"""

    detectors: int
    enabled: int
    dithering: dict[float, int]


def preview_history(projector: int = survival.PROJECTOR) -> list[Preview]:
    """All the probe's lines since the server started, one every 2 seconds"""
    pattern = rf"PreviewProbe: projector {projector} detectors=(\d+) enabled=(\d+)(.*)"
    return [
        Preview(
            int(detectors),
            int(enabled),
            {float(k): int(v) for k, v in re.findall(r" (-?[\d.]+)=(\d+)", counts)},
        )
        for detectors, enabled, counts in re.findall(
            pattern, ds_rig.SERVER_LOG.read_text(errors="replace")
        )
    ]
