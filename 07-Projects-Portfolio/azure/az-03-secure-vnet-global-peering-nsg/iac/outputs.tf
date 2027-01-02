output "primary_resource_group" {
  description = "Primary region Resource Group name (Hub + Spoke-App)."
  value       = azurerm_resource_group.primary.name
}

output "dr_resource_group" {
  description = "DR region Resource Group name (Spoke-DR)."
  value       = azurerm_resource_group.dr.name
}

output "vnet_ids" {
  description = "Map of Hub, Spoke-App, and Spoke-DR Virtual Network IDs."
  value = {
    hub       = azurerm_virtual_network.hub.id
    spoke_app = azurerm_virtual_network.spoke_app.id
    spoke_dr  = azurerm_virtual_network.spoke_dr.id
  }
}

output "vnet_cidrs" {
  description = "Non-overlapping address spaces across all 3 VNets."
  value = {
    hub       = tolist(azurerm_virtual_network.hub.address_space)[0]
    spoke_app = tolist(azurerm_virtual_network.spoke_app.address_space)[0]
    spoke_dr  = tolist(azurerm_virtual_network.spoke_dr.address_space)[0]
  }
}

output "peering_names" {
  description = "Bi-directional Local and Global VNet peering resource names."
  value = {
    hub_to_spoke_app = azurerm_virtual_network_peering.hub_to_spoke_app.name
    spoke_app_to_hub = azurerm_virtual_network_peering.spoke_app_to_hub.name
    hub_to_spoke_dr  = azurerm_virtual_network_peering.hub_to_spoke_dr.name
    spoke_dr_to_hub  = azurerm_virtual_network_peering.spoke_dr_to_hub.name
  }
}

output "asg_ids" {
  description = "Application Security Group IDs for micro-segmented VM NIC assignment."
  value = {
    hub_ops = azurerm_application_security_group.hub_ops.id
    web     = azurerm_application_security_group.web.id
    app     = azurerm_application_security_group.app.id
    data    = azurerm_application_security_group.data.id
  }
}

output "route_table_ids" {
  description = "Spoke User-Defined Route Table IDs."
  value = {
    spoke_app = azurerm_route_table.spoke_app.id
    spoke_dr  = azurerm_route_table.spoke_dr.id
  }
}

output "nat_gateway_public_ip" {
  description = "Deterministic outbound NAT Gateway Public IP (null when enable_nat_gateway = false)."
  value       = var.enable_nat_gateway ? azurerm_public_ip.nat_primary[0].ip_address : null
}

output "private_dns_zone_name" {
  description = "Cross-region Private DNS zone linked to Hub, Spoke-App, and Spoke-DR."
  value       = azurerm_private_dns_zone.internal.name
}

output "log_analytics_workspace_id" {
  description = "Log Analytics Workspace ID for network observability."
  value       = azurerm_log_analytics_workspace.net_ops.id
}
