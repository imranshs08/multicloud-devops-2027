# Hardened Azure Key Vault using modern Azure RBAC authorization (zero legacy access policies).
resource "azurerm_key_vault" "this" {
  name                        = "kv-az04-${var.environment}-${random_string.kv_suffix.result}"
  location                    = azurerm_resource_group.this.location
  resource_group_name         = azurerm_resource_group.this.name
  tenant_id                   = data.azurerm_client_config.current.tenant_id
  sku_name                    = var.key_vault_sku
  rbac_authorization_enabled  = true
  soft_delete_retention_days  = var.soft_delete_retention_days
  purge_protection_enabled    = var.purge_protection_enabled
  enabled_for_disk_encryption = false

  network_acls {
    default_action = "Deny"
    bypass         = "AzureServices"
    ip_rules       = var.allowed_ip_cidrs
  }

  tags = local.common_tags
}

# Stream Key Vault audit & policy evaluation logs plus metrics to Log Analytics.
resource "azurerm_monitor_diagnostic_setting" "keyvault" {
  name                       = "diag-kv-${local.name_prefix}"
  target_resource_id         = azurerm_key_vault.this.id
  log_analytics_workspace_id = azurerm_log_analytics_workspace.this.id

  enabled_log {
    category = "AuditEvent"
  }

  enabled_log {
    category = "AzurePolicyEvaluationDetails"
  }

  enabled_metric {
    category = "AllMetrics"
  }
}
