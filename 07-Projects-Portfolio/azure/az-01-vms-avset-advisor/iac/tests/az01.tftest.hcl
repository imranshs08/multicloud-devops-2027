# Zero-cost Terraform unit & governance policy tests using native mock providers ($0 Azure spend).
# Run with: terraform init -backend=false && terraform test

mock_provider "azurerm" {
  mock_resource "azurerm_resource_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_virtual_network" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Network/virtualNetworks/vnet-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_subnet" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Network/virtualNetworks/vnet-az01-vm-avset-dev/subnets/snet-compute-dev"
    }
  }

  mock_resource "azurerm_network_security_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Network/networkSecurityGroups/nsg-compute-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_availability_set" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Compute/availabilitySets/avset-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_network_interface" {
    defaults = {
      id                 = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Network/networkInterfaces/nic-mock"
      private_ip_address = "10.10.1.4"
    }
  }

  mock_resource "azurerm_linux_virtual_machine" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Compute/virtualMachines/vm-lnx-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_windows_virtual_machine" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Compute/virtualMachines/vm-win-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_managed_disk" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Compute/disks/datadisk-lnx-az01-vm-avset-dev-01"
    }
  }

  mock_resource "azurerm_recovery_services_vault" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.RecoveryServices/vaults/rsv-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_backup_policy_vm" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.RecoveryServices/vaults/rsv-az01-vm-avset-dev/backupPolicies/bpol-daily-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_log_analytics_workspace" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.OperationalInsights/workspaces/law-az01-vm-avset-dev"
    }
  }

  mock_resource "azurerm_monitor_action_group" {
    defaults = {
      id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg-az01-vm-avset-dev/providers/Microsoft.Insights/actionGroups/ag-az01-vm-avset-dev-ops"
    }
  }
}

variables {
  # IETF RFC 8032 Section 7.1 public test vector #1 (non-secret standard test vector)
  ssh_public_key         = "ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAINdamAGCsQq31Uv+08lkBzoO4XLz2qYjJa8CGmj3B1Ea rfc8032-test-vector@az01"
  windows_admin_password = "MockTestValueOnly99!"
}

run "verify_avset_zero_pip_vms_backup_shutdown_and_tags" {
  command = plan

  assert {
    condition     = azurerm_availability_set.this.platform_fault_domain_count == 2 && azurerm_availability_set.this.platform_update_domain_count == 5 && azurerm_availability_set.this.managed == true
    error_message = "Availability Set must enforce 2 Fault Domains, 5 Update Domains, and managed = true."
  }

  assert {
    condition     = azurerm_linux_virtual_machine.this.disable_password_authentication == true
    error_message = "Linux VM MUST disable SSH password authentication."
  }

  assert {
    condition     = azurerm_network_interface.linux.ip_configuration[0].public_ip_address_id == null
    error_message = "Linux VM NIC MUST NOT have a public IP address."
  }

  assert {
    condition     = azurerm_network_interface.windows[0].ip_configuration[0].public_ip_address_id == null
    error_message = "Windows VM NIC MUST NOT have a public IP address."
  }

  assert {
    condition     = azurerm_managed_disk.linux_data.disk_size_gb == 32 && azurerm_virtual_machine_data_disk_attachment.linux_data.caching == "ReadOnly"
    error_message = "Linux VM must attach a 32 GiB data disk with ReadOnly caching."
  }

  assert {
    condition     = azurerm_dev_test_global_vm_shutdown_schedule.linux.enabled == true && azurerm_dev_test_global_vm_shutdown_schedule.linux.daily_recurrence_time == "2300"
    error_message = "FinOps nightly auto-shutdown schedule must be enabled for 2300."
  }

  assert {
    condition     = length(azurerm_bastion_host.this) == 0 && length(azurerm_management_lock.rg_no_delete) == 0
    error_message = "Bastion and CanNotDelete lock should stay gated off by default for lab FinOps & teardown safety."
  }

  assert {
    condition     = output.common_tags["Project"] == "AZ-1" && output.common_tags["Environment"] == "dev" && output.common_tags["Owner"] == "imran-devops-2027" && output.common_tags["ManagedBy"] == "terraform" && output.common_tags["CostCenter"] == "portfolio-lab"
    error_message = "All 5 mandatory portfolio tags must be enforced on AZ-1 resources."
  }
}

run "verify_prod_bastion_and_delete_lock_when_enabled" {
  command = plan

  variables {
    environment        = "prod"
    enable_bastion     = true
    enable_delete_lock = true
  }

  assert {
    condition     = length(azurerm_bastion_host.this) == 1
    error_message = "Azure Bastion host should be provisioned when enable_bastion = true."
  }

  assert {
    condition     = length(azurerm_management_lock.rg_no_delete) == 1 && azurerm_management_lock.rg_no_delete[0].lock_level == "CanNotDelete"
    error_message = "CanNotDelete Resource Lock must be created when enable_delete_lock = true."
  }
}

run "reject_weak_windows_password" {
  command = plan

  variables {
    deploy_windows_vm      = true
    windows_admin_password = "short"
  }

  expect_failures = [
    var.windows_admin_password,
  ]
}

run "reject_invalid_fault_domain_count" {
  command = plan

  variables {
    platform_fault_domain_count = 1
  }

  expect_failures = [
    var.platform_fault_domain_count,
  ]
}

run "reject_invalid_auto_shutdown_time" {
  command = plan

  variables {
    auto_shutdown_time = "2599"
  }

  expect_failures = [
    var.auto_shutdown_time,
  ]
}
