# Zero-cost Terraform native unit tests (`terraform test`).
# When you add cloud providers (`aws` or `azurerm`), add a mock block here:
#
#   mock_provider "aws" {}
#   mock_provider "azurerm" {}
#
# Run locally with:
#   terraform init -backend=false && terraform test

run "valid_defaults_emit_mandatory_tags" {
  command = plan

  variables {
    project_id   = "AZ-4"
    project_slug = "entra-iam-kv"
    environment  = "dev"
    region       = "eastus"
    owner        = "imran-devops-2027"
    cost_center  = "portfolio-lab"
  }

  assert {
    condition     = output.name_prefix == "entra-iam-kv-dev"
    error_message = "Expected deterministic name_prefix '<project_slug>-<environment>'."
  }

  assert {
    condition     = output.common_tags["Project"] == "AZ-4"
    error_message = "Mandatory tag 'Project' must match var.project_id."
  }

  assert {
    condition     = output.common_tags["Environment"] == "dev"
    error_message = "Mandatory tag 'Environment' must match var.environment."
  }

  assert {
    condition     = output.common_tags["Owner"] == "imran-devops-2027"
    error_message = "Mandatory tag 'Owner' must match var.owner."
  }

  assert {
    condition     = output.common_tags["ManagedBy"] == "terraform"
    error_message = "Mandatory tag 'ManagedBy' must always be 'terraform'."
  }

  assert {
    condition     = output.common_tags["CostCenter"] == "portfolio-lab"
    error_message = "Mandatory tag 'CostCenter' must match var.cost_center."
  }
}

run "reject_invalid_environment" {
  command = plan

  variables {
    environment = "sandbox-invalid"
  }

  expect_failures = [
    var.environment,
  ]
}

run "reject_lowercase_project_id" {
  command = plan

  variables {
    project_id = "az-4"
  }

  expect_failures = [
    var.project_id,
  ]
}
