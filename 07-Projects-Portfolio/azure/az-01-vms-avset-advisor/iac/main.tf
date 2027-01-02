resource "azurerm_resource_group" "this" {
  name     = "rg-${local.name_prefix}"
  location = var.region
  tags     = local.common_tags
}

resource "azurerm_log_analytics_workspace" "this" {
  name                = "law-${local.name_prefix}"
  location            = azurerm_resource_group.this.location
  resource_group_name = azurerm_resource_group.this.name
  sku                 = "PerGB2018"
  retention_in_days   = var.log_retention_days
  tags                = local.common_tags
}

# Optional production Resource Lock — blocks accidental RG/VM deletion even by Subscription Owners.
resource "azurerm_management_lock" "rg_no_delete" {
  count = var.enable_delete_lock ? 1 : 0

  name       = "lock-cannot-delete-${local.name_prefix}"
  scope      = azurerm_resource_group.this.id
  lock_level = "CanNotDelete"
  notes      = "Protects AZ-1 VMs, Managed Disks, and Recovery Services Vault from accidental deletion."
}
