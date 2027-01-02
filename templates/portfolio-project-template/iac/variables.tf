variable "project_id" {
  description = "Official portfolio project identifier (e.g., AZ-4, AWS-1, CAP-1, OCP-1)."
  type        = string
  default     = "PORTFOLIO-TEMPLATE"

  validation {
    condition     = can(regex("^[A-Z0-9][A-Z0-9-]{2,24}$", var.project_id))
    error_message = "project_id must be 3-25 uppercase alphanumeric characters or hyphens (e.g., AZ-4, AWS-1)."
  }
}

variable "project_slug" {
  description = "Lowercase kebab-case workload slug used for deterministic resource naming."
  type        = string
  default     = "portfolio-demo"

  validation {
    condition     = can(regex("^[a-z][a-z0-9-]{2,40}$", var.project_slug))
    error_message = "project_slug must be 3-41 lowercase letters, digits, or hyphens starting with a letter."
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
  description = "Primary cloud region (e.g., eastus, centralindia, us-east-1, ap-south-1)."
  type        = string
  default     = "eastus"

  validation {
    condition     = length(trimspace(var.region)) >= 4 && length(trimspace(var.region)) <= 32
    error_message = "region must be a non-empty cloud region identifier between 4 and 32 characters."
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
  description = "Cost center or FinOps allocation code."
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
