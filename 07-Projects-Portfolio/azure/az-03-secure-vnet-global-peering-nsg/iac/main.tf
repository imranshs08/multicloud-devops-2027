resource "random_string" "suffix" {
  length  = 4
  special = false
  upper   = false
}

# -----------------------------------------------------------------------------
# 1. Resource Groups (Primary Region + DR Region) & Log Analytics Workspace
# -----------------------------------------------------------------------------
resource "azurerm_resource_group" "primary" {
  name     = "rg-${local.name_prefix}-${var.primary_location}-${random_string.suffix.result}"
  location = var.primary_location
  tags     = local.common_tags
}

resource "azurerm_resource_group" "dr" {
  name     = "rg-${local.name_prefix}-${var.dr_location}-${random_string.suffix.result}"
  location = var.dr_location
  tags     = local.common_tags
}

resource "azurerm_log_analytics_workspace" "net_ops" {
  name                = "law-${local.name_prefix}-${random_string.suffix.result}"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  sku                 = "PerGB2018"
  retention_in_days   = var.log_analytics_retention_days
  tags                = local.common_tags
}

# -----------------------------------------------------------------------------
# 2. Virtual Networks (3 Non-Overlapping RFC1918 Address Spaces)
# -----------------------------------------------------------------------------
resource "azurerm_virtual_network" "hub" {
  name                = "vnet-${local.name_prefix}-hub"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  address_space       = [var.hub_vnet_cidr]
  tags                = merge(local.common_tags, { Role = "hub" })
}

resource "azurerm_virtual_network" "spoke_app" {
  name                = "vnet-${local.name_prefix}-spoke-app"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  address_space       = [var.spoke_app_vnet_cidr]
  tags                = merge(local.common_tags, { Role = "spoke-app" })
}

resource "azurerm_virtual_network" "spoke_dr" {
  name                = "vnet-${local.name_prefix}-spoke-dr"
  location            = azurerm_resource_group.dr.location
  resource_group_name = azurerm_resource_group.dr.name
  address_space       = [var.spoke_dr_vnet_cidr]
  tags                = merge(local.common_tags, { Role = "spoke-dr" })
}

# -----------------------------------------------------------------------------
# 3. Subnets (Hub: Bastion /26, NVA Inspection, Shared Services; Spokes: Tiers)
# -----------------------------------------------------------------------------
resource "azurerm_subnet" "hub_bastion" {
  name                 = "AzureBastionSubnet"
  resource_group_name  = azurerm_resource_group.primary.name
  virtual_network_name = azurerm_virtual_network.hub.name
  address_prefixes     = [var.hub_bastion_subnet_cidr]
}

resource "azurerm_subnet" "hub_nva" {
  name                 = "snet-nva-inspection"
  resource_group_name  = azurerm_resource_group.primary.name
  virtual_network_name = azurerm_virtual_network.hub.name
  address_prefixes     = [var.hub_nva_subnet_cidr]
}

resource "azurerm_subnet" "hub_shared" {
  name                 = "snet-shared-services"
  resource_group_name  = azurerm_resource_group.primary.name
  virtual_network_name = azurerm_virtual_network.hub.name
  address_prefixes     = [var.hub_shared_subnet_cidr]
}

resource "azurerm_subnet" "spoke_web" {
  name                 = "snet-web"
  resource_group_name  = azurerm_resource_group.primary.name
  virtual_network_name = azurerm_virtual_network.spoke_app.name
  address_prefixes     = [var.spoke_web_subnet_cidr]
}

resource "azurerm_subnet" "spoke_app" {
  name                 = "snet-app"
  resource_group_name  = azurerm_resource_group.primary.name
  virtual_network_name = azurerm_virtual_network.spoke_app.name
  address_prefixes     = [var.spoke_app_subnet_cidr]
}

resource "azurerm_subnet" "spoke_data" {
  name                 = "snet-data"
  resource_group_name  = azurerm_resource_group.primary.name
  virtual_network_name = azurerm_virtual_network.spoke_app.name
  address_prefixes     = [var.spoke_data_subnet_cidr]
}

