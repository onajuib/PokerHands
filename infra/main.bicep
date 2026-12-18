// Creates the one Azure resource this app needs: a Static Web App on the Free plan.
// The Free plan hosts the React page AND the Functions API (as "managed functions") for $0.
// Deploy into a resource group:  az deployment group create -g <group> -f infra/main.bicep

@description('Name of the Static Web App. Must be unique within the resource group.')
param name string = 'swa-pokerhands'

@description('Region. The Free plan is offered in: westus2, centralus, eastus2, westeurope, eastasia.')
@allowed([
  'westus2'
  'centralus'
  'eastus2'
  'westeurope'
  'eastasia'
])
param location string = 'eastus2'

resource staticWebApp 'Microsoft.Web/staticSites@2024-04-01' = {
  name: name
  location: location
  sku: {
    name: 'Free'
    tier: 'Free'
  }
  properties: {}
}

output name string = staticWebApp.name
output url string = 'https://${staticWebApp.properties.defaultHostname}'
