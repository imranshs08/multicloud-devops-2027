# Zone-Redundant Standard Public Load Balancer (99.99% SLA) with HTTP /healthz probe.
# disable_outbound_snat = true ensures all outbound egress routes cleanly via Azure NAT Gateway.

resource "azurerm_public_ip" "lb" {
  name                = "pip-lb-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  allocation_method   = "Static"
  sku                 = "Standard"
  zones               = var.availability_zones
  tags                = local.common_tags
}

resource "azurerm_lb" "this" {
  name                = "lb-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  sku                 = "Standard"
  sku_tier            = "Regional"
  tags                = local.common_tags

  frontend_ip_configuration {
    name                 = "fe-public-http"
    public_ip_address_id = azurerm_public_ip.lb.id
  }
}

resource "azurerm_lb_backend_address_pool" "this" {
  name            = "bep-${local.name_prefix}"
  loadbalancer_id = azurerm_lb.this.id
}

resource "azurerm_lb_probe" "http_healthz" {
  name                = "probe-http-healthz"
  loadbalancer_id     = azurerm_lb.this.id
  protocol            = "Http"
  port                = 80
  request_path        = "/healthz"
  interval_in_seconds = 5
  number_of_probes    = 2
}

resource "azurerm_lb_rule" "http" {
  name                           = "rule-http-80"
  loadbalancer_id                = azurerm_lb.this.id
  protocol                       = "Tcp"
  frontend_port                  = 80
  backend_port                   = 80
  frontend_ip_configuration_name = "fe-public-http"
  backend_address_pool_ids       = [azurerm_lb_backend_address_pool.this.id]
  probe_id                       = azurerm_lb_probe.http_healthz.id
  disable_outbound_snat          = true
  tcp_reset_enabled              = true
  idle_timeout_in_minutes        = 4
}
