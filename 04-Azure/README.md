# 🔷 04 — Microsoft Azure & AZ-104 (Phase 2: W04–W08 · Jan 18 – Feb 21, 2027)

> **Cert #1 First!** **100 Core Hours** (`30` Azure mods + `AZ-1→4` + timed mocks) → **🎯 AZ-104 Exam on `Sun Feb 21, 2027`!**

## 🛡️ Mandatory Cost Guardrails
- [ ] Create dedicated lab Resource Groups (`rg-lab-wXX`) for one-command cleanup (`az group delete -n rg-lab-wXX --yes --no-wait`)
- [ ] Configure **Azure Cost Budget Alert** at subscription level
- [ ] Audit every Sunday for orphaned Disks, Public IPs, NAT Gateways & App Gateways

## 30 Modules → 5 Weekly Blocks (`W04–W08`)
- **W04 (Jan 18–24 · Mods 01–08):** MG/Sub/RG, Entra ID, RBAC, MFA, Managed Identity, Key Vault — *`AZ-4`*
- **W05 (Jan 25–31 · Mods 09–16):** VMs, Storage, Disks, VMSS, App Service — *`AZ-1` & `AZ-2`*
- **W06 (Feb 01–07 · Mods 17–23):** VNet, Peering, NSG/ASG, NAT GW, Firewall, LB, AppGW + WAF — *`AZ-3`*
- **W07 (Feb 08–14 · Mods 24–30):** Traffic Manager, CDN, Images, MySQL Flex, Monitor/KQL, Storage Security, Azure Files
- **W08 (Feb 15–21):** AZ-104 Timed Mocks, Weak-Spot Revision & **🎯 AZ-104 Exam (`Sun Feb 21, 2027`)**

## AWS ↔ Azure Quick Equivalence Matrix (Reuse During W16–W21!)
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
- **Phase 2 (`W04–W06`):** `AZ-4` IAM/Entra/MFA/KV (`W04`) · `AZ-1` VM Mgmt (`W05`) · `AZ-2` HA VMSS+LB (`W05`) · `AZ-3` Secure VNet+Peering (`W06`)
- **Phase 8–9 (`W26–W33`):** `AZ-8` Reusable TF Modules (`W26`) · `AZ-6` Infra w/ Jenkins (`W27`) · `AZ-5` Python Docker CI/CD (`W28`) · `AZ-7` AKS+TF+GitOps (`W33`)

## 🎥 Free Direct YouTube Courses (Gold Standard!)
- **Deep Architecture:** [John Savill — Azure Master Class v3](https://www.youtube.com/playlist?list=PLlVtbbG169nGccbp8VSpAozu3w9xSQJoY)
- **Exam Prep:** [John Savill — AZ-104 Study List](https://www.youtube.com/playlist?list=PLlVtbbG169nGlGPWs9xaLKT1KfwqREHbs)
- **DevOps Track:** [Abhishek Veeramalla — Azure Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIcxgCUyBHVOcWs0Krjx9xR)
- **Interactive Watch/Skip + 22 Q&As:** [Azure Topic Page](../detail.html?topic=azure) · [Full Guide](../01-Roadmap/course-resources-guide.md)
