terraform {
  required_version = ">= 1.10.0, < 2.0.0"

  # Uncomment the provider block matching this project's target cloud when
  # implementing cloud resources. Keeping the starter template provider-free
  # allows offline `terraform init -backend=false`, `validate`, and `test`.
  #
  # required_providers {
  #   aws = {
  #     source  = "hashicorp/aws"
  #     version = "~> 5.90"
  #   }
  #   azurerm = {
  #     source  = "hashicorp/azurerm"
  #     version = "~> 4.20"
  #   }
  # }
}
