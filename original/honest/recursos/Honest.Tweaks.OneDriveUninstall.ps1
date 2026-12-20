function Get-HonestOneDrivePlan {
    param([string]$Command,[bool]$Machine)
    if ($Command -match '^"([^"\r\n]+)"(?:\s|$)') { $executable=$Matches[1] }
    elseif ($Command -match '^(\S+\.exe)(?:\s|$)') { $executable=$Matches[1] }
    else { return $null }
    try { $executable=[IO.Path]::GetFullPath($executable) } catch { return $null }
    $roots=if ($Machine) {
        @([Environment]::GetFolderPath('ProgramFiles'),[Environment]::GetFolderPath('ProgramFilesX86')) |
            Where-Object { ![string]::IsNullOrWhiteSpace($_) } | ForEach-Object { Join-Path $_ 'Microsoft OneDrive' }
    } else { @(Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Microsoft\OneDrive') }
    foreach ($root in $roots) {
        $prefix=[IO.Path]::GetFullPath($root).TrimEnd('\')+'\'
        if (!$executable.StartsWith($prefix,[StringComparison]::OrdinalIgnoreCase)) { continue }
        $relative=$executable.Substring($prefix.Length)
        if ($relative -notmatch '^(?:\d+\.\d+\.\d+\.\d+\\)?OneDriveSetup\.exe$') { continue }
        $arguments=@('/uninstall'); if ($Machine) { $arguments+='/allusers' }
        return [pscustomobject]@{Executable=$executable;Root=$root;Arguments=$arguments}
    }
    return $null
}

$ErrorActionPreference = 'Stop'
try {
    # Only the installed Microsoft setup may uninstall the client. Do not
    # delete a OneDrive root, user data, shortcuts or known-folder mappings.
    $candidates = @()
    foreach ($location in @(
        @{ Path='HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\OneDriveSetup.exe'; Machine=$false },
        @{ Path='HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\OneDrive'; Machine=$false },
        @{ Path='HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\OneDriveSetup.exe'; Machine=$true },
        @{ Path='HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\OneDriveSetup.exe'; Machine=$true }
    )) {
        $entry=Get-ItemProperty -LiteralPath $location.Path -ErrorAction SilentlyContinue
        if ($null -eq $entry -or $entry.DisplayName -ne 'Microsoft OneDrive' -or $entry.NoRemove -eq 1) { continue }
        $plan=Get-HonestOneDrivePlan ([string]$entry.UninstallString) $location.Machine
        if ($null -ne $plan) { $candidates += $plan }
    }
    if ($candidates.Count -eq 0) {
        Write-Output 'OneDrive preservado: nenhum desinstalador registrado e válido foi encontrado.'
        exit 2
    }
    $plan=$candidates[0]
    if (!(Test-Path -LiteralPath $plan.Executable -PathType Leaf)) { throw 'Desinstalador do OneDrive indisponível.' }
    $signature=Get-AuthenticodeSignature -LiteralPath $plan.Executable
    if ($signature.Status -ne 'Valid' -or $null -eq $signature.SignerCertificate -or
        $signature.SignerCertificate.Subject -notmatch '(?:^|,\s*)O=Microsoft Corporation(?:,|$)') {
        throw 'Não foi possível validar o desinstalador Microsoft do OneDrive.'
    }
    $installer=Start-Process -FilePath $plan.Executable -ArgumentList $plan.Arguments -WindowStyle Hidden -PassThru
    if (!$installer.WaitForExit(90000)) { throw 'Aguarde o desinstalador terminar; nenhum processo foi encerrado à força.' }
    if ($installer.ExitCode -ne 0) { throw 'O desinstalador não concluiu a remoção do OneDrive.' }
    if (Test-Path -LiteralPath (Join-Path $plan.Root 'OneDrive.exe')) {
        Write-Output 'OneDrive preservado: o Windows não concluiu a desinstalação normal.'
        exit 2
    }
    Write-Output 'OneDrive removido. Arquivos locais, pastas e atalhos preservados.'
    exit 0
}
catch { Write-Error $_ -ErrorAction Continue; exit 1 }