resource "azurerm_subnet" "dr_app" {
  name                 = "snet-dr-app"
  resource_group_name  = azurerm_resource_group.dr.name
  virtual_network_name = azurerm_virtual_network.spoke_dr.name
  address_prefixes     = [var.dr_app_subnet_cidr]
}

resource "azurerm_subnet" "dr_data" {
  name                 = "snet-dr-data"
  resource_group_name  = azurerm_resource_group.dr.name
  virtual_network_name = azurerm_virtual_network.spoke_dr.name
  address_prefixes     = [var.dr_data_subnet_cidr]
}

# -----------------------------------------------------------------------------
# 4. Bi-Directional Local & Global VNet Peerings (Non-Transitive Hub-Spoke)
# -----------------------------------------------------------------------------
resource "azurerm_virtual_network_peering" "hub_to_spoke_app" {
  name                         = "peer-hub-to-spoke-app"
  resource_group_name          = azurerm_resource_group.primary.name
  virtual_network_name         = azurerm_virtual_network.hub.name
  remote_virtual_network_id    = azurerm_virtual_network.spoke_app.id
  allow_virtual_network_access = true
  allow_forwarded_traffic      = true
  allow_gateway_transit        = false
  use_remote_gateways          = false
}

resource "azurerm_virtual_network_peering" "spoke_app_to_hub" {
  name                         = "peer-spoke-app-to-hub"
  resource_group_name          = azurerm_resource_group.primary.name
  virtual_network_name         = azurerm_virtual_network.spoke_app.name
  remote_virtual_network_id    = azurerm_virtual_network.hub.id
  allow_virtual_network_access = true
  allow_forwarded_traffic      = true
  allow_gateway_transit        = false
  use_remote_gateways          = false
}

resource "azurerm_virtual_network_peering" "hub_to_spoke_dr" {
  name                         = "peer-hub-to-spoke-dr-global"
  resource_group_name          = azurerm_resource_group.primary.name
  virtual_network_name         = azurerm_virtual_network.hub.name
  remote_virtual_network_id    = azurerm_virtual_network.spoke_dr.id
  allow_virtual_network_access = true
  allow_forwarded_traffic      = true
  allow_gateway_transit        = false
  use_remote_gateways          = false
}

resource "azurerm_virtual_network_peering" "spoke_dr_to_hub" {
  name                         = "peer-spoke-dr-to-hub-global"
  resource_group_name          = azurerm_resource_group.dr.name
  virtual_network_name         = azurerm_virtual_network.spoke_dr.name
  remote_virtual_network_id    = azurerm_virtual_network.hub.id
  allow_virtual_network_access = true
  allow_forwarded_traffic      = true
  allow_gateway_transit        = false
  use_remote_gateways          = false
}

# -----------------------------------------------------------------------------
# 5. Application Security Groups (Micro-Segmentation Decoupled from IPs)
# -----------------------------------------------------------------------------
resource "azurerm_application_security_group" "hub_ops" {
  name                = "asg-${local.name_prefix}-hub-ops"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags
}

resource "azurerm_application_security_group" "web" {
  name                = "asg-${local.name_prefix}-web"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags
}

resource "azurerm_application_security_group" "app" {
  name                = "asg-${local.name_prefix}-app"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags
}

resource "azurerm_application_security_group" "data" {
  name                = "asg-${local.name_prefix}-data"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags
}

# -----------------------------------------------------------------------------
# 6. Zero-Trust Network Security Groups (Zero 0.0.0.0/0 SSH/RDP + DenyAll 4096)
# -----------------------------------------------------------------------------
resource "azurerm_network_security_group" "hub_shared" {
  name                = "nsg-${local.name_prefix}-hub-shared"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags

  security_rule {
    name                       = "AllowHttpsFromSpokes"
    priority                   = 100
    direction                  = "Inbound"
    access                     = "Allow"
    protocol                   = "Tcp"
    source_port_range          = "*"
    destination_port_range     = "443"
    source_address_prefixes    = [var.spoke_app_vnet_cidr, var.spoke_dr_vnet_cidr]
    destination_address_prefix = var.hub_shared_subnet_cidr
  }

  security_rule {
    name                       = "AllowSshStrictlyFromBastion"
    priority                   = 110
    direction                  = "Inbound"
    access                     = "Allow"
    protocol                   = "Tcp"
    source_port_range          = "*"
    destination_port_range     = "22"
    source_address_prefix      = var.hub_bastion_subnet_cidr
    destination_address_prefix = var.hub_shared_subnet_cidr
  }

  security_rule {
    name                       = "DenyAllInbound"
    priority                   = 4096
    direction                  = "Inbound"
    access                     = "Deny"
    protocol                   = "*"
    source_port_range          = "*"
    destination_port_range     = "*"
    source_address_prefix      = "*"
    destination_address_prefix = "*"
  }
}

