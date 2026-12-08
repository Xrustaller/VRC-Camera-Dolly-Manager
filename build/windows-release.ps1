param(
    [string] $OutputDirectory,
    [string] $ExpectedTag
)

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$versionBuildParent = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$buildRoot = Join-Path $versionBuildParent "vrcm-windows-release-$([Guid]::NewGuid().ToString('N'))"

if (-not $OutputDirectory) {
    $OutputDirectory = Join-Path $repository 'Output'
}

$outputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
$innoCompiler = Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'
if (-not (Test-Path -LiteralPath $innoCompiler -PathType Leaf)) {
    throw 'Install Inno Setup 6 to build the Windows installer.'
}

Push-Location -LiteralPath $repository
try {
    $version = dotnet msbuild Vrcm/Vrcm.csproj -nologo -getProperty:Version
    if ($LASTEXITCODE -ne 0 -or $version -notmatch '^\d+\.\d+\.\d+(-[0-9A-Za-z]+([.-][0-9A-Za-z]+)*)?$') {
        throw 'Could not read the app release version from Vrcm.csproj.'
    }

    if ($ExpectedTag -and $ExpectedTag -cne "v$version") {
        throw "Tag $ExpectedTag must match the app version v$version."
    }

    New-Item -ItemType Directory -Path $buildRoot | Out-Null
    $publishPath = Join-Path $buildRoot 'publish'
    $artifactsPath = Join-Path $buildRoot 'artifacts'
    dotnet publish Vrcm/Vrcm.csproj -c Release -r win-x64 --self-contained true `
        --artifacts-path $artifactsPath --output $publishPath -p:DebugType=None
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath (Join-Path $publishPath 'VRCM.exe'))) {
        throw 'Could not publish VRCM for Windows x64.'
    }

    New-Item -ItemType Directory -Path $outputPath -Force | Out-Null
    & $innoCompiler /Q "/DMyAppVersion=$version" "/DPublishDir=$publishPath" "/O$outputPath" 'setupScript.iss'
    if ($LASTEXITCODE -ne 0) {
        throw 'Inno Setup could not build the installer.'
    }

    $installer = Join-Path $outputPath "VRCM-$version-win-x64-setup.exe"
    if (-not (Test-Path -LiteralPath $installer -PathType Leaf)) {
        throw "Installer was not found at $installer."
    }
    Write-Output "Windows installer: $installer"
}
finally {
    Pop-Location
    if (Test-Path -LiteralPath $buildRoot -PathType Container) {
        $temporaryBuild = Get-Item -LiteralPath $buildRoot
        if ($temporaryBuild.Parent.FullName -eq $versionBuildParent.TrimEnd('\') -and
            $temporaryBuild.Name -match '^vrcm-windows-release-[0-9a-f]{32}$' -and
            -not ($temporaryBuild.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            Remove-Item -LiteralPath $temporaryBuild.FullName -Recurse -Force
        }
    }
}
