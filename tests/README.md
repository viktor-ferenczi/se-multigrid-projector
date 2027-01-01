# In game tests

Pytest suite driven through the [Remote plugin](https://github.com/CometWorks/remote),
in single player and on a dedicated server. Written and run on Linux; the rig
uses the workspace's Linux scripts, so it doesn't run on Windows yet.

## What it covers

| File | What it covers |
|---|---|
| `test_projection.py` | the projections as the world loads them: every blueprint grid a subgrid, every base mapped to its top part, only the bases on the projector's grid buildable, the projector's totals over all subgrids, each projection set up once (SE-1942) |
| `test_weld.py` | welding every vanilla mechanical combination: each subgrid built with the blueprint's grid size and block count, each base holding a top part of the blueprint's subtype |
| `test_references.py` | toolbar items (in toolbars and waypoint actions), bound and turret cameras, tool, weapon and selection lists, and block groups of welded blocks across subgrids, and the same after a referenced block is welded again |
| `test_rebuild.py` | welding again after losing a top subgrid, a base or a block on a subgrid, and after a save and reload halfway |
| `test_load.py` | a blueprint loaded into a projector during the session, the way the blueprint screen does it |
| `test_angled.py` | a block beside a sibling subgrid mounted at an angle gets built: the far block of each of two rotor arms, one turned by 30 degrees in the blueprint, is taken away and welded back while the other arm is complete (SE-1402) |
| `test_survival.py` | survival welding by ship welders fed from cargo containers: the heads created at construction stage get finished, and every component that leaves the containers ends up in a block. Also the welder on a piston of GitHub issue #136, reaching into a projected block's cell |
| `test_voxel.py` | projected blocks reaching into the terrain: a large static station welds its column into the ground, a small static station stops at the terrain, as the game's own build check decides by the grid's building settings |
| `test_pb_api.py` | MGP's PB API holding together on every tick while subgrids are taken away and welded again, with and without block highlighting (GitHub issue #114) |

The files in `ds/` run the same tests against a dedicated server with the MGP
server plugin; `test_rebuild_ds.py` skips the reload test. `test_pb_api.py`
has no server version: highlighting is a client feature, and the script runs
against the server's projection.

`ds/test_projection_limits_ds.py` and `ds/test_projection_limits_off_ds.py`
cover the server's projection limit (GitHub issue #86), see `limits.py`: with
the limit on, a projection over the player's limit is refused and taken off
the client, and a removed projection no longer counts; without the setting
both projections load. They have no single player version, the limit is a
server setting.

`ds/test_client_only_ds.py` joins a server without the MGP server plugin
(`MGP_SERVER = False`). The client's MGP projects every subgrid and its client
welding places what the vanilla server can't build. There is no PB API on the
server, so it checks the projector's totals and follows each welded base on the
station to its head and subgrid through Remote.

`ds/test_havok_leak_ds.py` measures the client's Havok memory near a repair
projection of a damaged ship (SE-1381): a server without the MGP plugin, the
client's character in a cockpit, a long row of enabled ship welders without
components next to missing armor slopes and corners. It reads the Physics
column of the game's `MEMORY VALUES` log lines, which the `ds/stats-probe`
plugin makes the client write every 2 seconds, for 40 seconds. The leak is the
game's and the Bugfixes plugin fixes it: with `MGP_BUGFIXES_REPO`, a working
copy of CometWorks/bugfixes, the client and the server run with Bugfixes and
the memory must stay flat. Without it the memory must grow by 10 MB or more,
which shows that Ship Welding still runs its checks. The client starts with an
MGP 0.9.1 config file, which must come out converted with its options kept.

`ds/test_repair_projection_ds.py` presses Load Repair Projection while the
client's character sits in a cockpit of the projector's grid (DIS-0093). The
blueprint used to carry the seated character, and sending it to the server
crashed the client on the null `RegenEffects` list of its suit battery. The
`ds/repair-probe` plugin adds a projector action that presses the terminal
button, so Remote can press it.

`ds/test_build_checks_ds.py` sends vanilla BuildInternal RPCs that the game
refuses since 1.211.018 and checks that MGP's replacement refuses them too
(SE-1753): a builder that isn't the sender's controlled character, a builtBy
that isn't the sender's identity, a block over the world's block limits, and a
survival build without the block's first component. An honest RPC must still
build. The `ds/rpc-probe` plugin adds a projector action that sends the RPC
with the arguments the test writes into the projector's custom data.
It also checks that a request the server makes itself, with a block other than
a ship welder as the builder, builds without the component (SE-1769): ToolCore's
welders take the component out of the tool before they call `projector.Build`.
The `ds/tool-probe` server plugin makes that request.

`test_bugfixes_warning.py` and `ds/test_bugfixes_warning_ds.py` cover the
warning about a missing Bugfixes plugin (SE-1548). They start the client on the
main menu, or the server alone, and load no bench. Without Bugfixes the client
and the server log the warning on every start, and the client shows its dialog
on the main menu on the first start only: it notes in its config file that the
dialog has been shown. With Bugfixes there is neither a warning nor a dialog. With
`MGP_OLD_BUGFIXES_REPO`, a working copy of Bugfixes before 1.19.0, they also
check the warning about a Bugfixes without the fix. `MGP_RENDER=1` saves the
dialog to `tests/artifacts/bugfixes-dialog.png`.

`ds/test_toolcore_ds.py` has a ToolCore welder, the Omni Arc Beam Welder, build
the survival bench's projection on the server, and
`ds/test_toolcore_visuals_off_ds.py` does the same with the server's
`PreviewBlockVisuals` option off (GitHub issue #184). ToolCore builds only the
preview blocks whose `Dithering` is about -0.25. The `ds/preview-probe` server
plugin logs the `Dithering` of the preview blocks and whether they have detector
physics that is on. Server and client run without Steam, so the `ds/local-mods`
plugin loads the world's mods from their `Mods` folders. The tests need the
Workshop copies of ToolCore (3040438530) and Omni Arc (3412657089) and skip
without them. `ds/toolcore.py` has the welder.

The client/server compatibility tests (SE-1273) are in `ds/` too, with their
helpers in `ds/compat.py`. The server sends its presence packet 1 s after a
player joins in every server test, and these set the repeat to 3 s:

| File | Server | Client | What it checks |
|---|---|---|---|
| `test_presence_ds.py` | MGP | MGP | full mode soon after the join, the packet repeating every 3 s |
| `test_anticheat_ds.py` | MGP, Anti-Cheat | MGP, plain player | full mode welds of main grid and subgrids arrive as mod messages, Anti-Cheat refuses nothing |
| `test_protocol_mismatch_ds.py` | MGP of another protocol id, Anti-Cheat | MGP, plain player | the client ignores the packet once, stays client-only and sends only vanilla build requests |
| `test_vanilla_client_ds.py` | MGP | none | the vanilla client welds the first grid with vanilla requests |
| `test_lobby_host_ds.py` | client 1 hosting a lobby | client 2 | the host's client plugin sends the presence packet and builds the joiner's requests |

The Anti-Cheat tests need `MGP_ANTI_CHEAT_REPO`, a working copy of
CometWorks/anti-cheat whose guards compile under Magnetar (SE-1251). Without it
they skip. Plain players can't use the admin teleport, so those benches get a
medical room shared with all, and the character spawns there. Anti-Cheat is
set to kick on the first refusal, since it logs a refusal only when it kicks. The
`ds/kit-probe` server plugin gives the plain player's character 50 steel
plates: since 1.211.018 the server builds a projected block in survival only
for a builder holding its first component.

The mechanical combinations are the game's own, from its CubeBlocks
definitions, DLC blocks left out (the clients run without Steam):

- `large`: rotor, advanced rotor and hinge with large and small heads, piston
- `small`: rotor, 3x3 and 1x1 advanced rotor, 3x3 and 1x1 hinge, piston
- `wheels-large`, `wheels-small`: every suspension (normal and short, 1x1 to
  5x5, plain and mirrored) with its wheel
- `chain`: a hinge carrying a piston carrying a rotor, and a rotor carrying two
  pistons
- `angled`: two rotors two cells apart with an arm of three armor blocks each.
  `fixtures.py` turns the second arm by 30 degrees towards the first when it
  writes the blueprint (`Combo.angle`), so the arms' far ends touch.
- `survival`: a rotor and a piston, and an armor block on the floor strip.
  `survival.py` adds the ship welders, conveyors and stocked cargo containers
  to the station, and a piston lying on the strip with a welder on its head
- `refs`: the references bench, see `refs.py`
- `group`: a hand built block reference test group, a station with a
  small grid on an advanced rotor and two rotor and hinge levels below that,
  blocks pointing up to three subgrids away. `import_group.py` copies it from
  its test world and adds what it lacked; see the script.

Known MGP defects are marked as strict xfails, so the run stays green and a fix
shows up as an unexpected pass. No test is marked at the moment.

Issue #136: a welder reaching 0.3 m or 1.2 m into the cell must build
nothing and take nothing from the cargo container, and once clear of the cell
it builds the block for exactly its 25 steel plates. Before MGP stopped
treating the Havok check's `IntersectedWithSomethingElse` as buildable, the
welder pulled a steel plate on every activation and kept it, about 90 in 30
seconds. The game's Havok check finds the cell obstructed from a 2.8 m
extension on, which the test confirms through highlighting before it welds;
at 2.6 m the welder's tip doesn't reach into the block and building it is
right.

## How a run works

Every test file is a session of its own. It starts a client, loads a fresh copy
of the test world, and stops the client at the end.

The test world is a copy of Remote's Earth test world. Each bench is a station
floating above the player: a floor, a projector and a battery. The projector
loads, with the world, a blueprint of the whole bench, mechanical parts and
subgrids included (`tests/fixtures/<bench>.sbc`). The projector is the first
block of that blueprint, so the projection lands on the bench itself.

The fixture blueprints come from the game: `fixtures.py` lets the game add the
top part of every base and writes the result out. Run it again after a game
update that may move top parts:

```bash
MGP_TASK=<task> uv run python tests/fixtures.py [bench ...]
```

No test looks at a picture. The tests read:
- MGP's own view through its PB API. A programmable block on a control station
  runs `MgpReport.cs` every 100 ticks and echoes a compact report of every
  projection, which reaches the client as the block's detailed info.
- Grids, blocks and the projector's totals through Remote.
- Object builders of welded blocks through Remote.

Most tests weld with hand welder passes through Remote, with creative tools on,
in a creative world. `test_survival.py` welds in survival with ship welders,
turned on and off through Remote; its component accounting allows the one
free component the game gives every head it creates at construction stage. They take blocks away with the creative remove request
(Remote's `raze` grid event), which the server carries out for a client too;
damage sent from a client of a server never lands. A server also takes block
changes from a client, like turning a welder on, only while the client's
character is within about 15 m of the grid, so `test_survival.py` puts the
character on the bench first. Its world has progression off: with
it on, a server refuses to build a projected block for an owner who hasn't
researched it, while single player lets its local player through.

## Remote ops these tests need

`test_weld.py`, `test_references.py`, `test_rebuild.py`, `test_load.py`, `test_pb_api.py` and
`ds/test_client_only_ds.py` need three call ops that Remote doesn't have yet:
`WeldProjection`, `GetObjectBuilder` and `LoadProjection` (proposed in workspace note
[#556](https://tasks.cometworks.se/tasks/556)). Without them those tests skip, and
`test_projection.py` and `test_survival.py` still run. To run them, point the rig at a Remote
working copy that has the ops:

```bash
export MGP_REMOTE_REPO=~/path/to/remote
```

## Isolation

Every port, client id and folder comes from a test slot of the workspace
(`testing/parallel-test-work/README.md`). `MGP_TASK` names the slot, default
`mgp-tests`. It is claimed on first use and kept until someone releases it:

```bash
~/ws/se/testing/parallel-test-work/slot.sh list
~/ws/se/testing/parallel-test-work/slot.sh release <n>
```

What a slot gives the suite:
- Client 0 plays single player. Clients 1 and 2 join the dedicated server. Each
  client has its own Pulsar folder `~/.se-test/<task>-c<i>`, created on first
  use with the workspace's `new-pulsar-instance.sh` from `~/.config/Pulsar`.
- Each client also gets a user data folder `<task>-c<i>-data` and the slot's
  Remote port and client id.
- The server runs Magnetar with its own config and data folders under
  `<task>-ds0` and the slot's ports, over DirectTransport.
- Every launch writes the Pulsar profile and plugin sources: Remote,
  DirectTransport and this working copy of MGP, compiled as dev folders.
- The clients are headless and `--no-render`.
- Every process starts under the workspace's `run-test.sh`, which waits for the
  RAM floor. Only the processes the rig started are stopped.

## Running

```bash
uv run pytest                     # single player
uv run pytest tests/ds            # dedicated server
uv run pytest tests/test_weld.py  # one file
```

A single player file takes one to five minutes, a dedicated server file about
a minute more for the server.

The client code that needs no game, like the Bill of Materials formats, has
xunit tests in `unit/`. They run in seconds without a game:

```bash
dotnet test tests/unit
```

| Variable | Effect |
|---|---|
| `MGP_TASK` | the slot's task name |
| `MGP_SLOT` | use this slot number instead of claiming one |
| `MGP_REMOTE_REPO` | the Remote working copy, default `../remote` |
| `MGP_KEEP=1` | leave the client (and server) running after the run |
| `MGP_ATTACH=1` | reuse a client (and server) of the slot already in the test world |
| `MGP_WINDOWED=1` | a real window instead of headless |
| `MGP_EXTRA_ARGS` | more launcher options, like `-bin64 <game Bin64>` when Pulsar can't find the game |
| `MGP_ANTI_CHEAT_REPO` | the Anti-Cheat working copy of the compatibility tests |
| `MGP_SERVER_OPTIONS` | more options of the MGP server plugin for every `ds/` test, like `PreviewBlockVisuals=false` |
| `MGP_DS_CONFIG` | the `SpaceEngineers-Dedicated.cfg` the test server's config is made from, default the user's own |
| `MGP_WORKSHOP` | the folder with the Workshop copies of the mods, default the Steam client's `workshop/content/244850` |
| `MGP_RENDER=1` | headless clients draw frames, for a test that saves a screenshot |
| `MGP_BUGFIXES_REPO` | the Bugfixes working copy of `ds/test_havok_leak_ds.py` and of the Bugfixes warning tests, which default to `../bugfixes` |
| `MGP_OLD_BUGFIXES_REPO` | a Bugfixes working copy before 1.19.0, for the Bugfixes warning tests |

What MGP logged during each test goes to `tests/artifacts/<test file>.log`.
