# 🔷 04 — Microsoft Azure (Month 3: Feb 22 – Mar 21, 2027)

## 🛡️ Mandatory Cost Guardrails
- [ ] Create dedicated lab Resource Groups (`rg-lab-wXX`) for one-command cleanup (`az group delete -n rg-lab-wXX --yes --no-wait`)
- [ ] Configure **Azure Cost Budget Alert** at subscription level
- [ ] Audit every Sunday for orphaned Disks, Public IPs, NAT Gateways & App Gateways

## AWS ↔ Azure Quick Equivalence Matrix (Expand During W09–W12!)
| Capability | AWS | Microsoft Azure |
|------------|-----|-----------------|
| Identity | IAM (Users/Roles/Policies) | Entra ID + Azure RBAC + Managed Identity |
| Governance | Organizations + SCPs | Management Groups + Azure Policy |
| Secrets/Keys | KMS + Secrets Manager | Azure Key Vault |
| Compute | EC2 / ASG | Azure VMs / VMSS |
| Object Storage | S3 | Blob Storage |
| Network | VPC / SG / NACL | VNet / NSG / ASG |
| L4 / L7 LB | NLB / ALB + WAF | Azure LB / Application Gateway + WAF |
| DNS / Global | Route 53 / CloudFront | Azure DNS / Traffic Manager / Front Door |
| Managed K8s | EKS | AKS |
| Monitoring | CloudWatch / CloudTrail | Azure Monitor / Log Analytics (KQL) / Activity Log |

## Azure Projects (8 Total)
- **Month 3:** `AZ-4` IAM/Entra/MFA/KV (W09) · `AZ-1` VM Mgmt (W10) · `AZ-2` HA VMSS+LB (W10) · `AZ-3` Secure VNet+Peering (W11)
- **Month 4:** `AZ-8` Reusable TF Modules (W13) · `AZ-6` Infra w/ Jenkins (W14) · `AZ-5` Python Docker CI/CD (W15) · `AZ-7` AKS+TF+Jenkins (W17)

## Recommended Resources
- **Primary (Free):** [Microsoft Learn — AZ-104 Path](https://learn.microsoft.com/en-us/credentials/certifications/azure-administrator/) (includes free sandboxes!)
- **Best Video (Free):** John Savill's Technical Training (YouTube — *Azure Master Class* + *AZ-104 Study Cram*)
- **DevOps Focus (Free):** [Abhishek Veeramalla — Azure Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIcxgCUyBHVOcWs0Krjx9xR) + [GitHub Repo](https://github.com/iam-veeramalla/Azure-zero-to-hero)
- **Best Practice Exams:** [TutorialsDojo — AZ-104](https://tutorialsdojo.com)

Full guide: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)
