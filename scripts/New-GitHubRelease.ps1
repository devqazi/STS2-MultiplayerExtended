[CmdletBinding()]
param(
    [string]$GitHubRepository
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
    $tag = 'v' + $manifest.version.TrimStart('v')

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

    $modDir = Join-Path $stage $modId
    $pack = Join-Path $modDir "$modId.pck"
    foreach ($extension in 'dll', 'pck', 'json') {
        $file = Get-Item -LiteralPath (Join-Path $modDir "$modId.$extension")
        if ($file.Length -eq 0) { throw "Empty release file: $($file.Name)" }
    }
    $packContents = [Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($pack))
    if (!$packContents.StartsWith('GDPC') -or !$packContents.Contains("$modId/mod_image.png.import")) {
        throw 'The Godot pack is missing the imported in-game mod image.'
    }

    $packageRoot = Join-Path $stage 'archive'
    $packageMod = Join-Path $packageRoot $modId
    New-Item -ItemType Directory -Path $packageMod -Force | Out-Null
    foreach ($extension in 'dll', 'pck', 'json') {
        Copy-Item -LiteralPath (Join-Path $modDir "$modId.$extension") -Destination $packageMod
    }
    $asset = Join-Path $outputDir "$modId-$tag.zip"
    New-Item -ItemType Directory -Path $outputDir -Force | Out-Null
    Compress-Archive -LiteralPath $packageMod -DestinationPath $asset -Force
    Add-Type -AssemblyName System.IO.Compression.FileSystem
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
        $published = gh api --paginate "repos/$GitHubRepository/releases" --jq '.[] | select(.draft == false and .published_at != null) | [.published_at, .tag_name] | @tsv'
        if ($LASTEXITCODE -ne 0) { throw 'Could not list published GitHub releases.' }
        $latest = $published | Sort-Object -Descending | Select-Object -First 1
        $range = 'HEAD'
        if ($latest) {
            $previousTag = ($latest -split "`t", 2)[1]
            git merge-base --is-ancestor "refs/tags/$previousTag" HEAD
            if ($LASTEXITCODE -ne 0) {
                throw "Previous release tag $previousTag must be in the local build history. Fetch tags and check the release commit."
            }
            $range = "refs/tags/$previousTag..HEAD"
        }
        $commits = git log '--format=- %s (%h)' $range
        if ($LASTEXITCODE -ne 0) { throw 'Could not read release commits.' }

        $notes = @('## Commits', '')
        if ($commits) {
            $notes += $commits
        } else {
            $notes += 'No commits since the previous release.'
        }
        $draftNotes = Join-Path $stage 'release-notes.md'
        Set-Content -LiteralPath $draftNotes -Value $notes -Encoding UTF8
        $releaseArgs += @('--notes-file', $draftNotes)
        gh @releaseArgs
        if ($LASTEXITCODE -ne 0) { throw "GitHub draft creation failed. The ZIP is available at $asset." }
    }
} finally {
    Pop-Location
}
