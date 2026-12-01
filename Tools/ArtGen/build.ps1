param([string]$Out = (Join-Path $PSScriptRoot "..\..\Assets"))
$src = Get-Content -Raw (Join-Path $PSScriptRoot "ArtGen.cs")
Add-Type -TypeDefinition $src -ReferencedAssemblies System.Drawing -Language CSharp
New-Item -ItemType Directory -Force (Join-Path $Out "Sprites") | Out-Null
[ArtGen]::Run((Resolve-Path $Out).Path)
"done -> $Out"
