"""A ToolCore welder builds a multigrid projection on a server, see
toolcore.py (GitHub issue #184)"""

from __future__ import annotations

import time

import pytest

import survival
import toolcore
from compat import wait_until

pytestmark = toolcore.needs_mods

BENCHES = [survival.BENCH]
WORLD_SETTINGS = {"EnableResearch": "false"}
SECTOR_OBJECTS = toolcore.tool_grid()
MODS = toolcore.MODS
SERVER_PLUGINS = [toolcore.PROBE, toolcore.LOCAL_MODS]
CLIENT_PLUGINS = [toolcore.LOCAL_MODS]


@pytest.fixture(scope="module")
def welded(game):
    """The report once the projection is complete, or the last one"""
    deadline = time.monotonic() + 300
    while True:
        report = game.report(survival.PROJECTOR)
        if report.complete or time.monotonic() > deadline:
            return report
        time.sleep(3)


def test_welder_builds_the_projection(welded):
    assert welded.complete, [s.states for s in welded.subgrids]


def test_built_blocks_are_marked_as_hidden(welded):
    """Every preview block has the Dithering of its state, here built. None is
    left at the 0 a fresh preview block has."""
    hidden = wait_until(
        lambda: set(toolcore.preview_blocks()[0]) == {toolcore.HIDDEN}, 15
    )
    assert hidden, toolcore.preview_blocks()


def test_no_preview_block_has_detector_physics(welded):
    """The server skips SetTransparency, which turns the detector physics off;
    the game has done that already when it made the projection"""
    assert toolcore.preview_blocks()[1] == 0
