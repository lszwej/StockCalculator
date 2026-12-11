Set-StrictMode -Version Latest

$AzureCliInstallDirectory = Join-Path $env:ProgramFiles 'Microsoft SDKs\Azure\CLI2\wbin'
$ProjectPath = Join-Path $PSScriptRoot '..\..\src\StockCalculator.Web\StockCalculator.Web.csproj'
$AppNamePattern = '^[a-z0-9][a-z0-9-]{0,58}[a-z0-9]$'

function Assert-CommandAvailable {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$InstallHint
    )

    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "Command '$Name' was not found. Install it with: $InstallHint"
    }
}

function Assert-ExitCode {
    param([Parameter(Mandatory)][string]$CommandDescription)

    if ($LASTEXITCODE -ne 0) {
        throw "$CommandDescription failed with exit code $LASTEXITCODE."
    }
}

function Assert-AppName {
    param([Parameter(Mandatory)][string]$AppName)

    if ($AppName -notmatch $AppNamePattern) {
        throw "App name '$AppName' is invalid. Use 2-60 lowercase letters, digits or hyphens, starting and ending with a letter or digit."
    }
}

function Invoke-AzureCliQuietly {
    param([Parameter(Mandatory)][string[]]$Arguments)

    $ErrorActionPreference = 'Continue'
    $output = & az @Arguments --only-show-errors 2>$null
    if ($LASTEXITCODE -eq 0) { $output } else { $null }
}

function Get-AuthorizedTenantId {
    Invoke-AzureCliQuietly -Arguments @('account', 'get-access-token', '--query', 'tenant', '--output', 'tsv')
}

function Get-LastUsedTenantId {
    Invoke-AzureCliQuietly -Arguments @('account', 'show', '--query', 'tenantId', '--output', 'tsv')
}

function Connect-AzureAccount {
    param([string]$TenantId)

    $authorizedTenantId = Get-AuthorizedTenantId
    if ($authorizedTenantId -and (-not $TenantId -or $authorizedTenantId -eq $TenantId)) {
        Write-Host "Using the current Azure sign-in (tenant $authorizedTenantId)."
        return
    }

    $loginTenantId = if ($TenantId) { $TenantId } else { Get-LastUsedTenantId }
    $tenantArguments = if ($loginTenantId) { @('--tenant', $loginTenantId) } else { @() }

    Write-Host 'Signing in to Azure, complete the sign-in (including MFA) in the browser window...'
    Invoke-AzureCli -Arguments (@('login', '--output', 'none') + $tenantArguments) | Out-Null

    if (-not (Get-AuthorizedTenantId)) {
        throw 'Azure sign-in did not complete. Run the script again.'
    }
}

function Initialize-AzureCli {
    param([string]$TenantId)

    if (-not (Get-Command az -ErrorAction SilentlyContinue) -and (Test-Path $AzureCliInstallDirectory)) {
        $env:Path += ";$AzureCliInstallDirectory"
    }

    Assert-CommandAvailable -Name 'az' -InstallHint 'winget install --id Microsoft.AzureCLI'
    Assert-CommandAvailable -Name 'dotnet' -InstallHint 'winget install --id Microsoft.DotNet.SDK.10'
    Assert-CommandAvailable -Name 'tar.exe' -InstallHint 'Windows 10 1803 or newer ships tar.exe in System32'

    Connect-AzureAccount -TenantId $TenantId
}

function Invoke-AzureCli {
    param([Parameter(Mandatory)][string[]]$Arguments)

    $output = & az @Arguments --only-show-errors
    Assert-ExitCode -CommandDescription "az $($Arguments[0..1] -join ' ')"
    $output
}

function Test-AzureWebAppExists {
    param(
        [Parameter(Mandatory)][string]$ResourceGroup,
        [Parameter(Mandatory)][string]$AppName
    )

    $existingAppNames = @(Invoke-AzureCli -Arguments @(
        'webapp', 'list', '--resource-group', $ResourceGroup,
        '--query', '[].name', '--output', 'tsv'))
    $existingAppNames -contains $AppName
}

