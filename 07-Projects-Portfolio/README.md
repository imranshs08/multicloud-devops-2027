# 🏆 07 — Portfolio Projects Master Index (18 Total: 8 AWS + 8 Azure + AI + OpenShift)

> **Rule:** Every project gets a **diagram**, **one-command reproduce/teardown**, **security notes**, **cost estimate**, and **zero secrets**.

| ID | Cloud | Project | Target Week | Folder / External Repo | Status |
|----|-------|---------|-------------|------------------------|--------|
| AWS-1 | AWS | Static Website (S3 + CloudFront + Route 53 + ACM) | W21 | `aws-01-static-site/` | ☐ |
| AWS-2 | AWS | Secure Multi-AZ VPC (Subnets + NAT + NACLs + SGs) | W08–09 | `aws-02-secure-vpc/` | ☐ |
| AWS-3 | AWS | Scalable Web App (EC2 + ELB + ASG + CloudWatch) | W08–09 | `aws-03-ec2-alb-asg/` | ☐ |
| AWS-4 | AWS | 3-Tier Multi-AZ App (EC2 + ALB + RDS + CF + WAF) | W21 | `aws-04-3tier-app/` | ☐ |
| AWS-5 | AWS | AWS Infra Provisioning with Jenkins CI/CD | W21 | `aws-05-jenkins-infra/` | ☐ |
| AWS-6 | AWS | Python Docker CI/CD (Jenkins + ECR + ECS/Beanstalk) | W35 | `aws-06-python-docker-cicd/` | ☐ |
| AWS-7 | AWS | EKS with Terraform + Jenkins/Argo CD GitOps | W28 | `aws-07-eks-tf-jenkins/` | ☐ |
| AWS-8 | AWS | Reusable Terraform Modules (15+ AWS Services) | W28 | `aws-08-terraform-modules/` | ☐ |
| AZ-1 | Azure | Deploy & Manage Azure VMs (Win/Linux, AvSet, Advisor) | W21 | `az-01-vm-management/` | ☐ |
| AZ-2 | Azure | HA Web App (VMSS + Azure Load Balancer) | W21 | `az-02-ha-vmss-lb/` | ☐ |
| AZ-3 | Azure | Secure Segmented VNet + Cross-Region Peering | W35 | `az-03-secure-vnet/` | ☐ |
| AZ-4 | Azure | IAM / Entra ID (RBAC, MFA, Conditional Access, KV) | W28 | `az-04-iam-entra-kv/` | ☐ |
| AZ-5 | Azure | Python Docker Build & Deploy with Jenkins CI/CD | W35 | `az-05-python-docker-cicd/` | ☐ |
| AZ-6 | Azure | Azure Infra (VMs/VNets/LB/VMSS) with Jenkins CI/CD | W21 | `az-06-jenkins-infra/` | ☐ |
| AZ-7 | Azure | AKS with Terraform + Jenkins/Argo CD GitOps | W28 | `az-07-aks-tf-jenkins/` | ☐ |
| AZ-8 | Azure | Reusable Terraform Modules (15+ Azure Services) | W28 | `az-08-terraform-modules/` | ☐ |
| CAP-1 | Multi | End-to-End Multi-Cloud + DevOps + AI Runbook Capstone | W35 | `capstone-multicloud-aiops/` | ☐ |
| OCP-1 | OpenShift | Enterprise 3-Tier App on OCP 4 (SCC + GitOps + Re-encrypt Route + Monitoring) | W48 | `ocp-01-enterprise-app/` | ☐ |

## Project README Checklist
- [ ] Problem statement & Architecture diagram (Excalidraw / Draw.io / Mermaid)
- [ ] Tech stack & prerequisites
- [ ] Exact deploy & verify commands
- [ ] Security choices (least privilege, encryption, no public DB, non-root containers)
- [ ] Cost estimate & **exact destroy/cleanup command**
- [ ] Lessons learned / troubleshooting gotchas
