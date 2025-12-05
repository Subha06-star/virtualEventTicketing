# Azure Deployment Script for Virtual Event Ticketing System

param(
    [string]$ResourceGroupName = "VirtualEventRG",
    [string]$Location = "eastus",
    [string]$WebAppName = "virtualevent-ticketing",
    [string]$SqlServerName = "virtualevent-sql-server",
    [string]$SqlAdminUsername = "sqladmin",
    [SecureString]$SqlAdminPassword
)

Write-Host "Starting Azure deployment..." -ForegroundColor Green

# Login to Azure
Write-Host "Logging in to Azure..." -ForegroundColor Yellow
Connect-AzAccount

# Create Resource Group
Write-Host "Creating resource group: $ResourceGroupName" -ForegroundColor Yellow
New-AzResourceGroup -Name $ResourceGroupName -Location $Location -Force

# Deploy ARM Template
Write-Host "Deploying Azure resources..." -ForegroundColor Yellow
$deployment = New-AzResourceGroupDeployment `
    -ResourceGroupName $ResourceGroupName `
    -TemplateFile "./azure-deploy.json" `
    -webAppName $WebAppName `
    -sqlServerName $SqlServerName `
    -sqlAdministratorLogin $SqlAdminUsername `
    -sqlAdministratorPassword $SqlAdminPassword `
    -databaseName "eventsdb" `
    -Verbose

if ($deployment.ProvisioningState -eq "Succeeded") {
    Write-Host "Azure resources deployed successfully!" -ForegroundColor Green
    Write-Host "Web App URL: $($deployment.Outputs.webAppUrl.Value)" -ForegroundColor Cyan
    Write-Host "SQL Server: $($deployment.Outputs.sqlServerFqdn.Value)" -ForegroundColor Cyan
    
    # Publish the application
    Write-Host "`nPublishing application to Azure..." -ForegroundColor Yellow
    dotnet publish -c Release -o ./publish
    
    Compress-Archive -Path ./publish/* -DestinationPath ./app.zip -Force
    
    Publish-AzWebApp -ResourceGroupName $ResourceGroupName `
        -Name $WebAppName `
        -ArchivePath ./app.zip `
        -Force
    
    Write-Host "Application published successfully!" -ForegroundColor Green
    Write-Host "Visit: https://$WebAppName.azurewebsites.net" -ForegroundColor Cyan
} else {
    Write-Host "Deployment failed!" -ForegroundColor Red
}