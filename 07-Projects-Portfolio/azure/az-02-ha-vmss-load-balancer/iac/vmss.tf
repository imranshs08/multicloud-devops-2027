# Private-Only Zone-Balanced Linux VMSS with Rolling Upgrades, Auto-Repair & ApplicationHealthLinux.

resource "azurerm_linux_virtual_machine_scale_set" "this" {
  name                            = "vmss-${local.name_prefix}"
  location                        = azurerm_resource_group.this.location
  resource_group_name             = azurerm_resource_group.this.name
  sku                             = var.vmss_sku
  instances                       = var.default_instances
  admin_username                  = var.admin_username
  disable_password_authentication = true
  zones                           = var.availability_zones
  zone_balance                    = true
  upgrade_mode                    = "Rolling"
  health_probe_id                 = azurerm_lb_probe.http_healthz.id
  custom_data                     = base64encode(file("${path.module}/cloud-init.yaml"))
  tags                            = local.common_tags

  admin_ssh_key {
    username   = var.admin_username
    public_key = var.ssh_public_key
  }

  identity {
    type = "SystemAssigned"
  }

  source_image_reference {
    publisher = "Canonical"
    offer     = "ubuntu-24_04-lts"
    sku       = "server"
    version   = "latest"
  }

  os_disk {
    storage_account_type = "StandardSSD_LRS"
    caching              = "ReadWrite"
  }

  # Zero Public IPs on VMSS instances — ingress strictly via Standard LB, egress strictly via NAT Gateway.
  network_interface {
    name    = "nic-vmss-${local.name_prefix}"
    primary = true

    ip_configuration {
      name                                   = "ipcfg-private"
      primary                                = true
      subnet_id                              = azurerm_subnet.app.id
      load_balancer_backend_address_pool_ids = [azurerm_lb_backend_address_pool.this.id]
    }
  }

  rolling_upgrade_policy {
    max_batch_instance_percent              = 20
    max_unhealthy_instance_percent          = 20
    max_unhealthy_upgraded_instance_percent = 20
    pause_time_between_batches              = "PT30S"
    cross_zone_upgrades_enabled             = true
  }

  automatic_instance_repair {
    enabled      = true
    grace_period = "PT10M"
  }

  extension {
    name                       = "ApplicationHealthLinux"
    publisher                  = "Microsoft.ManagedServices"
    type                       = "ApplicationHealthLinux"
    type_handler_version       = "1.0"
    auto_upgrade_minor_version = true
    settings = jsonencode({
      protocol    = "http"
      port        = 80
      requestPath = "/healthz"
    })
  }

  # Prevent Terraform drift when Azure Monitor Autoscale adjusts active instance count.
  lifecycle {
    ignore_changes = [instances]
  }

  depends_on = [
    azurerm_subnet_nat_gateway_association.app,
    azurerm_subnet_network_security_group_association.app,
    azurerm_lb_rule.http,
  ]
}

# Azure Monitor Autoscale: Min 2 / Default 2 / Max 5 with asymmetric scale-out & scale-in cooldowns.
resource "azurerm_monitor_autoscale_setting" "vmss" {
  name                = "autoscale-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  target_resource_id  = azurerm_linux_virtual_machine_scale_set.this.id
  enabled             = true
  tags                = local.common_tags

  profile {
    name = "cpu-ha-profile"

    capacity {
      default = tostring(var.default_instances)
      minimum = tostring(var.min_instances)
      maximum = tostring(var.max_instances)
    }

    rule {
      metric_trigger {
        metric_name        = "Percentage CPU"
        metric_resource_id = azurerm_linux_virtual_machine_scale_set.this.id
        time_grain         = "PT1M"
        statistic          = "Average"
        time_window        = "PT5M"
        time_aggregation   = "Average"
        operator           = "GreaterThan"
        threshold          = 70
      }

      scale_action {
        direction = "Increase"
        type      = "ChangeCount"
        value     = "1"
        cooldown  = "PT5M"
      }
    }

    rule {
      metric_trigger {
        metric_name        = "Percentage CPU"
        metric_resource_id = azurerm_linux_virtual_machine_scale_set.this.id
        time_grain         = "PT1M"
        statistic          = "Average"
        time_window        = "PT10M"
        time_aggregation   = "Average"
        operator           = "LessThan"
        threshold          = 25
      }

      scale_action {
        direction = "Decrease"
        type      = "ChangeCount"
        value     = "1"
        cooldown  = "PT10M"
      }
    }
  }
}
