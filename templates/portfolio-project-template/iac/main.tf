# Starter baseline resource using Terraform's built-in `terraform_data` so
# `terraform validate` and `terraform test` pass cleanly out of the box with $0 spend.
# Replace or extend this file with your project's AWS / Azure / Kubernetes resources,
# attaching `local.common_tags` to every taggable cloud resource.

resource "terraform_data" "project_baseline" {
  input = {
    name_prefix = local.name_prefix
    region      = var.region
    tags        = local.common_tags
  }
}
