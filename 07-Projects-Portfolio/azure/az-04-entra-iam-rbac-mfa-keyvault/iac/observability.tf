# Azure Monitor Action Group & KQL Scheduled Query Alert Rules for Key Vault & RBAC Security.

resource "azurerm_monitor_action_group" "secops" {
  name                = "ag-${local.name_prefix}-secops"
  resource_group_name = azurerm_resource_group.this.name
  short_name          = "az04secops"
  tags                = local.common_tags

  dynamic "email_receiver" {
    for_each = trimspace(var.alert_email_address) != "" ? [var.alert_email_address] : []
    content {
      name                    = "secops-primary"
      email_address           = email_receiver.value
      use_common_alert_schema = true
    }
  }
}

# Alert 1: Repeated Key Vault 403 / Forbidden access attempts within 5 minutes.
resource "azurerm_monitor_scheduled_query_rules_alert_v2" "kv_forbidden_spike" {
  name                 = "alert-${local.name_prefix}-kv-403-spike"
  resource_group_name  = azurerm_resource_group.this.name
  location             = azurerm_resource_group.this.location
  description          = "Fires when Azure Key Vault records >= 5 HTTP 403 / Forbidden secret operations in 5 minutes."
  severity             = 2
  enabled              = true
  scopes               = [azurerm_log_analytics_workspace.this.id]
  evaluation_frequency = "PT5M"
  window_duration      = "PT5M"

  criteria {
    query                   = <<-KQL
      AzureDiagnostics
      | where ResourceProvider == "MICROSOFT.KEYVAULT"
      | where toint(httpStatusCode_d) == 403 or ResultType == "Forbidden"
      | summarize DeniedCount = count() by CallerIPAddress, identity_claim_oid_g, Resource
    KQL
    time_aggregation_method = "Count"
    operator                = "GreaterThanOrEqual"
    threshold               = 5

    failing_periods {
      minimum_failing_periods_to_trigger_alert = 1
      number_of_evaluation_periods             = 1
    }
  }

  action {
    action_groups = [azurerm_monitor_action_group.secops.id]
  }

  tags = local.common_tags
}

# Alert 2: Key Vault secret deletion, purge, or firewall/ACL modification.
resource "azurerm_monitor_scheduled_query_rules_alert_v2" "kv_destructive_or_acl_change" {
  name                 = "alert-${local.name_prefix}-kv-destructive-ops"
  resource_group_name  = azurerm_resource_group.this.name
  location             = azurerm_resource_group.this.location
  description          = "Fires immediately on any Key Vault secret deletion, purge, or VaultPatch/network ACL modification."
  severity             = 1
  enabled              = true
  scopes               = [azurerm_log_analytics_workspace.this.id]
  evaluation_frequency = "PT5M"
  window_duration      = "PT5M"

  criteria {
    query                   = <<-KQL
      AzureDiagnostics
      | where ResourceProvider == "MICROSOFT.KEYVAULT"
      | where OperationName in ("SecretDelete", "SecretPurge", "VaultPatch", "VaultDelete")
      | project TimeGenerated, Resource, OperationName, ResultType, CallerIPAddress, identity_claim_oid_g
    KQL
    time_aggregation_method = "Count"
    operator                = "GreaterThanOrEqual"
    threshold               = 1

    failing_periods {
      minimum_failing_periods_to_trigger_alert = 1
      number_of_evaluation_periods             = 1
    }
  }

  action {
    action_groups = [azurerm_monitor_action_group.secops.id]
  }

  tags = local.common_tags
}
