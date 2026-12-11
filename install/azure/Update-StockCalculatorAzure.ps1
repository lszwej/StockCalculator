#Requires -Version 5.1
<#
.SYNOPSIS
    Builds StockCalculator from the current working tree and deploys it to an existing Azure web app.
.EXAMPLE
    .\install\azure\Update-StockCalculatorAzure.ps1
#>
[CmdletBinding()]
param(
    [string]$AppName = 'stockcalculator-202612102048',
    [string]$ResourceGroup = 'rg-stockcalculator',
    [string]$TenantId
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'StockCalculatorAzure.psm1') -Force

Assert-AppName -AppName $AppName
Initialize-AzureCli -TenantId $TenantId
Publish-StockCalculatorToAzure -ResourceGroup $ResourceGroup -AppName $AppName
