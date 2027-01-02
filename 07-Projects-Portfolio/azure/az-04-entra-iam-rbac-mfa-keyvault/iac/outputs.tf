output "resource_group_name" {
  description = "Name of the AZ-4 Azure Resource Group."
  value       = azurerm_resource_group.this.name
}

output "key_vault_name" {
  description = "Globally unique Azure Key Vault name."
  value       = azurerm_key_vault.this.name
}

output "key_vault_uri" {
  description = "Azure Key Vault HTTPS endpoint URI."
  value       = azurerm_key_vault.this.vault_uri
}

output "key_vault_id" {
  description = "Azure Resource Manager ID of the Key Vault."
  value       = azurerm_key_vault.this.id
}

output "workload_uami_client_id" {
  description = "Client ID of the User-Assigned Managed Identity for workload token requests."
  value       = azurerm_user_assigned_identity.workload.client_id
}

output "workload_uami_principal_id" {
  description = "Principal (Object) ID of the User-Assigned Managed Identity."
  value       = azurerm_user_assigned_identity.workload.principal_id
}

output "custom_role_definition_id" {
  description = "Resource ID of the custom least-privilege Azure RBAC role."
  value       = azurerm_role_definition.ops_auditor.role_definition_resource_id
}

output "entra_group_object_ids" {
  description = "Object IDs of the provisioned Microsoft Entra ID security groups."
  value = {
    devops_admins      = azuread_group.devops_admins.object_id
    kv_secrets_readers = azuread_group.kv_secrets_readers.object_id
    audit_readers      = azuread_group.audit_readers.object_id
  }
}

output "log_analytics_workspace_id" {
  description = "Resource ID of the Log Analytics Workspace receiving Key Vault audit logs."
  value       = azurerm_log_analytics_workspace.this.id
}

output "conditional_access_policy_state" {
  description = "State of the Conditional Access MFA policy, or 'disabled-by-flag' when Entra Free lab mode is active."
  value       = var.enable_conditional_access_mfa ? azuread_conditional_access_policy.require_mfa_devops_admins[0].state : "disabled-by-flag"
}

output "common_tags" {
  description = "Mandatory 5-tag FinOps and ownership map applied to all taggable resources."
  value       = local.common_tags
}
