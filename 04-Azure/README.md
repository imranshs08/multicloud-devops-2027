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

## Recommended Udemy Course
- **#1 Pick:** **[AZ-104 Microsoft Azure Administrator - Complete Exam Prep](https://www.udemy.com/courses/search/?q=AZ-104+Microsoft+Azure+Administrator+Scott+Duffy)** — *Scott Duffy* (Udemy)
- **Alternative (deeper pace):** *Microsoft Azure: From Zero to Hero - The Complete Guide* — *Alan Rodrigues* (Udemy)
- **Practice Exams Add-On (W12–W14):** *AZ-104 Practice Tests* — Scott Duffy (Udemy)
- **5-YOE YouTube (Even Better Than Most Paid Courses!):** [John Savill — Azure Master Class v3](https://www.youtube.com/playlist?list=PLlVtbbG169nGccbp8VSpAozu3w9xSQJoY) · [AZ-104 Study List](https://www.youtube.com/playlist?list=PLlVtbbG169nGlGPWs9xaLKT1KfwqREHbs) · [Veeramalla Azure Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvIcxgCUyBHVOcWs0Krjx9xR)

Full Udemy stack: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)
