import json, os, sys, zipfile
src, managed, out = sys.argv[1:]
here = os.path.dirname(os.path.abspath(__file__))
with zipfile.ZipFile(src) as a, zipfile.ZipFile(out, "w") as b:
    for info in a.infolist():
        n = info.filename
        if n.startswith("META-INF/") and n.endswith((".SF", ".RSA", ".DSA", ".EC", "MANIFEST.MF")):
            continue
        if n in ("assets/bin/Data/Managed/Assembly-CSharp.dll",):
            data = open(f"{managed}/Assembly-CSharp.dll", "rb").read()
        elif n == "assets/bin/Data/ScriptingAssemblies.json":
            listing = json.loads(a.read(info))
            listing["names"].append("MuhamedPatch.dll")
            listing["types"].append(16)
            data = json.dumps(listing).encode()
        elif n == "AndroidManifest.xml":
            # Same manifest with targetSdk 36 and android:exported, built once with apktool
            data = open(f"{here}/AndroidManifest.xml", "rb").read()
        else:
            data = a.read(info)
        b.writestr(info, data)
    b.write(f"{managed}/MuhamedPatch.dll", "assets/bin/Data/Managed/MuhamedPatch.dll", zipfile.ZIP_DEFLATED)
