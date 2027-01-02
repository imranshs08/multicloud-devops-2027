# Availability Set (2 Fault Domains / 5 Update Domains), Private-Only Linux & Windows VMs,
# Dedicated Managed Data Disk, Boot Diagnostics, and Nightly FinOps Auto-Shutdown Schedules.

resource "azurerm_availability_set" "this" {
  name                         = "avset-${local.name_prefix}"
  location                     = azurerm_resource_group.this.location
  resource_group_name          = azurerm_resource_group.this.name
  platform_fault_domain_count  = var.platform_fault_domain_count
  platform_update_domain_count = var.platform_update_domain_count
  managed                      = true
  tags                         = local.common_tags
}

# --- Linux VM (Fault Domain 0, Zero Public IP, SSH Key Only) ---

resource "azurerm_network_interface" "linux" {
  name                = "nic-lnx-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  tags                = local.common_tags

  ip_configuration {
    name                          = "ipcfg-private"
    subnet_id                     = azurerm_subnet.compute.id
    private_ip_address_allocation = "Dynamic"
  }
}

resource "azurerm_linux_virtual_machine" "this" {
  name                            = "vm-lnx-${local.name_prefix}"
  location                        = azurerm_resource_group.this.location
  resource_group_name             = azurerm_resource_group.this.name
  size                            = var.linux_vm_size
  availability_set_id             = azurerm_availability_set.this.id
  admin_username                  = var.admin_username
  disable_password_authentication = true
  network_interface_ids           = [azurerm_network_interface.linux.id]
  tags                            = local.common_tags

  admin_ssh_key {
    username   = var.admin_username
    public_key = var.ssh_public_key
  }

  identity {
    type = "SystemAssigned"
  }

  os_disk {
    name                 = "osdisk-lnx-${local.name_prefix}"
    caching              = "ReadWrite"
    storage_account_type = "StandardSSD_LRS"
  }

  source_image_reference {
    publisher = "Canonical"
    offer     = "ubuntu-24_04-lts"
    sku       = "server"
    version   = "latest"
  }

  # Managed Boot Diagnostics enables Azure Serial Console rescue at $0 extra Storage Account cost.
  boot_diagnostics {}
}

# Separate Managed Data Disk attached at LUN 0 with ReadOnly caching best practice.
resource "azurerm_managed_disk" "linux_data" {
  name                 = "datadisk-lnx-${local.name_prefix}-01"
  location             = azurerm_resource_group.this.location
  resource_group_name  = azurerm_resource_group.this.name
  storage_account_type = "StandardSSD_LRS"
  create_option        = "Empty"
  disk_size_gb         = var.data_disk_size_gb
  tags                 = local.common_tags
}

resource "azurerm_virtual_machine_data_disk_attachment" "linux_data" {
  managed_disk_id    = azurerm_managed_disk.linux_data.id
  virtual_machine_id = azurerm_linux_virtual_machine.this.id
  lun                = 0
  caching            = "ReadOnly"
}

resource "azurerm_dev_test_global_vm_shutdown_schedule" "linux" {
  virtual_machine_id = azurerm_linux_virtual_machine.this.id
  location           = azurerm_resource_group.this.location
  enabled            = true

  daily_recurrence_time = var.auto_shutdown_time
  timezone              = var.auto_shutdown_timezone

  notification_settings {
    enabled = false
  }

  tags = local.common_tags
}

# --- Windows Server 2022 VM (Fault Domain 1, Zero Public IP, Gated by deploy_windows_vm) ---

resource "azurerm_network_interface" "windows" {
  count = var.deploy_windows_vm ? 1 : 0

  name                = "nic-win-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  tags                = local.common_tags

  ip_configuration {
    name                          = "ipcfg-private"
    subnet_id                     = azurerm_subnet.compute.id
    private_ip_address_allocation = "Dynamic"
  }
}

resource "azurerm_windows_virtual_machine" "this" {
  count = var.deploy_windows_vm ? 1 : 0

  name                  = "vm-win-${local.name_prefix}"
  computer_name         = "az01win${var.environment}"
  location              = azurerm_resource_group.this.location
  resource_group_name   = azurerm_resource_group.this.name
  size                  = var.windows_vm_size
  availability_set_id   = azurerm_availability_set.this.id
  admin_username        = var.admin_username
  admin_password        = var.windows_admin_password
  patch_mode            = "AutomaticByPlatform"
  network_interface_ids = [azurerm_network_interface.windows[0].id]
  tags                  = local.common_tags

  identity {
    type = "SystemAssigned"
  }

  os_disk {
    name                 = "osdisk-win-${local.name_prefix}"
    caching              = "ReadWrite"
    storage_account_type = "StandardSSD_LRS"
  }

  source_image_reference {
    publisher = "MicrosoftWindowsServer"
    offer     = "WindowsServer"
    sku       = "2022-datacenter-azure-edition"
    version   = "latest"
  }

  boot_diagnostics {}
}

resource "azurerm_dev_test_global_vm_shutdown_schedule" "windows" {
  count = var.deploy_windows_vm ? 1 : 0

  virtual_machine_id = azurerm_windows_virtual_machine.this[0].id
  location           = azurerm_resource_group.this.location
  enabled            = true

  daily_recurrence_time = var.auto_shutdown_time
  timezone              = var.auto_shutdown_timezone

  notification_settings {
    enabled = false
  }

  tags = local.common_tags
}
