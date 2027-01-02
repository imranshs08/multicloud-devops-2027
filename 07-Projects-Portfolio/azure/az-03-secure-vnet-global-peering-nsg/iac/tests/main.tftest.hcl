mock_provider "azurerm" {}
mock_provider "random" {}

override_resource {
  target          = azurerm_application_security_group.web
  override_during = plan
  values = {
    id = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-mock/providers/Microsoft.Network/applicationSecurityGroups/asg-web"
  }
}

override_resource {
  target          = azurerm_application_security_group.app
  override_during = plan
  values = {
    id = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-mock/providers/Microsoft.Network/applicationSecurityGroups/asg-app"
  }
}

override_resource {
  target          = azurerm_application_security_group.data
  override_during = plan
  values = {
    id = "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-mock/providers/Microsoft.Network/applicationSecurityGroups/asg-data"
  }
}

run "non_overlapping_cidrs_and_bastion_subnet" {
  command = plan

  assert {
    condition     = contains(azurerm_virtual_network.hub.address_space, "10.30.0.0/16")
    error_message = "Hub VNet must use 10.30.0.0/16."
  }

  assert {
    condition     = contains(azurerm_virtual_network.spoke_app.address_space, "10.31.0.0/16")
    error_message = "Spoke-App VNet must use 10.31.0.0/16."
  }

  assert {
    condition     = contains(azurerm_virtual_network.spoke_dr.address_space, "10.32.0.0/16")
    error_message = "Spoke-DR VNet must use 10.32.0.0/16."
  }

  assert {
    condition     = azurerm_subnet.hub_bastion.name == "AzureBastionSubnet" && azurerm_subnet.hub_bastion.address_prefixes[0] == "10.30.0.0/26"
    error_message = "Hub must provision exact AzureBastionSubnet with /26 prefix."
  }
}

run "bidirectional_local_and_global_peering_forwarding" {
  command = plan

  assert {
    condition = (
      azurerm_virtual_network_peering.hub_to_spoke_app.allow_forwarded_traffic &&
      azurerm_virtual_network_peering.spoke_app_to_hub.allow_forwarded_traffic &&
      azurerm_virtual_network_peering.hub_to_spoke_dr.allow_forwarded_traffic &&
      azurerm_virtual_network_peering.spoke_dr_to_hub.allow_forwarded_traffic
    )
    error_message = "All 4 bi-directional peerings must enable allow_forwarded_traffic for hub NVA transit."
  }

  assert {
    condition     = azurerm_virtual_network.spoke_dr.location == "westus2" && azurerm_virtual_network.hub.location == "eastus"
    error_message = "Global peering must span distinct regions (eastus <-> westus2)."
  }
}

run "zero_public_ssh_rdp_and_explicit_deny_all" {
  command = plan

  assert {
    condition = length([
      for r in concat(
        tolist(azurerm_network_security_group.hub_shared.security_rule),
        tolist(azurerm_network_security_group.spoke_web.security_rule),
        tolist(azurerm_network_security_group.spoke_app.security_rule),
        tolist(azurerm_network_security_group.spoke_data.security_rule),
        tolist(azurerm_network_security_group.dr_app.security_rule),
        tolist(azurerm_network_security_group.dr_data.security_rule)
      ) : r.name
      if r.access == "Allow" && contains(["*", "Internet", "0.0.0.0/0"], coalesce(r.source_address_prefix, "none")) && contains(["22", "3389", "*"], coalesce(r.destination_port_range, "none"))
    ]) == 0
    error_message = "No NSG rule may allow SSH (22), RDP (3389), or * from Internet/0.0.0.0/0."
  }

  assert {
    condition = length([
      for r in tolist(azurerm_network_security_group.spoke_data.security_rule) : r.name
      if r.name == "DenyAllInbound" && r.priority == 4096 && r.access == "Deny"
    ]) == 1
    error_message = "Spoke Data NSG must enforce explicit DenyAllInbound at priority 4096."
  }
}

run "reciprocal_udrs_and_private_dns_links" {
  command = plan

  assert {
    condition     = !azurerm_route_table.spoke_app.bgp_route_propagation_enabled && !azurerm_route_table.spoke_dr.bgp_route_propagation_enabled
    error_message = "Spoke route tables must disable BGP route propagation to prevent hub bypass."
  }

  assert {
    condition = (
      length([for rt in tolist(azurerm_route_table.spoke_app.route) : rt.name if rt.address_prefix == "10.32.0.0/16" && rt.next_hop_type == "VirtualAppliance" && rt.next_hop_in_ip_address == "10.30.1.4"]) == 1 &&
      length([for rt in tolist(azurerm_route_table.spoke_dr.route) : rt.name if rt.address_prefix == "10.31.0.0/16" && rt.next_hop_type == "VirtualAppliance" && rt.next_hop_in_ip_address == "10.30.1.4"]) == 1
    )
    error_message = "Reciprocal spoke-to-spoke UDRs must forward via Hub VirtualAppliance 10.30.1.4."
  }

  assert {
    condition     = azurerm_private_dns_zone.internal.name == "internal.az03.corp" && contains(azurerm_private_dns_a_record.hub_nva.records, "10.30.1.4")
    error_message = "Private DNS zone must resolve hub-nva.internal.az03.corp to 10.30.1.4."
  }
}

run "mandatory_five_finops_tags_enforced" {
  command = plan

  assert {
    condition = (
      azurerm_virtual_network.hub.tags["Project"] == "AZ-3" &&
      azurerm_virtual_network.hub.tags["Environment"] == "dev" &&
      azurerm_virtual_network.hub.tags["Owner"] == "imran-devops-2027" &&
      azurerm_virtual_network.hub.tags["ManagedBy"] == "terraform" &&
      azurerm_virtual_network.hub.tags["CostCenter"] == "portfolio-lab"
    )
    error_message = "All 5 mandatory FinOps tags must be applied to Hub VNet."
  }

  assert {
    condition     = azurerm_network_security_group.dr_data.tags["Project"] == "AZ-3" && azurerm_route_table.spoke_dr.tags["ManagedBy"] == "terraform"
    error_message = "Mandatory tags must propagate to DR NSGs and Route Tables."
  }
}

run "reject_invalid_environment_and_small_bastion_subnet" {
  command = plan

  variables {
    environment             = "sandbox"
    hub_bastion_subnet_cidr = "10.30.0.0/27"
    nva_next_hop_ip         = "8.8.8.8"
  }

  expect_failures = [
    var.environment,
    var.hub_bastion_subnet_cidr,
    var.nva_next_hop_ip,
  ]
}
