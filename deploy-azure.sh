#!/bin/bash

# Azure Deployment Script for Virtual Event Ticketing System

RESOURCE_GROUP="VirtualEventRG"
LOCATION="eastus"
WEB_APP_NAME="virtualevent-ticketing"
SQL_SERVER_NAME="virtualevent-sql-server"
SQL_ADMIN_USERNAME="sqladmin"
DATABASE_NAME="eventsdb"

echo "Starting Azure deployment..."

# Login to Azure
echo "Logging in to Azure..."
az login

# Create Resource Group
echo "Creating resource group: $RESOURCE_GROUP"
az group create --name $RESOURCE_GROUP --location $LOCATION

# Prompt for SQL password
echo "Enter SQL Administrator password:"
read -s SQL_ADMIN_PASSWORD

# Deploy ARM Template
echo "Deploying Azure resources..."
az deployment group create \
    --resource-group $RESOURCE_GROUP \
    --template-file ./azure-deploy.json \
    --parameters \
        webAppName=$WEB_APP_NAME \
        sqlServerName=$SQL_SERVER_NAME \
        sqlAdministratorLogin=$SQL_ADMIN_USERNAME \
        sqlAdministratorPassword=$SQL_ADMIN_PASSWORD \
        databaseName=$DATABASE_NAME

# Build and publish
echo "Building and publishing application..."
dotnet publish -c Release -o ./publish

# Create zip file
cd publish
zip -r ../app.zip .
cd ..

# Deploy to Azure App Service
echo "Deploying to Azure App Service..."
az webapp deployment source config-zip \
    --resource-group $RESOURCE_GROUP \
    --name $WEB_APP_NAME \
    --src app.zip

echo "Deployment completed!"
echo "Visit: https://$WEB_APP_NAME.azurewebsites.net"