function Set-StockCalculatorWebAppConfiguration {
    param(
        [Parameter(Mandatory)][string]$ResourceGroup,
        [Parameter(Mandatory)][string]$AppName
    )

    Write-Host "Configuring '$AppName' (HTTPS only, ARR affinity, web sockets, app settings)..."
    Invoke-AzureCli -Arguments @(
        'webapp', 'update', '--name', $AppName, '--resource-group', $ResourceGroup,
        '--https-only', 'true', '--client-affinity-enabled', 'true', '--output', 'none') | Out-Null

    Invoke-AzureCli -Arguments @(
        'webapp', 'config', 'set', '--name', $AppName, '--resource-group', $ResourceGroup,
        '--web-sockets-enabled', 'true', '--output', 'none') | Out-Null

    Invoke-AzureCli -Arguments @(
        'webapp', 'config', 'appsettings', 'set', '--name', $AppName, '--resource-group', $ResourceGroup,
        '--settings', 'ASPNETCORE_ENVIRONMENT=Azure', 'TZ=Europe/Warsaw', '--output', 'none') | Out-Null
}

function New-StockCalculatorPackage {
    param([string]$WorkingDirectory = (Join-Path ([IO.Path]::GetTempPath()) 'stockcalculator-deploy'))

    $publishDirectory = Join-Path $WorkingDirectory 'publish'
    $packagePath = Join-Path $WorkingDirectory 'stockcalculator.zip'

    Remove-Item $publishDirectory -Recurse -Force -ErrorAction Ignore
    Remove-Item $packagePath -Force -ErrorAction Ignore
    New-Item -ItemType Directory -Path $WorkingDirectory -Force | Out-Null

    Write-Host "Publishing $ProjectPath (Release)..."
    dotnet publish $ProjectPath --configuration Release --output $publishDirectory --nologo --verbosity quiet
    Assert-ExitCode -CommandDescription 'dotnet publish'

    Write-Host "Packing $packagePath..."
    tar.exe -a -c -f $packagePath -C $publishDirectory *
    Assert-ExitCode -CommandDescription 'tar.exe'

    $packagePath
}

function Start-AzureWebAppIfStopped {
    param(
        [Parameter(Mandatory)][string]$ResourceGroup,
        [Parameter(Mandatory)][string]$AppName
    )

    $state = Invoke-AzureCli -Arguments @(
        'webapp', 'show', '--name', $AppName, '--resource-group', $ResourceGroup,
        '--query', 'state', '--output', 'tsv')

    if ($state -ne 'Running') {
        Write-Host "App '$AppName' is '$state', starting it..."
        Invoke-AzureCli -Arguments @('webapp', 'start', '--name', $AppName, '--resource-group', $ResourceGroup) | Out-Null
    }
}

function Publish-StockCalculatorToAzure {
    param(
        [Parameter(Mandatory)][string]$ResourceGroup,
        [Parameter(Mandatory)][string]$AppName
    )

    if (-not (Test-AzureWebAppExists -ResourceGroup $ResourceGroup -AppName $AppName)) {
        throw "App '$AppName' does not exist in resource group '$ResourceGroup'. Create it first with install\azure\New-StockCalculatorAzure.ps1."
    }

    $packagePath = New-StockCalculatorPackage
    Start-AzureWebAppIfStopped -ResourceGroup $ResourceGroup -AppName $AppName

    Write-Host "Deploying to '$AppName'..."
    Invoke-AzureCli -Arguments @(
        'webapp', 'deploy', '--name', $AppName, '--resource-group', $ResourceGroup,
        '--src-path', $packagePath, '--type', 'zip', '--output', 'none') | Out-Null

    $hostName = Invoke-AzureCli -Arguments @(
        'webapp', 'show', '--name', $AppName, '--resource-group', $ResourceGroup,
        '--query', 'defaultHostName', '--output', 'tsv')
    Test-StockCalculatorEndpoint -BaseUrl "https://$hostName"
}

function Test-StockCalculatorEndpoint {
    param([Parameter(Mandatory)][string]$BaseUrl)

    $probeUrl = "$BaseUrl/"
    try {
        $response = Invoke-WebRequest -Uri $probeUrl -UseBasicParsing -TimeoutSec 180
        Write-Host "Deployed: $BaseUrl (probe returned HTTP $($response.StatusCode))."
    }
    catch {
        Write-Warning "Deployment finished, but the probe of $probeUrl failed: $($_.Exception.Message). The app may still be starting."
    }
}

Export-ModuleMember -Function Assert-AppName, Initialize-AzureCli, Invoke-AzureCli, Test-AzureWebAppExists, Set-StockCalculatorWebAppConfiguration, New-StockCalculatorPackage, Publish-StockCalculatorToAzure
