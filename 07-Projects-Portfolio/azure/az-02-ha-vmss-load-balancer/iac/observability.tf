# Standard Load Balancer Diagnostics + 4 Production Metric Alerts (Dip/Vip Availability, SNAT, CPU).

resource "azurerm_monitor_diagnostic_setting" "lb" {
  name                       = "diag-lb-${local.name_prefix}"
  target_resource_id         = azurerm_lb.this.id
  log_analytics_workspace_id = azurerm_log_analytics_workspace.this.id

  enabled_metric {
    category = "AllMetrics"
  }
}

resource "azurerm_monitor_action_group" "ops" {
  name                = "ag-${local.name_prefix}-ops"
  resource_group_name = azurerm_resource_group.this.name
  short_name          = "az02haops"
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

# Alert 1: Load Balancer Backend Health Probe Drop (DipAvailability < 100%)
resource "azurerm_monitor_metric_alert" "lb_dip_availability" {
  name                = "alert-${local.name_prefix}-lb-dip-availability"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_lb.this.id]
  description         = "Fires when Standard Load Balancer backend health probe DipAvailability drops below 100%."
  severity            = 1
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Network/loadBalancers"
    metric_name      = "DipAvailability"
    aggregation      = "Average"
    operator         = "LessThan"
    threshold        = 100
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}

# Alert 2: Load Balancer Data Path Availability Drop (VipAvailability < 100%)
resource "azurerm_monitor_metric_alert" "lb_vip_availability" {
  name                = "alert-${local.name_prefix}-lb-vip-availability"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_lb.this.id]
  description         = "Fires when Standard Load Balancer frontend data-path VipAvailability drops below 100%."
  severity            = 1
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Network/loadBalancers"
    metric_name      = "VipAvailability"
    aggregation      = "Average"
    operator         = "LessThan"
    threshold        = 100
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}

# Alert 3: NAT Gateway Failed SNAT Connections (SNAT Exhaustion Early Warning)
resource "azurerm_monitor_metric_alert" "nat_snat_failed" {
  name                = "alert-${local.name_prefix}-nat-snat-failed"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_nat_gateway.this.id]
  description         = "Fires when Azure NAT Gateway records failed SNAT connection attempts (> 0 in 5m)."
  severity            = 2
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Network/natGateways"
    metric_name      = "SNATConnectionCount"
    aggregation      = "Total"
    operator         = "GreaterThan"
    threshold        = 0

    dimension {
      name     = "ConnectionState"
      operator = "Include"
      values   = ["Failed"]
    }
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}

# Alert 4: VMSS Sustained High CPU (> 85% for 5 minutes)
resource "azurerm_monitor_metric_alert" "vmss_high_cpu" {
  name                = "alert-${local.name_prefix}-vmss-high-cpu"
  resource_group_name = azurerm_resource_group.this.name
  scopes              = [azurerm_linux_virtual_machine_scale_set.this.id]
  description         = "Fires when VMSS average Percentage CPU exceeds 85% for 5 minutes (approaching autoscale ceiling)."
  severity            = 2
  frequency           = "PT1M"
  window_size         = "PT5M"
  tags                = local.common_tags

  criteria {
    metric_namespace = "Microsoft.Compute/virtualMachineScaleSets"
    metric_name      = "Percentage CPU"
    aggregation      = "Average"
    operator         = "GreaterThan"
    threshold        = 85
  }

  action {
    action_group_id = azurerm_monitor_action_group.ops.id
  }
}
