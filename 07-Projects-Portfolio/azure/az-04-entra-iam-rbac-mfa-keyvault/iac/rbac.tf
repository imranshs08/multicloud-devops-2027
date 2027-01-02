# User-Assigned Managed Identity for workloads accessing Key Vault without static secrets.
resource "azurerm_user_assigned_identity" "workload" {
  name                = "uami-${local.name_prefix}-workload"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  tags                = local.common_tags
}

# Custom Least-Privilege RBAC Role scoped strictly to this Resource Group.
# Grants operational read/audit visibility while explicitly blocking RBAC escalation and vault deletion.
resource "azurerm_role_definition" "ops_auditor" {
  name        = "AZ04 Ops Auditor (${local.name_prefix})"
  scope       = azurerm_resource_group.this.id
  description = "Least-privilege read and diagnostic audit role for AZ-4; explicitly blocks RBAC escalation and Key Vault deletion."

  permissions {
    actions = [
      "Microsoft.Resources/subscriptions/resourceGroups/read",
      "Microsoft.KeyVault/vaults/read",
      "Microsoft.KeyVault/vaults/secrets/readMetadata/action",
      "Microsoft.ManagedIdentity/userAssignedIdentities/read",
      "Microsoft.OperationalInsights/workspaces/read",
      "Microsoft.OperationalInsights/workspaces/query/read",
      "Microsoft.Insights/alertRules/read",
      "Microsoft.Insights/diagnosticSettings/read",
    ]

    not_actions = [
      "Microsoft.Authorization/roleAssignments/write",
      "Microsoft.Authorization/roleAssignments/delete",
      "Microsoft.Authorization/roleDefinitions/write",
      "Microsoft.Authorization/roleDefinitions/delete",
      "Microsoft.KeyVault/vaults/delete",
      "Microsoft.KeyVault/locations/deletedVaults/purge/action",
    ]

    data_actions = []

    not_data_actions = [
      "Microsoft.KeyVault/vaults/secrets/delete",
      "Microsoft.KeyVault/vaults/secrets/purge/action",
    ]
  }

  assignable_scopes = [
    azurerm_resource_group.this.id,
  ]
}

# Assign User-Assigned Managed Identity least-privilege Key Vault Secrets User at Key Vault scope.
resource "azurerm_role_assignment" "uami_kv_secrets_user" {
  scope                = azurerm_key_vault.this.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_user_assigned_identity.workload.principal_id
}

# Assign Entra kv-secrets-readers group Key Vault Secrets User at Key Vault scope.
resource "azurerm_role_assignment" "group_kv_secrets_readers" {
  scope                = azurerm_key_vault.this.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azuread_group.kv_secrets_readers.object_id
}

# Assign Entra devops-admins group Key Vault Secrets Officer at Key Vault scope.
resource "azurerm_role_assignment" "group_devops_admins_kv_officer" {
  scope                = azurerm_key_vault.this.id
  role_definition_name = "Key Vault Secrets Officer"
  principal_id         = azuread_group.devops_admins.object_id
}

# Assign Entra audit-readers group our Custom Least-Privilege Role at Resource Group scope.
resource "azurerm_role_assignment" "group_audit_readers_custom" {
  scope              = azurerm_resource_group.this.id
  role_definition_id = azurerm_role_definition.ops_auditor.role_definition_resource_id
  principal_id       = azuread_group.audit_readers.object_id
}
