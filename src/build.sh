#!/bin/bash
# Builds DeskBuddies-Setup.exe and version.txt. Needs Mono's mcs, and REF pointing at the .NET Framework 4.8
# reference assemblies (NuGet package Microsoft.NETFramework.ReferenceAssemblies.net48).
set -e
cd "$(dirname "$0")"
REF="${REF:?set REF to the folder that holds mscorlib.dll for .NET Framework 4.8}"
R=""; for f in res/*.png; do R="$R -resource:$f,$(basename "$f")"; done
mcs -nostdlib -noconfig -target:winexe -langversion:5 -optimize+ -out:../DeskBuddies-Setup.exe -win32icon:app.ico \
  -r:"$REF/mscorlib.dll" -r:"$REF/System.dll" -r:"$REF/System.Core.dll" -r:"$REF/System.Windows.Forms.dll" -r:"$REF/System.Drawing.dll" \
  $R Buddies.cs Lines.cs Setup.cs
V=$(sed -n 's/.*AssemblyVersion("\([0-9]*\.[0-9]*\.[0-9]*\).*/\1/p' Buddies.cs)
printf '%s\n%s\n' "$V" "$(sha256sum ../DeskBuddies-Setup.exe | cut -d' ' -f1)" > ../version.txt
echo "Built $V"
