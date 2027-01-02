output "resource_group_name" {
  description = "Name of the AZ-2 Azure Resource Group."
  value       = azurerm_resource_group.this.name
}

output "load_balancer_public_ip" {
  description = "Zone-redundant Standard Load Balancer frontend Public IPv4 address."
  value       = azurerm_public_ip.lb.ip_address
}

output "nat_gateway_public_ip" {
  description = "Deterministic outbound egress Public IPv4 address attached to Azure NAT Gateway."
  value       = azurerm_public_ip.nat.ip_address
}

output "vmss_name" {
  description = "Name of the zone-balanced Linux Virtual Machine Scale Set."
  value       = azurerm_linux_virtual_machine_scale_set.this.name
}

output "vmss_id" {
  description = "Azure Resource Manager ID of the Linux VMSS."
  value       = azurerm_linux_virtual_machine_scale_set.this.id
}

output "autoscale_setting_name" {
  description = "Name of the Azure Monitor Autoscale setting attached to the VMSS."
  value       = azurerm_monitor_autoscale_setting.vmss.name
}

output "log_analytics_workspace_id" {
  description = "Resource ID of the Log Analytics Workspace receiving Load Balancer metrics."
  value       = azurerm_log_analytics_workspace.this.id
}

output "common_tags" {
  description = "Mandatory 5-tag FinOps and ownership map applied to all taggable resources."
  value       = local.common_tags
}
