[CmdletBinding()]
param(
    [string]$GitHubRepository,
    [string]$WorkshopSettingsPath = (Join-Path $PSScriptRoot '../workshop/workshop.json')
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$modId = 'MultiplayerExtedned'

Push-Location -LiteralPath $repoRoot
try {
    $manifest = Get-Content -Raw -LiteralPath "$modId.json" | ConvertFrom-Json
    if ($manifest.id -cne $modId -or $manifest.version -cnotmatch '^v?\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$') {
        throw "Expected $modId and a version such as v0.0.2 in the manifest."
    }
    $tag = 'v-' + $manifest.version.TrimStart('v')

    if ($GitHubRepository) {
        Get-Command gh -ErrorAction Stop | Out-Null
        $changes = git status --porcelain
        if ($LASTEXITCODE -ne 0 -or $changes) {
            throw 'Use a clean source checkout when creating a GitHub draft.'
        }
        $head = git rev-parse HEAD
        if ($LASTEXITCODE -ne 0) { throw 'Could not resolve HEAD.' }
        $defaultBranch = gh repo view $GitHubRepository --json defaultBranchRef --jq '.defaultBranchRef.name'
        if ($LASTEXITCODE -ne 0 -or !$defaultBranch) {
            throw 'Could not resolve the GitHub default branch.'
        }
        $branchRef = [uri]::EscapeDataString("refs/heads/$defaultBranch")
        $latestCommit = gh api "repos/$GitHubRepository/commits/$branchRef" --jq '.sha'
        if ($LASTEXITCODE -ne 0 -or $latestCommit -ne $head) {
            throw "Release from the latest commit on GitHub's $defaultBranch branch."
        }
        $remoteCommit = gh api "repos/$GitHubRepository/commits/$tag" --jq '.sha'
        if ($LASTEXITCODE -ne 0 -or $remoteCommit -ne $head) {
            throw "Push tag $tag pointing to HEAD before creating the draft."
        }
    }

    $outputDir = Join-Path $repoRoot "publish/github/$tag"
    $stage = Join-Path $repoRoot (".godot/github-release-" + [guid]::NewGuid())
    New-Item -ItemType Directory -Path $stage -Force | Out-Null
    dotnet publish "$modId.csproj" -c Release "-p:ModsPath=$stage/"
    if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed.' }

    $modDir = Join-Path $repoRoot 'workshop/content'
    $pack = Join-Path $modDir "$modId.pck"
    foreach ($extension in 'dll', 'pck', 'json') {
        $file = Get-Item -LiteralPath (Join-Path $modDir "$modId.$extension")
        if ($file.Length -eq 0) { throw "Empty release file: $($file.Name)" }
    }
    $packContents = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($pack))
    if (!$packContents.StartsWith('GDPC') -or !$packContents.Contains("$modId/mod_image.png.import")) {
        throw 'The Godot pack is missing the imported in-game mod image.'
    }

    $asset = Join-Path $outputDir "$modId-$tag.zip"
    New-Item -ItemType Directory -Path $outputDir -Force | Out-Null
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::Open((Join-Path $stage 'package.zip'), 'Create')
    try {
        foreach ($extension in 'dll', 'pck', 'json') {
            $name = "$modId.$extension"
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $archive, (Join-Path $modDir $name), "$modId/$name")
        }
    } finally {
        $archive.Dispose()
    }
    Move-Item -LiteralPath (Join-Path $stage 'package.zip') -Destination $asset -Force
    $zip = [IO.Compression.ZipFile]::OpenRead($asset)
    try {
        $entries = $zip.Entries | Where-Object Name | ForEach-Object { $_.FullName.Replace('\', '/') }
        $expected = 'dll', 'pck', 'json' | ForEach-Object { "$modId/$modId.$_" }
        if (Compare-Object $expected $entries) {
            throw 'The ZIP must contain exactly the three mod files under the mod folder.'
        }
    } finally {
        $zip.Dispose()
    }
    Write-Host "Install ZIP: $asset"

    if ($GitHubRepository) {
        $releaseArgs = @('release', 'create', $tag, $asset, '--repo', $GitHubRepository,
            '--draft', '--verify-tag', '--title', "Multiplayer Extended $tag")
        $workshop = Get-Content -Raw -LiteralPath $WorkshopSettingsPath | ConvertFrom-Json
        if ([string]::IsNullOrWhiteSpace($workshop.changeNote)) {
            throw 'Add the player-facing changes to the staged Workshop change note.'
        }
        $workshopManifestPath = Join-Path (Split-Path -Parent (Resolve-Path -LiteralPath $WorkshopSettingsPath).Path) "content/$modId.json"
        $workshopManifest = Get-Content -Raw -LiteralPath $workshopManifestPath | ConvertFrom-Json
        if ($workshopManifest.id -cne $modId -or $workshopManifest.version -cne $manifest.version) {
            throw 'Stage the same mod version for Steam Workshop before using its change note.'
        }
        $notes = @(
            'Extract the `MultiplayerExtedned` folder into your Slay the Spire 2 `mods` directory.'
            ''
            '## Changes'
            ''
            $workshop.changeNote.Trim()
        )
        $draftNotes = Join-Path $stage 'release-notes.md'
        [IO.File]::WriteAllLines($draftNotes, $notes)
        $releaseArgs += @('--notes-file', $draftNotes)
        gh @releaseArgs
        if ($LASTEXITCODE -ne 0) { throw "GitHub draft creation failed. The ZIP is available at $asset." }
    }
} finally {
    Pop-Location
}
