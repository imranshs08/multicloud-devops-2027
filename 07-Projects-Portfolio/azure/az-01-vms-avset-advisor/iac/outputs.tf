output "resource_group_name" {
  description = "Name of the AZ-1 Azure Resource Group."
  value       = azurerm_resource_group.this.name
}

output "availability_set_name" {
  description = "Name of the 2-FD / 5-UD Availability Set."
  value       = azurerm_availability_set.this.name
}

output "linux_vm_name" {
  description = "Name of the Ubuntu 24.04 Linux VM."
  value       = azurerm_linux_virtual_machine.this.name
}

output "linux_vm_private_ip" {
  description = "Private IPv4 address of the Linux VM (zero Public IP)."
  value       = azurerm_network_interface.linux.private_ip_address
}

output "windows_vm_name" {
  description = "Name of the Windows Server 2022 VM (or 'disabled' when deploy_windows_vm = false)."
  value       = var.deploy_windows_vm ? azurerm_windows_virtual_machine.this[0].name : "disabled"
}

output "recovery_services_vault_name" {
  description = "Name of the Recovery Services Vault protecting the Linux VM."
  value       = azurerm_recovery_services_vault.this.name
}

output "log_analytics_workspace_id" {
  description = "Resource ID of the Log Analytics Workspace."
  value       = azurerm_log_analytics_workspace.this.id
}

output "common_tags" {
  description = "Mandatory 5-tag FinOps and ownership map applied to all taggable resources."
  value       = local.common_tags
}