resource "azurerm_network_security_group" "spoke_web" {
  name                = "nsg-${local.name_prefix}-spoke-web"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags

  security_rule {
    name                                       = "AllowHttpsInbound"
    priority                                   = 100
    direction                                  = "Inbound"
    access                                     = "Allow"
    protocol                                   = "Tcp"
    source_port_range                          = "*"
    destination_port_range                     = "443"
    source_address_prefix                      = var.allowed_https_source_cidr
    destination_application_security_group_ids = [azurerm_application_security_group.web.id]
  }

  security_rule {
    name                       = "AllowAzureLoadBalancerProbe"
    priority                   = 110
    direction                  = "Inbound"
    access                     = "Allow"
    protocol                   = "Tcp"
    source_port_range          = "*"
    destination_port_range     = "443"
    source_address_prefix      = "AzureLoadBalancer"
    destination_address_prefix = var.spoke_web_subnet_cidr
  }

  security_rule {
    name                       = "DenyAllInbound"
    priority                   = 4096
    direction                  = "Inbound"
    access                     = "Deny"
    protocol                   = "*"
    source_port_range          = "*"
    destination_port_range     = "*"
    source_address_prefix      = "*"
    destination_address_prefix = "*"
  }
}

resource "azurerm_network_security_group" "spoke_app" {
  name                = "nsg-${local.name_prefix}-spoke-app"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags

  security_rule {
    name                                       = "AllowWebAsgToApp8080"
    priority                                   = 100
    direction                                  = "Inbound"
    access                                     = "Allow"
    protocol                                   = "Tcp"
    source_port_range                          = "*"
    destination_port_range                     = "8080"
    source_application_security_group_ids      = [azurerm_application_security_group.web.id]
    destination_application_security_group_ids = [azurerm_application_security_group.app.id]
  }

  security_rule {
    name                       = "AllowDrAppToPrimaryApp8080"
    priority                   = 110
    direction                  = "Inbound"
    access                     = "Allow"
    protocol                   = "Tcp"
    source_port_range          = "*"
    destination_port_range     = "8080"
    source_address_prefix      = var.dr_app_subnet_cidr
    destination_address_prefix = var.spoke_app_subnet_cidr
  }

  security_rule {
    name                       = "DenyAllInbound"
    priority                   = 4096
    direction                  = "Inbound"
    access                     = "Deny"
    protocol                   = "*"
    source_port_range          = "*"
    destination_port_range     = "*"
    source_address_prefix      = "*"
    destination_address_prefix = "*"
  }
}

resource "azurerm_network_security_group" "spoke_data" {
  name                = "nsg-${local.name_prefix}-spoke-data"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags

  security_rule {
    name                                       = "AllowAppAsgToPostgres5432"
    priority                                   = 100
    direction                                  = "Inbound"
    access                                     = "Allow"
    protocol                                   = "Tcp"
    source_port_range                          = "*"
    destination_port_range                     = "5432"
    source_application_security_group_ids      = [azurerm_application_security_group.app.id]
    destination_application_security_group_ids = [azurerm_application_security_group.data.id]
  }

  security_rule {
    name                       = "DenyAllInbound"
    priority                   = 4096
    direction                  = "Inbound"
    access                     = "Deny"
    protocol                   = "*"
    source_port_range          = "*"
    destination_port_range     = "*"
    source_address_prefix      = "*"
    destination_address_prefix = "*"
  }
}

