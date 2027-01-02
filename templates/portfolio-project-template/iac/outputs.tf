output "name_prefix" {
  description = "Standardized naming prefix derived from project_slug and environment."
  value       = local.name_prefix
}

output "common_tags" {
  description = "Mandatory tags applied to all provisioned cloud resources."
  value       = local.common_tags
}

output "baseline_snapshot" {
  description = "Validated project baseline metadata from terraform_data."
  value       = terraform_data.project_baseline.output
}
