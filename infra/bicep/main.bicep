
param location string = resourceGroup().location
param baseName string

// Cosmos DB account
resource cosmos 'Microsoft.DocumentDB/databaseAccounts@2023-04-15' = {
  name: '${baseName}-cosmos'
  location: location
  kind: 'GlobalDocumentDB'
  properties: {
    databaseAccountOfferType: 'Standard'
    locations: [
      {
        locationName: location
        failoverPriority: 0
        isZoneRedundant: false
      }
    ]
    capabilities: [ { name: 'EnableServerless' } ]
  }
}

resource cosmosDb 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2023-04-15' = {
  name: '${cosmos.name}/cmsdb'
  properties: { resource: { id: 'cmsdb' } }
}

resource cosmosContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-04-15' = {
  name: '${cosmos.name}/${cosmosDb.name}/posts'
  properties: {
    resource: {
      id: 'posts'
      partitionKey: { paths: ['/id'], kind: 'Hash' }
    }
  }
}

// Storage Account
resource storage 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: '${baseName}stg'
  location: location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
}

// Containers: media, media-resized
resource stgBlob 'Microsoft.Storage/storageAccounts/blobServices/containers@2023-01-01' = {
  name: '${storage.name}/default/media'
}
resource stgBlob2 'Microsoft.Storage/storageAccounts/blobServices/containers@2023-01-01' = {
  name: '${storage.name}/default/media-resized'
}

// Outputs for app settings
output cosmosEndpoint string = cosmos.properties.documentEndpoint
output cosmosDbName string = 'cmsdb'
output cosmosContainerName string = 'posts'
output storageAccountName string = storage.name
