#!/bin/bash
set -euo pipefail
export BASE=${BASE:-.}
export D="$BASE/work/trailer2361"
export PROJ="$BASE/work/unity23/HeatRoyale"
export O="$BASE/outputs/Trailer-23.6.1-Cinema"
export FF="$D/bin/ffmpeg"
export B="$BASE/work/still07/detect/bin/python"
export PATH="$D/bin:$PATH"

cd "$D/cinema"
mkdir -p "$O"
tag="Heat-Royale-Bring-the-Rain-Home-Cinema"
master="$O/$tag-1080p.mp4"
lite="$O/$tag-Share.mp4"
audio="$D/cinema/audio/master.wav"

echo "=== Rendering 1080p cinema picture ==="
"$B" video.py > mastering.log 2>&1
tail -5 mastering.log

meta=(
  -metadata title='HEAT ROYALE｜为一场雨而战（电影版）'
  -metadata artist='Kopi Arcade'
  -metadata description='HEAT ROYALE • 为一场雨而战 | Cinema Edition game trailer with Unity in-engine dynamic cinematography, rainy street reflections, and film-grade color.'
  -metadata comment='The Summoning by Scott Buckley, www.scottbuckley.com.au, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/ | https://www.scottbuckley.com.au/library/the-summoning/ | Edited excerpt, EQ, fades and mix. Impact Sounds by Kenney (CC0).'
  -movflags +faststart
)

echo "=== Muxing master 1080p & Share versions ==="
ffmpeg -hide_banner -v error -y -i picture.mp4 -i "$audio" -map 0:v -map 1:a -c:v copy -c:a aac -b:a 320k "${meta[@]}" "$master"
ffmpeg -hide_banner -v error -ss 55.5 -i "$master" -frames:v 1 -q:v 1 -y "$O/Heat-Royale-Cinema-Cover.jpg"
ffmpeg -hide_banner -v error -y -i picture.mp4 -i "$audio" -map 0:v -map 1:a -c:v libx264 -pix_fmt yuv420p -profile:v high -level:v 4.1 -preset fast -crf 20 -maxrate 7800k -bufsize 13500k -g 60 -threads 6 -c:a aac -b:a 224k "${meta[@]}" "$lite"

cp "$BASE/outputs/Trailer-23.6.1/Credits.txt" "$O/Credits.txt"

echo "=== Running decode, black/freeze & loudness verification ==="
for f in "$master" "$lite"; do
  echo "--- $(basename "$f") ---"
  ffprobe -v error -show_entries format=duration,size:stream=codec_name,width,height,nb_frames,duration,r_frame_rate,channels,sample_rate,color_space -of compact "$f"
  ffmpeg -v info -xerror -i "$f" -vf 'blackdetect=d=0.10:pix_th=0.08,freezedetect=n=-52dB:d=0.35' -af 'ebur128=peak=true' -f null - >"$D/cinema/$(basename "$f").log" 2>&1
  grep -E 'black_start|freeze_start|Peak:|I: .* LUFS$' "$D/cinema/$(basename "$f").log" | tail -8
done

# Generate 4x4 review contact sheet directly from the final muxed master
ffmpeg -v error -y -i "$master" -vf "fps=16/58.8,scale=480:270,tile=4x4" -frames:v 1 "$D/cinema/final_master_qc.jpg"
# Remove intermediate unmuxed picture.mp4 to preserve disk space
rm -f "$D/cinema/picture.mp4"
ls -lh "$O"
df -h "$O"