resource "azurerm_network_security_group" "dr_app" {
  name                = "nsg-${local.name_prefix}-dr-app"
  location            = azurerm_resource_group.dr.location
  resource_group_name = azurerm_resource_group.dr.name
  tags                = local.common_tags

  security_rule {
    name                       = "AllowHubAndPrimaryAppToDrApp"
    priority                   = 100
    direction                  = "Inbound"
    access                     = "Allow"
    protocol                   = "Tcp"
    source_port_range          = "*"
    destination_port_ranges    = ["443", "8080"]
    source_address_prefixes    = [var.hub_vnet_cidr, var.spoke_app_subnet_cidr]
    destination_address_prefix = var.dr_app_subnet_cidr
  }

  security_rule {
    name                       = "DenyAllInbound"
    priority                   = 4096
    direction                  = "Inbound"
    access                     = "Deny"
    protocol                   = "*"
    source_port_range          = "*"
    destination_port_range     = "*"
    source_address_prefix      = "*"
    destination_address_prefix = "*"
  }
}

resource "azurerm_network_security_group" "dr_data" {
  name                = "nsg-${local.name_prefix}-dr-data"
  location            = azurerm_resource_group.dr.location
  resource_group_name = azurerm_resource_group.dr.name
  tags                = local.common_tags

  security_rule {
    name                       = "AllowPrimaryDbReplicationAndDrApp"
    priority                   = 100
    direction                  = "Inbound"
    access                     = "Allow"
    protocol                   = "Tcp"
    source_port_range          = "*"
    destination_port_range     = "5432"
    source_address_prefixes    = [var.spoke_data_subnet_cidr, var.dr_app_subnet_cidr]
    destination_address_prefix = var.dr_data_subnet_cidr
  }

  security_rule {
    name                       = "DenyAllInbound"
    priority                   = 4096
    direction                  = "Inbound"
    access                     = "Deny"
    protocol                   = "*"
    source_port_range          = "*"
    destination_port_range     = "*"
    source_address_prefix      = "*"
    destination_address_prefix = "*"
  }
}

resource "azurerm_subnet_network_security_group_association" "hub_shared" {
  subnet_id                 = azurerm_subnet.hub_shared.id
  network_security_group_id = azurerm_network_security_group.hub_shared.id
}

resource "azurerm_subnet_network_security_group_association" "spoke_web" {
  subnet_id                 = azurerm_subnet.spoke_web.id
  network_security_group_id = azurerm_network_security_group.spoke_web.id
}

resource "azurerm_subnet_network_security_group_association" "spoke_app" {
  subnet_id                 = azurerm_subnet.spoke_app.id
  network_security_group_id = azurerm_network_security_group.spoke_app.id
}

resource "azurerm_subnet_network_security_group_association" "spoke_data" {
  subnet_id                 = azurerm_subnet.spoke_data.id
  network_security_group_id = azurerm_network_security_group.spoke_data.id
}

resource "azurerm_subnet_network_security_group_association" "dr_app" {
  subnet_id                 = azurerm_subnet.dr_app.id
  network_security_group_id = azurerm_network_security_group.dr_app.id
}

resource "azurerm_subnet_network_security_group_association" "dr_data" {
  subnet_id                 = azurerm_subnet.dr_data.id
  network_security_group_id = azurerm_network_security_group.dr_data.id
}

# -----------------------------------------------------------------------------
# 7. User-Defined Route Tables (Reciprocal Spoke-to-Spoke Hub Inspection)
# -----------------------------------------------------------------------------
resource "azurerm_route_table" "spoke_app" {
  name                          = "rt-${local.name_prefix}-spoke-app"
  location                      = azurerm_resource_group.primary.location
  resource_group_name           = azurerm_resource_group.primary.name
  bgp_route_propagation_enabled = false
  tags                          = local.common_tags

  route {
    name                   = "to-spoke-dr-via-hub-nva"
    address_prefix         = var.spoke_dr_vnet_cidr
    next_hop_type          = "VirtualAppliance"
    next_hop_in_ip_address = var.nva_next_hop_ip
  }

  dynamic "route" {
    for_each = var.enable_forced_tunneling ? [1] : []
    content {
      name                   = "default-egress-via-hub-nva"
      address_prefix         = "0.0.0.0/0"
      next_hop_type          = "VirtualAppliance"
      next_hop_in_ip_address = var.nva_next_hop_ip
    }
  }
}

