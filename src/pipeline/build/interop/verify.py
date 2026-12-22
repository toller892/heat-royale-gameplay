#!/usr/bin/env python3
"""From the project root or any directory, run python3 interop/verify.py."""
import hashlib
import os
from pathlib import Path
import select
import shutil
import socket
import subprocess
import sys
import tempfile

here = Path(__file__).resolve().parent
build = here.parent / "Build"
unity = Path(os.environ.get("UNITY_MONO", "/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge"))
mono = str(unity / "bin/mono")
csc = str(unity / "lib/mono/4.5/csc.exe")


def test(exe, host, guest):
    with socket.socket() as reserve:
        reserve.bind(("127.0.0.1", 0))
        port = str(reserve.getsockname()[1])
    server = subprocess.Popen([mono, exe, host, "host", port], stdout=subprocess.PIPE, text=True)
    try:
        if not select.select([server.stdout], [], [], 12)[0] or server.stdout.readline().strip() != "Listening":
            raise RuntimeError("Room could not open")
        result = subprocess.run([mono, exe, guest, "guest", port], capture_output=True, text=True, timeout=20)
        if result.returncode or result.stdout.strip() != "PASS guest":
            raise RuntimeError(result.stderr or result.stdout)
        out, _ = server.communicate(timeout=8)
        if server.returncode or out.strip() != "PASS host":
            raise RuntimeError(out)
    finally:
        if server.poll() is None:
            server.kill()
            server.wait()
        server.stdout.close()


def main():
    if len(sys.argv) not in (1, 3):
        raise SystemExit("verify.py [mac_player_dll windows_player_dll]")
    paths = sys.argv[1:] or [
        build / "Heat Royale 23.4.2.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll",
        build / "Windows-23.4.2/Heat Royale 23.4.2_Data/Managed/Assembly-CSharp.dll",
    ]
    with tempfile.TemporaryDirectory(prefix="hr23-interop-") as temp:
        root = Path(temp)
        exe = root / "Interop23.exe"
        libs = {}
        for label, path in zip(("macOS", "Windows"), paths):
            lib = root / label / "Assembly-CSharp.dll"
            lib.parent.mkdir()
            # The older player23 helper extracts 23.3, which speaks a different protocol.
            shutil.copyfile(path, lib)
            libs[label] = lib
            print(label, "SHA-256", hashlib.sha256(lib.read_bytes()).hexdigest())
        subprocess.run([mono, csc, "-nologo", "-out:" + str(exe), here / "Interop23.cs"], check=True)
        for a, b in (("macOS", "Windows"), ("Windows", "macOS")):
            test(exe, libs[a], libs[b])
            print("PASS", a, "host /", b, "guest")
    print("Two Mono processes on macOS, 127.0.0.1 TCP only. UDP discovery disabled.")
    print("Checked names and slots, unique casts (both requested SUMMER, duplicate received RIO), settings, ready/start, 131072-byte host payload, 65537-byte reply, return, switching to BRAN and ready reset.")
    print("Managed Lan23 only. No Unity scenes, native Windows runtime or physical Wi-Fi tested here.")


if __name__ == "__main__":
    main()
