variable "project_id" {
  description = "Portfolio project identifier aligned with Desktop Command Center."
  type        = string
  default     = "AZ-3"

  validation {
    condition     = can(regex("^[A-Z0-9-]{3,25}$", var.project_id))
    error_message = "project_id must match ^[A-Z0-9-]{3,25}$ (e.g., AZ-3)."
  }
}

variable "project_slug" {
  description = "Lowercase prefix for Azure network resource names."
  type        = string
  default     = "az03-hubspoke"

  validation {
    condition     = can(regex("^[a-z0-9-]{3,24}$", var.project_slug))
    error_message = "project_slug must be 3-24 lowercase alphanumeric characters or hyphens."
  }
}

variable "environment" {
  description = "Target deployment environment (dev, stage, or prod)."
  type        = string
  default     = "dev"

  validation {
    condition     = contains(["dev", "stage", "prod"], var.environment)
    error_message = "environment must be one of: dev, stage, prod."
  }
}

variable "owner" {
  description = "Accountable owner tag for FinOps and security notifications."
  type        = string
  default     = "imran-devops-2027"
}

variable "cost_center" {
  description = "FinOps cost center tag."
  type        = string
  default     = "portfolio-lab"
}

variable "primary_location" {
  description = "Primary Azure region hosting Hub and Spoke-App VNets."
  type        = string
  default     = "eastus"
}

variable "dr_location" {
  description = "Secondary Azure region hosting Spoke-DR VNet for Global VNet Peering."
  type        = string
  default     = "westus2"

  validation {
    condition     = length(trimspace(var.dr_location)) >= 4
    error_message = "dr_location must be a valid Azure region name distinct from primary_location."
  }
}

variable "hub_vnet_cidr" {
  description = "Address space for the Hub VNet in primary_location."
  type        = string
  default     = "10.30.0.0/16"

  validation {
    condition     = can(cidrhost(var.hub_vnet_cidr, 0))
    error_message = "hub_vnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "spoke_app_vnet_cidr" {
  description = "Address space for the Spoke-App VNet in primary_location."
  type        = string
  default     = "10.31.0.0/16"

  validation {
    condition     = can(cidrhost(var.spoke_app_vnet_cidr, 0))
    error_message = "spoke_app_vnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "spoke_dr_vnet_cidr" {
  description = "Address space for the Spoke-DR VNet in dr_location (Global Peering target)."
  type        = string
  default     = "10.32.0.0/16"

  validation {
    condition     = can(cidrhost(var.spoke_dr_vnet_cidr, 0))
    error_message = "spoke_dr_vnet_cidr must be a valid IPv4 CIDR block."
  }
}

variable "hub_bastion_subnet_cidr" {
  description = "Exact /26 minimum AzureBastionSubnet prefix inside Hub VNet."
  type        = string
  default     = "10.30.0.0/26"

  validation {
    condition     = can(cidrhost(var.hub_bastion_subnet_cidr, 0)) && tonumber(split("/", var.hub_bastion_subnet_cidr)[1]) <= 26
    error_message = "AzureBastionSubnet must be a valid CIDR with prefix length /26 or larger (e.g., 10.30.0.0/26)."
  }
}

variable "hub_nva_subnet_cidr" {
  description = "Inspection NVA / Firewall subnet inside Hub VNet."
  type        = string
  default     = "10.30.1.0/24"
}

variable "hub_shared_subnet_cidr" {
  description = "Shared services subnet inside Hub VNet."
  type        = string
  default     = "10.30.2.0/24"
}

variable "spoke_web_subnet_cidr" {
  description = "Web tier subnet inside Spoke-App VNet."
  type        = string
  default     = "10.31.1.0/24"
}

variable "spoke_app_subnet_cidr" {
  description = "Application tier subnet inside Spoke-App VNet."
  type        = string
  default     = "10.31.2.0/24"
}

variable "spoke_data_subnet_cidr" {
  description = "Private data tier subnet inside Spoke-App VNet."
  type        = string
  default     = "10.31.3.0/24"
}

variable "dr_app_subnet_cidr" {
  description = "DR application subnet inside Spoke-DR VNet."
  type        = string
  default     = "10.32.1.0/24"
}

variable "dr_data_subnet_cidr" {
  description = "DR standby database subnet inside Spoke-DR VNet."
  type        = string
  default     = "10.32.2.0/24"
}

variable "nva_next_hop_ip" {
  description = "Private IP of the central Hub Firewall / NVA inside snet-nva-inspection."
  type        = string
  default     = "10.30.1.4"

  validation {
    condition     = can(regex("^10\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}$", var.nva_next_hop_ip))
    error_message = "nva_next_hop_ip must be a valid RFC1918 10.x.x.x private IPv4 address."
  }
}

variable "allowed_https_source_cidr" {
  description = "Trusted corporate or hub ingress CIDR allowed to reach snet-web TCP/443 (never 0.0.0.0/0 for admin ports)."
  type        = string
  default     = "10.30.0.0/16"

  validation {
    condition     = can(cidrhost(var.allowed_https_source_cidr, 0))
    error_message = "allowed_https_source_cidr must be a valid IPv4 CIDR block."
  }
}

variable "enable_nat_gateway" {
  description = "Provision Azure NAT Gateway + Standard Static PIP for deterministic outbound SNAT (set false for $0 skeleton lab)."
  type        = bool
  default     = true
}

variable "enable_forced_tunneling" {
  description = "Add 0.0.0.0/0 -> VirtualAppliance UDR on spoke route tables (enable when live Firewall/NVA is running at nva_next_hop_ip)."
  type        = bool
  default     = false
}

variable "private_dns_zone_name" {
  description = "Internal Azure Private DNS zone linked across Hub, Spoke-App, and Spoke-DR VNets."
  type        = string
  default     = "internal.az03.corp"
}

variable "log_analytics_retention_days" {
  description = "Log Analytics workspace retention in days (30 days recommended for FinOps lab)."
  type        = number
  default     = 30

  validation {
    condition     = var.log_analytics_retention_days >= 30 && var.log_analytics_retention_days <= 730
    error_message = "log_analytics_retention_days must be between 30 and 730."
  }
}

variable "alert_email" {
  description = "Destination email address for Azure Monitor network drift alerts."
  type        = string
  default     = "sre-alerts@example.com"
}

locals {
  name_prefix = "${var.project_slug}-${var.environment}"

  common_tags = {
    Project     = var.project_id
    Environment = var.environment
    Owner       = var.owner
    ManagedBy   = "terraform"
    CostCenter  = var.cost_center
  }
}
