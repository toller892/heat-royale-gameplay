#!/bin/bash
set -eu
cd "$(dirname "$0")"
unset HEAT_DUO_PREVIEW HEAT_SUMMER_PREVIEW HEAT_SCENE_PREVIEW HEAT_STORY_PREVIEW
export HEAT_APP="$PWD/Build/Heat Royale 23.6.1.app"
platform=OSXUniversal
export HEAT_WIN=0
if [ "${1:-mac}" = win ]; then
 platform=Win64
 export HEAT_WIN=1 HEAT_APP="$PWD/Build/Windows-23.6.1/Heat Royale 23.6.1.exe"
fi
EDITOR="/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity"
if ! "$EDITOR" -batchmode -nographics -buildTarget "$platform" -projectPath "$PWD/HeatRoyale" -executeMethod BuildPreview.Build -quit -logFile "$PWD/build23.6.1.log"; then
grep -Ei 'error CS|: error |error building|failed|error in|exception|no valid|abort' build23.6.1.log | cut -c1-320 | tail -26
exit 1
fi
grep -Ei 'HEAT BUILD|error CS|: error |warning CS|shader error|error in' build23.6.1.log | cut -c1-270 | tail -28
if grep -Eiq "Shader error|error CS[0-9]|Assertion failed on expression|No space left on device|Copying data failed" build23.6.1.log; then exit 1; fi
if [ "$HEAT_WIN" = 1 ]; then
 data="${HEAT_APP%.exe}_Data"
 if [ -e "$data/data.unity3d.tmp" ]; then
   echo "Unity did not finalize the Win64 data bundle. Check Win642 player cache." >&2
   exit 1
 fi
 payload=(globalgamemanagers resources.assets resources.assets.resS level0 sharedassets0.assets)
 if [ -e "$data/data.unity3d" ]; then payload=(data.unity3d); fi
 for part in "${payload[@]}" resources.resource boot.config Managed/Assembly-CSharp.dll; do
   if [ ! -s "$data/$part" ]; then echo "Missing Win64 resource $part" >&2; exit 1; fi
 done
 file "$HEAT_APP"
 cp build23.6.1.log win23.6.1.log
else
 plutil -replace NSLocalNetworkUsageDescription -string "Discover nearby Heat Royale rooms, invite players and join games on your local network." "$HEAT_APP/Contents/Info.plist"
 codesign --force --sign - "$HEAT_APP"
 codesign --verify --deep --strict --all-architectures "$HEAT_APP"
 file "$HEAT_APP/Contents/MacOS/"*
 cp build23.6.1.log mac23.6.1.log
fi
