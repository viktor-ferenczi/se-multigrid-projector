"""test_toolcore_ds.py with the server's PreviewBlockVisuals option off, which
used to leave the Dithering of every preview block at 0, so ToolCore's welders
found nothing to build (GitHub issue #184)"""

from test_toolcore_ds import *  # noqa: F401,F403
from test_toolcore_ds import pytestmark  # noqa: F401

MGP_SERVER_CONFIG = {"PreviewBlockVisuals": "false"}
