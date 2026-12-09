"""Install MakeHuman asset packs (zips) into MPFB's user data folder, headless.

Usage:
  blender -b --python tools/blender/install-mpfb-packs.py -- <folder with *.zip>
"""
import os
import sys
import zipfile

import bpy  # noqa: F401  (MPFB needs Blender loaded)
from bl_ext.blender_org.mpfb.services.assetservice import AssetService
from bl_ext.blender_org.mpfb.services.locationservice import LocationService

folder = sys.argv[sys.argv.index("--") + 1]
data_dir = LocationService.get_user_data()
print(f"MPFB user data: {data_dir}")

failed = 0
for name in sorted(os.listdir(folder)):
    if not name.endswith(".zip"):
        continue
    path = os.path.join(folder, name)
    check = AssetService.check_asset_pack_zip(path)
    if check is None:
        with zipfile.ZipFile(path) as zf:
            zf.extractall(data_dir)
        result = None
    elif check in ("STRUCTURE", "MACOS"):
        result = AssetService.fix_and_extract_asset_pack_zip(path, data_dir)
    else:
        # Functional packs (e.g. faceunits01) are plain folders; extract as-is.
        with zipfile.ZipFile(path) as zf:
            roots = {n.split("/")[0] for n in zf.namelist()}
            print(f"  {name}: {check}; roots {sorted(roots)[:6]}")
        result = check
    print(f"{'OK  ' if result is None else 'SKIP'} {name}" + ("" if result is None else f" ({result})"))
    failed += result is not None

AssetService.update_all_asset_lists() if hasattr(AssetService, "update_all_asset_lists") else None
print("done", failed)
