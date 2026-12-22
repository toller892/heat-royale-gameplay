"""Read the Windows code directly from the verified installer if the staging directory was cleaned."""
from pathlib import Path
import hashlib
import subprocess

def published_windows():
    project=Path(__file__).resolve().parents[1]
    out=project.parents[1]/'outputs'/'Heat-Royale-23.3'
    package=out/'Heat-Royale-23.3-Windows-x64-Setup.exe'
    digest=hashlib.sha256()
    with package.open('rb') as src:
        for block in iter(lambda:src.read(1<<20),b''):digest.update(block)
    if digest.hexdigest()!=package.with_suffix('.exe.sha256').read_text().split()[0]:
        raise RuntimeError('Installer checksum mismatch')
    tool=next((project/'win-tools/sevenzip').glob('*/libexec/7zz'))
    dll=subprocess.check_output([tool,'x','-so',package,'Heat Royale 23.3_Data/Managed/Assembly-CSharp.dll'])
    if not dll.startswith(b'MZ'):raise RuntimeError('Missing game assembly')
    return dll


def published_macos():
    """Check the installer directly when its disposable player copy is gone."""
    import tempfile
    project=Path(__file__).resolve().parents[1]
    dmg=project.parents[1]/'outputs'/'Heat-Royale-23.3'/'Heat-Royale-23.3-Mac-Internal.dmg'
    sha=hashlib.sha256()
    with dmg.open('rb') as f:
        for part in iter(lambda:f.read(1048576),b''):sha.update(part)
    if dmg.with_suffix('.dmg.sha256').read_text().split()[0]!=sha.hexdigest():
        raise RuntimeError("DMG checksum mismatch")
    with tempfile.TemporaryDirectory(prefix='hr233-mac-') as path:
        subprocess.run(['hdiutil','attach','-readonly','-nobrowse','-noautoopen','-mountpoint',path,dmg],check=True,stdout=subprocess.DEVNULL)
        try:
            return (Path(path)/'Heat Royale 23.3.app/Contents/Resources/Data/Managed/Assembly-CSharp.dll').read_bytes()
        finally:
            subprocess.run(['hdiutil','detach',path],check=True,stdout=subprocess.DEVNULL)
