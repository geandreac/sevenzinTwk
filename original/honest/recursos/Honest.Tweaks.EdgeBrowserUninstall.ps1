$ErrorActionPreference = 'Stop'

# Pure plan validation. Only the stable browser's registered setup is eligible.
function Get-HonestEdgeRemovalPlan {
    param([object[]]$Entries, [string[]]$MachineRoots, [string[]]$UserRoots)
    foreach ($entry in $Entries) {
        if ($entry.DisplayName -ne 'Microsoft Edge' -or $entry.NoRemove -eq 1) { continue }
        $command = [string]$entry.UninstallString
        if ($command -match '(?i)webview|edgeupdate') { continue }
        if ($command -match '^"([^"\r\n]+)"(?:\s|$)') { $executable = $Matches[1] }
        elseif ($command -match '^(\S+\.exe)(?:\s|$)') { $executable = $Matches[1] }
        else { continue }
        try { $executable = [IO.Path]::GetFullPath($executable) } catch { continue }
        $roots = if ($entry.SystemLevel) { $MachineRoots } else { $UserRoots }
        foreach ($root in $roots) {
            if ([string]::IsNullOrWhiteSpace($root)) { continue }
            $root = [IO.Path]::GetFullPath($root).TrimEnd('\')
            $prefix = $root + '\'
            if (!$executable.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase)) { continue }
            $relative = $executable.Substring($prefix.Length)
            if ($relative -notmatch '^\d+\.\d+\.\d+\.\d+\\Installer\\setup\.exe$') { continue }
            $arguments = @('--uninstall', '--verbose-logging')
            if ($entry.SystemLevel) { $arguments += '--system-level' }
            return [pscustomobject]@{ Executable = $executable; Root = $root; Arguments = $arguments }
        }
    }
    return $null
}

function Test-HonestMicrosoftSignature {
    param($Signature)
    return $Signature.Status -eq 'Valid' -and $null -ne $Signature.SignerCertificate -and
        $Signature.SignerCertificate.Subject -match '(?:^|,\s*)O=Microsoft Corporation(?:,|$)'
}

try {
    $entries = @()
    foreach ($location in @(
        @{ Path = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Microsoft Edge'; SystemLevel = $true },
        @{ Path = 'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Microsoft Edge'; SystemLevel = $true },
        @{ Path = 'HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Microsoft Edge'; SystemLevel = $false },
        @{ Path = 'HKCU:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Microsoft Edge'; SystemLevel = $false }
    )) {
        $entry = Get-ItemProperty -LiteralPath $location.Path -ErrorAction SilentlyContinue
        if ($null -ne $entry) {
            $entries += [pscustomobject]@{ DisplayName = $entry.DisplayName; NoRemove = $entry.NoRemove; UninstallString = $entry.UninstallString; SystemLevel = $location.SystemLevel }
        }
    }
    $machineRoots = @([Environment]::GetFolderPath('ProgramFilesX86'), [Environment]::GetFolderPath('ProgramFiles')) |
        Where-Object { ![string]::IsNullOrWhiteSpace($_) } | ForEach-Object { Join-Path $_ 'Microsoft\Edge\Application' }
    $userRoots = @(Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Microsoft\Edge\Application')
    $plan = Get-HonestEdgeRemovalPlan $entries $machineRoots $userRoots
    if ($null -eq $plan -or !(Test-Path -LiteralPath $plan.Executable -PathType Leaf)) {
        Write-Output 'Edge preservado: este Windows não disponibiliza uma desinstalação normal do navegador. WebView2 e seu atualizador permanecem intactos.'
        exit 2
    }
    if (!(Test-HonestMicrosoftSignature (Get-AuthenticodeSignature -LiteralPath $plan.Executable))) {
        Write-Output 'Edge preservado: não foi possível validar o desinstalador Microsoft.'
        exit 2
    }
    # No cmd.exe, forced uninstall, process termination, manual deletion or
    # writes to shared EdgeUpdate/WebView2 registration. Keep user browser data.
    $installer = Start-Process -FilePath $plan.Executable -ArgumentList $plan.Arguments -WindowStyle Hidden -PassThru
    if (!$installer.WaitForExit(90000)) { throw 'Aguarde o desinstalador terminar; nenhum processo foi encerrado à força.' }
    if ($installer.ExitCode -ne 0) { throw 'O desinstalador não concluiu a remoção do navegador.' }
    $versionFolder = Split-Path (Split-Path $plan.Executable -Parent) -Parent
    if ((Test-Path -LiteralPath (Join-Path $plan.Root 'msedge.exe')) -or
        (Test-Path -LiteralPath (Join-Path $versionFolder 'msedge.exe'))) {
        Write-Output 'Edge preservado: o Windows recusou a remoção normal. WebView2 e seu atualizador permanecem intactos.'
        exit 2
    }
    Write-Output 'Navegador Edge removido. WebView2 e atualizador preservados.'
    exit 0
}
catch { Write-Error $_ -ErrorAction Continue; exit 1 }
