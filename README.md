# Vrcm

## Windows release

Run `./build/windows-release.ps1` from PowerShell with the .NET 10 SDK and Inno Setup 6 installed. The self-contained Windows x64 installer is written to `Output/`.

GitHub Actions publishes the installer when a `v<version>` tag matching the version in `Vrcm/Vrcm.csproj` is pushed. Add release notes in `.github/release-notes/<tag>.md`; GitHub generates notes when that file is absent. Tags with a prerelease suffix are published as prereleases.

To publish an existing tag manually, run **Windows release** in the repository's **Actions** tab and enter the tag.