resource "azurerm_route_table" "spoke_dr" {
  name                          = "rt-${local.name_prefix}-spoke-dr"
  location                      = azurerm_resource_group.dr.location
  resource_group_name           = azurerm_resource_group.dr.name
  bgp_route_propagation_enabled = false
  tags                          = local.common_tags

  route {
    name                   = "to-spoke-app-via-hub-nva"
    address_prefix         = var.spoke_app_vnet_cidr
    next_hop_type          = "VirtualAppliance"
    next_hop_in_ip_address = var.nva_next_hop_ip
  }

  dynamic "route" {
    for_each = var.enable_forced_tunneling ? [1] : []
    content {
      name                   = "default-egress-via-hub-nva"
      address_prefix         = "0.0.0.0/0"
      next_hop_type          = "VirtualAppliance"
      next_hop_in_ip_address = var.nva_next_hop_ip
    }
  }
}

resource "azurerm_subnet_route_table_association" "spoke_web" {
  subnet_id      = azurerm_subnet.spoke_web.id
  route_table_id = azurerm_route_table.spoke_app.id
}

resource "azurerm_subnet_route_table_association" "spoke_app" {
  subnet_id      = azurerm_subnet.spoke_app.id
  route_table_id = azurerm_route_table.spoke_app.id
}

resource "azurerm_subnet_route_table_association" "spoke_data" {
  subnet_id      = azurerm_subnet.spoke_data.id
  route_table_id = azurerm_route_table.spoke_app.id
}

resource "azurerm_subnet_route_table_association" "dr_app" {
  subnet_id      = azurerm_subnet.dr_app.id
  route_table_id = azurerm_route_table.spoke_dr.id
}

resource "azurerm_subnet_route_table_association" "dr_data" {
  subnet_id      = azurerm_subnet.dr_data.id
  route_table_id = azurerm_route_table.spoke_dr.id
}

# -----------------------------------------------------------------------------
# 8. Optional Azure NAT Gateway (Deterministic Outbound SNAT in Primary Hub)
# -----------------------------------------------------------------------------
resource "azurerm_public_ip" "nat_primary" {
  count               = var.enable_nat_gateway ? 1 : 0
  name                = "pip-${local.name_prefix}-nat-${random_string.suffix.result}"
  location            = azurerm_resource_group.primary.location
  resource_group_name = azurerm_resource_group.primary.name
  allocation_method   = "Static"
  sku                 = "Standard"
  tags                = local.common_tags
}

resource "azurerm_nat_gateway" "primary" {
  count                   = var.enable_nat_gateway ? 1 : 0
  name                    = "natgw-${local.name_prefix}-${random_string.suffix.result}"
  location                = azurerm_resource_group.primary.location
  resource_group_name     = azurerm_resource_group.primary.name
  sku_name                = "Standard"
  idle_timeout_in_minutes = 10
  tags                    = local.common_tags
}

resource "azurerm_nat_gateway_public_ip_association" "primary" {
  count                = var.enable_nat_gateway ? 1 : 0
  nat_gateway_id       = azurerm_nat_gateway.primary[0].id
  public_ip_address_id = azurerm_public_ip.nat_primary[0].id
}

resource "azurerm_subnet_nat_gateway_association" "hub_shared" {
  count          = var.enable_nat_gateway ? 1 : 0
  subnet_id      = azurerm_subnet.hub_shared.id
  nat_gateway_id = azurerm_nat_gateway.primary[0].id
}

# -----------------------------------------------------------------------------
# 9. Azure Private DNS Zone Linked Across All 3 VNets (Cross-Region Resolution)
# -----------------------------------------------------------------------------
resource "azurerm_private_dns_zone" "internal" {
  name                = var.private_dns_zone_name
  resource_group_name = azurerm_resource_group.primary.name
  tags                = local.common_tags
}

