# Microsoft Entra ID Security Groups — all Azure RBAC is assigned to groups, never individual users.

resource "azuread_group" "devops_admins" {
  display_name     = "${local.name_prefix}-devops-admins"
  description      = "AZ-4 DevOps administrators managing Key Vault secrets and operational workflows."
  security_enabled = true
  mail_enabled     = false
}

resource "azuread_group" "kv_secrets_readers" {
  display_name     = "${local.name_prefix}-kv-secrets-readers"
  description      = "AZ-4 read-only Key Vault secret consumers (Key Vault Secrets User)."
  security_enabled = true
  mail_enabled     = false
}

resource "azuread_group" "audit_readers" {
  display_name     = "${local.name_prefix}-audit-readers"
  description      = "AZ-4 security and compliance auditors assigned the custom read-only RBAC role."
  security_enabled = true
  mail_enabled     = false
}

# Optional Entra ID Conditional Access MFA policy.
# Gated by var.enable_conditional_access_mfa (default false) so Entra Free tenants deploy cleanly.
# Defaults to enabledForReportingButNotEnforced (Report-Only) and excludes break-glass accounts.
resource "azuread_conditional_access_policy" "require_mfa_devops_admins" {
  count = var.enable_conditional_access_mfa ? 1 : 0

  display_name = "${local.name_prefix}-require-mfa-devops-admins"
  state        = var.conditional_access_state

  conditions {
    client_app_types = ["all"]

    applications {
      included_applications = ["All"]
    }

    users {
      included_groups = [azuread_group.devops_admins.object_id]
      excluded_users  = var.break_glass_user_object_ids
    }
  }

  grant_controls {
    operator          = "OR"
    built_in_controls = ["mfa"]
  }
}
