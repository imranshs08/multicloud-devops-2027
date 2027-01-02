variable "project_id" {
  description = "Official portfolio project identifier."
  type        = string
  default     = "AZ-4"

  validation {
    condition     = can(regex("^[A-Z0-9][A-Z0-9-]{2,24}$", var.project_id))
    error_message = "project_id must be 3-25 uppercase alphanumeric characters or hyphens (e.g., AZ-4)."
  }
}

variable "project_slug" {
  description = "Short lowercase workload slug used in deterministic Azure resource names."
  type        = string
  default     = "az04-iam-kv"

  validation {
    condition     = can(regex("^[a-z][a-z0-9-]{2,24}$", var.project_slug))
    error_message = "project_slug must be 3-25 lowercase letters, digits, or hyphens starting with a letter."
  }
}

variable "environment" {
  description = "Target deployment environment."
  type        = string
  default     = "dev"

  validation {
    condition     = contains(["dev", "stage", "prod"], var.environment)
    error_message = "environment must be one of: dev, stage, prod."
  }
}

variable "region" {
  description = "Azure region for Resource Group, Key Vault, Managed Identity, and Log Analytics."
  type        = string
  default     = "eastus"

  validation {
    condition     = length(trimspace(var.region)) >= 4 && length(trimspace(var.region)) <= 32
    error_message = "region must be a valid Azure region name between 4 and 32 characters."
  }
}

variable "owner" {
  description = "Owner handle or team responsible for cloud resources and FinOps cleanup."
  type        = string
  default     = "imran-devops-2027"

  validation {
    condition     = length(trimspace(var.owner)) >= 3
    error_message = "owner must be at least 3 non-whitespace characters."
  }
}

variable "cost_center" {
  description = "FinOps cost allocation identifier."
  type        = string
  default     = "portfolio-lab"

  validation {
    condition     = can(regex("^[a-z0-9-]{3,32}$", var.cost_center))
    error_message = "cost_center must be 3-32 lowercase alphanumeric characters or hyphens."
  }
}

variable "extra_tags" {
  description = "Optional additional tags merged with mandatory repository tags."
  type        = map(string)
  default     = {}
}

variable "key_vault_sku" {
  description = "Azure Key Vault pricing tier (standard or premium for HSM-backed keys)."
  type        = string
  default     = "standard"

  validation {
    condition     = contains(["standard", "premium"], var.key_vault_sku)
    error_message = "key_vault_sku must be 'standard' or 'premium'."
  }
}

variable "soft_delete_retention_days" {
  description = "Number of days soft-deleted Key Vault items are retained (Azure allows 7 to 90)."
  type        = number
  default     = 7

  validation {
    condition     = var.soft_delete_retention_days >= 7 && var.soft_delete_retention_days <= 90
    error_message = "soft_delete_retention_days must be between 7 and 90."
  }
}

variable "purge_protection_enabled" {
  description = "Enable Key Vault purge protection (default true for production security; set false only for ephemeral labs)."
  type        = bool
  default     = true
}

variable "allowed_ip_cidrs" {
  description = "List of trusted public IPv4 CIDRs (e.g., operator /32) permitted through Key Vault network ACLs. Never use 0.0.0.0/0."
  type        = list(string)
  default     = []

  validation {
    condition     = alltrue([for cidr in var.allowed_ip_cidrs : can(cidrhost(cidr, 0)) && cidr != "0.0.0.0/0"])
    error_message = "Each allowed_ip_cidrs entry must be a valid IPv4 CIDR block and must not be 0.0.0.0/0."
  }
}

variable "log_retention_days" {
  description = "Log Analytics Workspace retention in days (30-730; 30 days keeps lab cost minimal)."
  type        = number
  default     = 30

  validation {
    condition     = var.log_retention_days >= 30 && var.log_retention_days <= 730
    error_message = "log_retention_days must be between 30 and 730 days."
  }
}

variable "enable_conditional_access_mfa" {
  description = "Provision Entra ID Conditional Access MFA policy (requires Entra ID P1/P2 license; keep false on Entra Free tier)."
  type        = bool
  default     = false
}

variable "conditional_access_state" {
  description = "State of the Conditional Access MFA policy when enabled. Defaults to Report-Only to prevent accidental lockout."
  type        = string
  default     = "enabledForReportingButNotEnforced"

  validation {
    condition     = contains(["enabledForReportingButNotEnforced", "enabled", "disabled"], var.conditional_access_state)
    error_message = "conditional_access_state must be enabledForReportingButNotEnforced, enabled, or disabled."
  }
}

variable "break_glass_user_object_ids" {
  description = "Entra ID Object IDs of emergency break-glass accounts excluded from Conditional Access MFA."
  type        = list(string)
  default     = []
}

variable "alert_email_address" {
  description = "Optional email address for Azure Monitor Action Group security alerts (leave empty to create Action Group without email receiver)."
  type        = string
  default     = ""
}

locals {
  name_prefix = "${var.project_slug}-${var.environment}"

  # Mandatory 5-tag contract enforced across all 18 portfolio projects (see CONVENTIONS.md)
  common_tags = merge(
    var.extra_tags,
    {
      Project     = var.project_id
      Environment = var.environment
      Owner       = var.owner
      ManagedBy   = "terraform"
      CostCenter  = var.cost_center
    }
  )
}