resource "azurerm_private_dns_zone_virtual_network_link" "hub" {
  name                  = "link-hub"
  resource_group_name   = azurerm_resource_group.primary.name
  private_dns_zone_name = azurerm_private_dns_zone.internal.name
  virtual_network_id    = azurerm_virtual_network.hub.id
  registration_enabled  = false
  tags                  = local.common_tags
}

resource "azurerm_private_dns_zone_virtual_network_link" "spoke_app" {
  name                  = "link-spoke-app"
  resource_group_name   = azurerm_resource_group.primary.name
  private_dns_zone_name = azurerm_private_dns_zone.internal.name
  virtual_network_id    = azurerm_virtual_network.spoke_app.id
  registration_enabled  = true
  tags                  = local.common_tags
}

resource "azurerm_private_dns_zone_virtual_network_link" "spoke_dr" {
  name                  = "link-spoke-dr"
  resource_group_name   = azurerm_resource_group.primary.name
  private_dns_zone_name = azurerm_private_dns_zone.internal.name
  virtual_network_id    = azurerm_virtual_network.spoke_dr.id
  registration_enabled  = false
  tags                  = local.common_tags
}

resource "azurerm_private_dns_a_record" "hub_nva" {
  name                = "hub-nva"
  zone_name           = azurerm_private_dns_zone.internal.name
  resource_group_name = azurerm_resource_group.primary.name
  ttl                 = 300
  records             = [var.nva_next_hop_ip]
  tags                = local.common_tags
}

# -----------------------------------------------------------------------------
# 10. Azure Monitor Network Security Drift Alerts (NSG, Peering, Route Table)
# -----------------------------------------------------------------------------
resource "azurerm_monitor_action_group" "net_ops" {
  name                = "ag-${local.name_prefix}-netops"
  resource_group_name = azurerm_resource_group.primary.name
  short_name          = "az03netops"
  tags                = local.common_tags

  email_receiver {
    name                    = "sre-oncall"
    email_address           = var.alert_email
    use_common_alert_schema = true
  }
}

resource "azurerm_monitor_activity_log_alert" "nsg_rule_change" {
  name                = "alert-${local.name_prefix}-nsg-drift"
  resource_group_name = azurerm_resource_group.primary.name
  location            = "global"
  scopes              = [azurerm_resource_group.primary.id, azurerm_resource_group.dr.id]
  description         = "Alert whenever any NSG security rule is modified or deleted across Primary or DR resource groups."
  tags                = local.common_tags

  criteria {
    category       = "Administrative"
    operation_name = "Microsoft.Network/networkSecurityGroups/securityRules/write"
    status         = "Succeeded"
  }

  action {
    action_group_id = azurerm_monitor_action_group.net_ops.id
  }
}

resource "azurerm_monitor_activity_log_alert" "peering_change" {
  name                = "alert-${local.name_prefix}-peering-drift"
  resource_group_name = azurerm_resource_group.primary.name
  location            = "global"
  scopes              = [azurerm_resource_group.primary.id, azurerm_resource_group.dr.id]
  description         = "Alert whenever a local or global VNet peering is deleted."
  tags                = local.common_tags

  criteria {
    category       = "Administrative"
    operation_name = "Microsoft.Network/virtualNetworks/virtualNetworkPeerings/delete"
    status         = "Succeeded"
  }

  action {
    action_group_id = azurerm_monitor_action_group.net_ops.id
  }
}

resource "azurerm_monitor_activity_log_alert" "udr_change" {
  name                = "alert-${local.name_prefix}-udr-drift"
  resource_group_name = azurerm_resource_group.primary.name
  location            = "global"
  scopes              = [azurerm_resource_group.primary.id, azurerm_resource_group.dr.id]
  description         = "Alert whenever a User-Defined Route (UDR) is modified across Primary or DR spokes."
  tags                = local.common_tags

  criteria {
    category       = "Administrative"
    operation_name = "Microsoft.Network/routeTables/routes/write"
    status         = "Succeeded"
  }

  action {
    action_group_id = azurerm_monitor_action_group.net_ops.id
  }
}
