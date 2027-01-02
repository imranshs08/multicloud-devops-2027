variable "project_id" {
  description = "Official portfolio project identifier."
  type        = string
  default     = "AZ-2"

  validation {
    condition     = can(regex("^[A-Z0-9][A-Z0-9-]{2,24}$", var.project_id))
    error_message = "project_id must be 3-25 uppercase alphanumeric characters or hyphens (e.g., AZ-2)."
  }
}

variable "project_slug" {
  description = "Short lowercase workload slug used for deterministic Azure resource names."
  type        = string
  default     = "az02-ha-vmss"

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
  description = "Zone-enabled Azure region supporting Availability Zones 1, 2, and 3 (e.g., eastus, eastus2, westeurope, centralindia)."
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
  description = "Address space for the AZ-2 Virtual Network."
  type        = string
  default     = "10.20.0.0/16"

  validation {
    condition     = can(cidrhost(var.vnet_cidr, 0))
    error_message = "vnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "app_subnet_cidr" {
  description = "Private subnet CIDR hosting the Linux VMSS instances."
  type        = string
  default     = "10.20.1.0/24"

  validation {
    condition     = can(cidrhost(var.app_subnet_cidr, 0))
    error_message = "app_subnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "allowed_http_cidrs" {
  description = "Trusted client IPv4 CIDRs allowed inbound HTTP (port 80) through the subnet NSG. Replace with your /32 IP in terraform.tfvars; never 0.0.0.0/0."
  type        = list(string)
  default     = ["203.0.113.0/24"]

  validation {
    condition     = length(var.allowed_http_cidrs) > 0 && alltrue([for c in var.allowed_http_cidrs : can(cidrhost(c, 0)) && c != "0.0.0.0/0"])
    error_message = "allowed_http_cidrs must contain at least one valid IPv4 CIDR block and must not include 0.0.0.0/0."
  }
}

variable "vmss_sku" {
  description = "Azure VM size for VMSS instances (Standard_B1s keeps lab spend minimal)."
  type        = string
  default     = "Standard_B1s"

  validation {
    condition     = can(regex("^Standard_[A-Za-z0-9_]+$", var.vmss_sku))
    error_message = "vmss_sku must be a valid Azure Standard_* VM SKU name."
  }
}

variable "admin_username" {
  description = "Linux administrator username for VMSS instances (SSH key auth only)."
  type        = string
  default     = "azureops"

  validation {
    condition     = can(regex("^[a-z][a-z0-9_-]{2,24}$", var.admin_username)) && !contains(["root", "admin", "administrator"], var.admin_username)
    error_message = "admin_username must be 3-25 lowercase characters and cannot be root/admin/administrator."
  }
}

variable "ssh_public_key" {
  description = "SSH public key (ssh-ed25519 or ssh-rsa) injected into VMSS instances. Supply via terraform.tfvars or TF_VAR_ssh_public_key."
  type        = string

  validation {
    condition     = can(regex("^ssh-(ed25519|rsa) [A-Za-z0-9+/=]+", var.ssh_public_key))
    error_message = "ssh_public_key must be a valid OpenSSH public key starting with ssh-ed25519 or ssh-rsa."
  }
}

variable "availability_zones" {
  description = "Azure Availability Zones across which the Standard LB PIP and VMSS span."
  type        = list(string)
  default     = ["1", "2", "3"]

  validation {
    condition     = length(var.availability_zones) == 3 && alltrue([for z in var.availability_zones : contains(["1", "2", "3"], z)])
    error_message = "availability_zones must span all 3 zones [\"1\", \"2\", \"3\"] for HA zone redundancy."
  }
}

variable "min_instances" {
  description = "Minimum VMSS instance count enforced by Azure Monitor Autoscale (must be >= 2 for HA)."
  type        = number
  default     = 2

  validation {
    condition     = var.min_instances >= 2 && var.min_instances <= 10
    error_message = "min_instances must be between 2 and 10 to guarantee multi-zone high availability."
  }
}

variable "max_instances" {
  description = "Maximum VMSS instance count enforced by Azure Monitor Autoscale (must be >= min_instances and <= 10)."
  type        = number
  default     = 5

  validation {
    condition     = var.max_instances >= var.min_instances && var.max_instances <= 10
    error_message = "max_instances must be greater than or equal to min_instances and at most 10."
  }
}

variable "default_instances" {
  description = "Initial and fallback VMSS instance count."
  type        = number
  default     = 2

  validation {
    condition     = var.default_instances >= var.min_instances && var.default_instances <= var.max_instances
    error_message = "default_instances must fall between min_instances and max_instances."
  }
}

variable "log_retention_days" {
  description = "Log Analytics Workspace retention in days (30-730; 30 keeps lab cost low)."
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
