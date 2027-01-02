# Recovery Services Vault Daily VM Backup + Azure Monitor Metric Alerts (CPU, Memory, Disk IOPS).

resource "azurerm_recovery_services_vault" "this" {
  name                = "rsv-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  sku                 = "Standard"
  storage_mode_type   = "LocallyRedundant"
  tags                = local.common_tags
}

resource "azurerm_backup_policy_vm" "daily" {
  name                = "bpol-daily-${local.name_prefix}"
  resource_group_name = azurerm_resource_group.this.name
  recovery_vault_name = azurerm_recovery_services_vault.this.name
  timezone            = "UTC"

  backup {
    frequency = "Daily"
    time      = "02:00"
  }

  retention_daily {
    count = 7
  }
}

resource "azurerm_backup_protected_vm" "linux" {
  resource_group_name = azurerm_resource_group.this.name
  recovery_vault_name = azurerm_recovery_services_vault.this.name
  source_vm_id        = azurerm_linux_virtual_machine.this.id
  backup_policy_id    = azurerm_backup_policy_vm.daily.id
}

resource "azurerm_monitor_action_group" "ops" {
  name                = "ag-${local.name_prefix}-ops"
  resource_group_name = azurerm_resource_group.this.name
  short_name          = "az01vmops"
  tags                = local.common_tags

  dynamic "email_receiver" {
    for_each = trimspace(var.alert_email_address) != "" ? [var.alert_email_address] : []
    content {
      name                    = "sre-oncall"
      email_address           = email_receiver.value
      use_common_alert_schema = true
    }
  }
}

# Alert 1: Sustained High CPU (> 85% for 5 minutes)
resource "azurerm_monitor_metric_alert" "linux_high_cpu" {
  name                = "alert-${local.name_prefix}-lnx-high-cpu"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_linux_virtual_machine.this.id]
  description         = "Fires when Linux VM average Percentage CPU exceeds 85% for 5 minutes."
  severity            = 2
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Compute/virtualMachines"
    metric_name      = "Percentage CPU"
    aggregation      = "Average"
    operator         = "GreaterThan"
    threshold        = 85
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}

# Alert 2: Low Available Memory (< 200 MiB for 5 minutes)
resource "azurerm_monitor_metric_alert" "linux_low_memory" {
  name                = "alert-${local.name_prefix}-lnx-low-mem"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_linux_virtual_machine.this.id]
  description         = "Fires when Linux VM Available Memory Bytes drops below 200 MiB for 5 minutes."
  severity            = 2
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Compute/virtualMachines"
    metric_name      = "Available Memory Bytes"
    aggregation      = "Average"
    operator         = "LessThan"
    threshold        = 209715200
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}

# Alert 3: OS Disk IOPS Consumed Percentage > 85% (Throttling Early Warning)
resource "azurerm_monitor_metric_alert" "linux_disk_iops" {
  name                = "alert-${local.name_prefix}-lnx-disk-iops"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_linux_virtual_machine.this.id]
  description         = "Fires when Linux VM OS Disk IOPS Consumed Percentage exceeds 85% for 5 minutes."
  severity            = 2
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Compute/virtualMachines"
    metric_name      = "OS Disk IOPS Consumed Percentage"
    aggregation      = "Average"
    operator         = "GreaterThan"
    threshold        = 85
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}
