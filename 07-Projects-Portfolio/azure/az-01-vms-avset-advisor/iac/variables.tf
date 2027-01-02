variable "project_id" {
  description = "Official portfolio project identifier."
  type        = string
  default     = "AZ-1"

  validation {
    condition     = can(regex("^[A-Z0-9][A-Z0-9-]{2,24}$", var.project_id))
    error_message = "project_id must be 3-25 uppercase alphanumeric characters or hyphens (e.g., AZ-1)."
  }
}

variable "project_slug" {
  description = "Short lowercase workload slug used for deterministic Azure resource names."
  type        = string
  default     = "az01-vm-avset"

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
  description = "Azure region for Resource Group, VNet, Availability Set, VMs, and Recovery Services Vault."
  type        = string
  default     = "eastus"

  validation {
    condition     = length(trimspace(var.region)) >= 4 && length(trimspace(var.region)) <= 32
    error_message = "region must be a valid Azure region identifier between 4 and 32 characters."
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

variable "vnet_cidr" {
  description = "Address space for the AZ-1 Virtual Network."
  type        = string
  default     = "10.10.0.0/16"

  validation {
    condition     = can(cidrhost(var.vnet_cidr, 0))
    error_message = "vnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "compute_subnet_cidr" {
  description = "Private compute subnet CIDR hosting Linux and Windows VMs (zero Public IPs)."
  type        = string
  default     = "10.10.1.0/24"

  validation {
    condition     = can(cidrhost(var.compute_subnet_cidr, 0))
    error_message = "compute_subnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "bastion_subnet_cidr" {
  description = "Dedicated AzureBastionSubnet CIDR (Azure requires at least /26)."
  type        = string
  default     = "10.10.250.0/26"

  validation {
    condition     = can(cidrhost(var.bastion_subnet_cidr, 0))
    error_message = "bastion_subnet_cidr must be a valid IPv4 CIDR block (minimum /26)."
  }
}

variable "enable_bastion" {
  description = "Provision Azure Bastion Host for browser-based SSH/RDP over HTTPS 443 (keep false when idle to save ~$0.19/hr)."
  type        = bool
  default     = false
}

variable "platform_fault_domain_count" {
  description = "Number of physical Fault Domains in the Availability Set (2 or 3)."
  type        = number
  default     = 2

  validation {
    condition     = var.platform_fault_domain_count >= 2 && var.platform_fault_domain_count <= 3
    error_message = "platform_fault_domain_count must be 2 or 3 for rack-level resilience."
  }
}

variable "platform_update_domain_count" {
  description = "Number of rolling Update Domains in the Availability Set (2 to 20)."
  type        = number
  default     = 5

  validation {
    condition     = var.platform_update_domain_count >= 2 && var.platform_update_domain_count <= 20
    error_message = "platform_update_domain_count must be between 2 and 20."
  }
}

variable "admin_username" {
  description = "Administrator username for Linux and Windows VMs (never root/admin/administrator)."
  type        = string
  default     = "azureops"

  validation {
    condition     = can(regex("^[a-z][a-z0-9_-]{2,19}$", var.admin_username)) && !contains(["root", "admin", "administrator"], var.admin_username)
    error_message = "admin_username must be 3-20 lowercase chars and cannot be root/admin/administrator."
  }
}

variable "ssh_public_key" {
  description = "OpenSSH public key (ssh-ed25519 or ssh-rsa) for the Linux VM. Supply via terraform.tfvars or TF_VAR_ssh_public_key."
  type        = string

  validation {
    condition     = can(regex("^ssh-(ed25519|rsa) [A-Za-z0-9+/=]+", var.ssh_public_key))
    error_message = "ssh_public_key must be a valid OpenSSH public key starting with ssh-ed25519 or ssh-rsa."
  }
}

variable "linux_vm_size" {
  description = "Azure VM size for the Linux VM (Standard_B1s minimizes lab spend)."
  type        = string
  default     = "Standard_B1s"

  validation {
    condition     = can(regex("^Standard_[A-Za-z0-9_]+$", var.linux_vm_size))
    error_message = "linux_vm_size must be a valid Azure Standard_* VM SKU."
  }
}

variable "data_disk_size_gb" {
  description = "Size in GiB of the separate Managed Data Disk attached to the Linux VM."
  type        = number
  default     = 32

  validation {
    condition     = var.data_disk_size_gb >= 16 && var.data_disk_size_gb <= 1024
    error_message = "data_disk_size_gb must be between 16 and 1024 GiB."
  }
}

variable "deploy_windows_vm" {
  description = "Deploy companion Windows Server 2022 VM in Fault Domain 1 of the Availability Set."
  type        = bool
  default     = true
}

variable "windows_vm_size" {
  description = "Azure VM size for the Windows Server 2022 VM."
  type        = string
  default     = "Standard_B2s"

  validation {
    condition     = can(regex("^Standard_[A-Za-z0-9_]+$", var.windows_vm_size))
    error_message = "windows_vm_size must be a valid Azure Standard_* VM SKU."
  }
}

variable "windows_admin_password" {
  description = "Complex password for the Windows VM when deploy_windows_vm = true. Supply via TF_VAR_windows_admin_password (never commit)."
  type        = string
  sensitive   = true
  default     = ""

  validation {
    condition     = !var.deploy_windows_vm || (length(var.windows_admin_password) >= 14 && can(regex("[A-Z]", var.windows_admin_password)) && can(regex("[a-z]", var.windows_admin_password)) && can(regex("[0-9]", var.windows_admin_password)))
    error_message = "When deploy_windows_vm is true, windows_admin_password must be >= 14 chars containing upper, lower, and digit."
  }
}

variable "auto_shutdown_time" {
  description = "Daily FinOps auto-shutdown time in HHmm 24-hour format (e.g., 2300)."
  type        = string
  default     = "2300"

  validation {
    condition     = can(regex("^([01][0-9]|2[0-3])[0-5][0-9]$", var.auto_shutdown_time))
    error_message = "auto_shutdown_time must be in 24-hour HHmm format (0000-2359)."
  }
}

variable "auto_shutdown_timezone" {
  description = "Windows timezone ID for the FinOps auto-shutdown schedule."
  type        = string
  default     = "India Standard Time"
}

variable "enable_delete_lock" {
  description = "Attach CanNotDelete Resource Lock at Resource Group scope (true for prod; false for disposable lab destroy)."
  type        = bool
  default     = false
}

variable "log_retention_days" {
  description = "Log Analytics Workspace retention in days (30-730)."
  type        = number
  default     = 30

  validation {
    condition     = var.log_retention_days >= 30 && var.log_retention_days <= 730
    error_message = "log_retention_days must be between 30 and 730 days."
  }
}

variable "alert_email_address" {
  description = "Optional email address for Azure Monitor Action Group alerts."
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
