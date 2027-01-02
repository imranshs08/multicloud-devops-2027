# Zero-cost Terraform unit & architecture policy tests using native mock providers ($0 Azure spend).
# Run with: terraform init -backend=false && terraform test

mock_provider "azurerm" {
  mock_resource "azurerm_resource_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_virtual_network" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/virtualNetworks/vnet-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_subnet" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/virtualNetworks/vnet-az02-ha-vmss-dev/subnets/snet-app-dev"
    }
  }

  mock_resource "azurerm_network_security_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/networkSecurityGroups/nsg-app-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_public_ip" {
    defaults = {
      id         = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/publicIPAddresses/pip-mock"
      ip_address = "203.0.113.50"
    }
  }

  mock_resource "azurerm_nat_gateway" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/natGateways/ngw-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_lb" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/loadBalancers/lb-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_lb_backend_address_pool" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/loadBalancers/lb-az02-ha-vmss-dev/backendAddressPools/bep-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_lb_probe" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Network/loadBalancers/lb-az02-ha-vmss-dev/probes/probe-http-healthz"
    }
  }

  mock_resource "azurerm_linux_virtual_machine_scale_set" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Compute/virtualMachineScaleSets/vmss-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_log_analytics_workspace" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.OperationalInsights/workspaces/law-az02-ha-vmss-dev"
    }
  }

  mock_resource "azurerm_monitor_action_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az02-ha-vmss-dev/providers/Microsoft.Insights/actionGroups/ag-az02-ha-vmss-dev-ops"
    }
  }
}

variables {
  # IETF RFC 8032 Section 7.1 public test vector #1 (non-secret standard test vector)
  ssh_public_key     = "ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAINdamAGCsQq31Uv+08lkBzoO4XLz2qYjJa8CGmj3B1Ea rfc8032-test-vector@az02"
  allowed_http_cidrs = ["203.0.113.10/32"]
}

run "verify_ha_lb_nat_vmss_autoscale_and_tags" {
  command = plan

  assert {
    condition     = azurerm_lb.this.sku == "Standard"
    error_message = "Load Balancer MUST use Standard SKU for zone redundancy and 99.99% SLA."
  }

  assert {
    condition     = azurerm_lb_rule.http.disable_outbound_snat == true
    error_message = "LB rule MUST set disable_outbound_snat = true because egress routes via Azure NAT Gateway."
  }

  assert {
    condition     = azurerm_lb_probe.http_healthz.request_path == "/healthz" && azurerm_lb_probe.http_healthz.interval_in_seconds == 5
    error_message = "LB HTTP health probe must poll /healthz every 5 seconds."
  }

  assert {
    condition     = length(azurerm_linux_virtual_machine_scale_set.this.zones) == 3 && azurerm_linux_virtual_machine_scale_set.this.zone_balance == true
    error_message = "VMSS MUST span 3 Availability Zones with zone_balance = true."
  }

  assert {
    condition     = azurerm_linux_virtual_machine_scale_set.this.disable_password_authentication == true
    error_message = "VMSS MUST disable SSH password authentication."
  }

  assert {
    condition     = azurerm_linux_virtual_machine_scale_set.this.upgrade_mode == "Rolling"
    error_message = "VMSS MUST use Rolling upgrade mode."
  }

  assert {
    condition     = length(azurerm_linux_virtual_machine_scale_set.this.network_interface[0].ip_configuration[0].public_ip_address) == 0
    error_message = "VMSS NIC ip_configuration MUST have zero public IP addresses."
  }

  assert {
    condition     = tonumber(azurerm_monitor_autoscale_setting.vmss.profile[0].capacity[0].minimum) >= 2 && tonumber(azurerm_monitor_autoscale_setting.vmss.profile[0].capacity[0].maximum) <= 10
    error_message = "Autoscale capacity must enforce minimum >= 2 and maximum <= 10."
  }

  assert {
    condition     = output.common_tags["Project"] == "AZ-2" && output.common_tags["Environment"] == "dev" && output.common_tags["Owner"] == "imran-devops-2027" && output.common_tags["ManagedBy"] == "terraform" && output.common_tags["CostCenter"] == "portfolio-lab"
    error_message = "All 5 mandatory portfolio tags must be enforced on AZ-2 resources."
  }
}

run "reject_max_instances_less_than_min" {
  command = plan

  variables {
    min_instances     = 4
    max_instances     = 2
    default_instances = 4
  }

  expect_failures = [
    var.max_instances,
  ]
}

run "reject_single_instance_min_breaking_ha" {
  command = plan

  variables {
    min_instances     = 1
    default_instances = 2
  }

  expect_failures = [
    var.min_instances,
  ]
}

run "reject_open_world_http_cidr" {
  command = plan

  variables {
    allowed_http_cidrs = ["0.0.0.0/0"]
  }

  expect_failures = [
    var.allowed_http_cidrs,
  ]
}

run "reject_invalid_environment" {
  command = plan

  variables {
    environment = "sandbox"
  }

  expect_failures = [
    var.environment,
  ]
}
