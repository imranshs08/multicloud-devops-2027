# Zero-cost Terraform unit & security policy tests using native mock providers ($0 Azure spend).
# Run with: terraform init -backend=false && terraform test

mock_provider "azurerm" {
  mock_data "azurerm_client_config" {
    defaults = {
      tenant_id       = "00000000-0000-0000-0000-000000000000"
      subscription_id = "00000000-0000-0000-0000-000000000001"
      object_id       = "00000000-0000-0000-0000-000000000002"
      client_id       = "00000000-0000-0000-0000-000000000003"
    }
  }

  mock_resource "azurerm_resource_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az04-iam-kv-dev"
    }
  }

  mock_resource "azurerm_key_vault" {
    defaults = {
      id        = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az04-iam-kv-dev/providers/Microsoft.KeyVault/vaults/kv-az04-dev-ab12cd"
      vault_uri = "https://kv-az04-dev-ab12cd.vault.azure.net/"
    }
  }

  mock_resource "azurerm_user_assigned_identity" {
    defaults = {
      id           = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az04-iam-kv-dev/providers/Microsoft.ManagedIdentity/userAssignedIdentities/uami-az04-iam-kv-dev-workload"
      client_id    = "11111111-1111-1111-1111-111111111111"
      principal_id = "22222222-2222-2222-2222-222222222222"
    }
  }

  mock_resource "azurerm_role_definition" {
    defaults = {
      role_definition_resource_id = "/subscriptions/00000000-0000-0000-0000-000000000001/providers/Microsoft.Authorization/roleDefinitions/33333333-3333-3333-3333-333333333333"
    }
  }

  mock_resource "azurerm_log_analytics_workspace" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az04-iam-kv-dev/providers/Microsoft.OperationalInsights/workspaces/law-az04-iam-kv-dev"
    }
  }

  mock_resource "azurerm_monitor_action_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az04-iam-kv-dev/providers/Microsoft.Insights/actionGroups/ag-az04-iam-kv-dev-secops"
    }
  }
}

mock_provider "azuread" {
  mock_resource "azuread_group" {
    defaults = {
      object_id = "44444444-4444-4444-4444-444444444444"
    }
  }
}

mock_provider "random" {
  mock_resource "random_string" {
    defaults = {
      result = "ab12cd"
    }
  }
}

run "verify_zero_trust_key_vault_rbac_and_tags" {
  command = plan

  variables {
    environment              = "dev"
    region                   = "eastus"
    purge_protection_enabled = true
    allowed_ip_cidrs         = ["203.0.113.10/32"]
  }

  assert {
    condition     = azurerm_key_vault.this.rbac_authorization_enabled == true
    error_message = "Key Vault MUST enforce Azure RBAC authorization (never legacy access policies)."
  }

  assert {
    condition     = azurerm_key_vault.this.network_acls[0].default_action == "Deny"
    error_message = "Key Vault network_acls default_action MUST be Deny."
  }

  assert {
    condition     = azurerm_key_vault.this.network_acls[0].bypass == "AzureServices"
    error_message = "Key Vault network_acls bypass MUST be AzureServices."
  }

  assert {
    condition     = azurerm_key_vault.this.purge_protection_enabled == true
    error_message = "Key Vault purge_protection_enabled MUST default to true."
  }

  assert {
    condition     = azurerm_key_vault.this.soft_delete_retention_days == 7
    error_message = "Expected default lab soft_delete_retention_days to be 7."
  }

  assert {
    condition     = alltrue([for a in azurerm_role_definition.ops_auditor.permissions[0].actions : !strcontains(a, "*")])
    error_message = "Custom RBAC role actions MUST NOT contain wildcard '*' permissions."
  }

  assert {
    condition     = contains(azurerm_role_definition.ops_auditor.permissions[0].not_actions, "Microsoft.Authorization/roleAssignments/write")
    error_message = "Custom RBAC role MUST explicitly block roleAssignments/write escalation in not_actions."
  }

  assert {
    condition     = contains(azurerm_role_definition.ops_auditor.permissions[0].not_actions, "Microsoft.KeyVault/vaults/delete")
    error_message = "Custom RBAC role MUST explicitly block Key Vault deletion in not_actions."
  }

  assert {
    condition     = azurerm_role_assignment.uami_kv_secrets_user.role_definition_name == "Key Vault Secrets User"
    error_message = "Workload UAMI MUST be scoped to least-privilege 'Key Vault Secrets User'."
  }

  assert {
    condition     = output.common_tags["Project"] == "AZ-4" && output.common_tags["Environment"] == "dev" && output.common_tags["Owner"] == "imran-devops-2027" && output.common_tags["ManagedBy"] == "terraform" && output.common_tags["CostCenter"] == "portfolio-lab"
    error_message = "All 5 mandatory portfolio tags must be enforced on AZ-4 resources."
  }

  assert {
    condition     = length(azuread_conditional_access_policy.require_mfa_devops_admins) == 0
    error_message = "Conditional Access MFA policy must stay gated off by default for Entra Free tier safety."
  }
}

run "verify_conditional_access_mfa_defaults_to_report_only" {
  command = plan

  variables {
    enable_conditional_access_mfa = true
    break_glass_user_object_ids   = ["55555555-5555-5555-5555-555555555555"]
  }

  assert {
    condition     = length(azuread_conditional_access_policy.require_mfa_devops_admins) == 1
    error_message = "Conditional Access MFA policy should be created when enable_conditional_access_mfa = true."
  }

  assert {
    condition     = azuread_conditional_access_policy.require_mfa_devops_admins[0].state == "enabledForReportingButNotEnforced"
    error_message = "Conditional Access MFA policy MUST default to Report-Only (enabledForReportingButNotEnforced) for lockout safety."
  }
}

run "reject_invalid_environment" {
  command = plan

  variables {
    environment = "qa-invalid"
  }

  expect_failures = [
    var.environment,
  ]
}

run "reject_invalid_soft_delete_retention" {
  command = plan

  variables {
    soft_delete_retention_days = 3
  }

  expect_failures = [
    var.soft_delete_retention_days,
  ]
}

run "reject_invalid_log_retention" {
  command = plan

  variables {
    log_retention_days = 14
  }

  expect_failures = [
    var.log_retention_days,
  ]
}

run "reject_open_world_cidr" {
  command = plan

  variables {
    allowed_ip_cidrs = ["0.0.0.0/0"]
  }

  expect_failures = [
    var.allowed_ip_cidrs,
  ]
}
