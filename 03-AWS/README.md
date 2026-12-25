# ☁️ 03 — AWS Solutions Architect & DB Ops (Phase 5: W16–W21 · Apr 12 – May 23, 2027)

> **Cert-First Order:** Right **after `AZ-104` (`Feb 21`) and `CKA` (`Apr 11`)!** — **120 Core Hours** (`32` AWS mods + `20h` DB Ops for SREs + optional **`AWS SAA-C03` on Sun May 23, 2027**).

## 🛡️ Mandatory Cost Guardrails (Before Creating ANY Resource!)
- [ ] Enable MFA on Root account & stop using Root
- [ ] Create IAM admin user/role + **AWS Budget Alert ($5 warning / $10 critical)**
- [ ] Default region pinned (e.g., `ap-south-1` or `us-east-1`)
- [ ] **Sunday Kill-Switch Checklist:** Terminate EC2, NAT GW, ALB/NLB, RDS, EKS, ECS tasks, unattached EBS/Elastic IPs

## 32 Modules + DB Ops → 6 Weekly Blocks (`W16–W21`)
- **W16 (Apr 12–18 · Mods 01–11):** Cloud Intro, Regions/AZs, IAM/IMDSv2, EC2/Launch Types, S3/Glacier, CLI, Apache HTTPD, SG/EIP, AMI/Snapshots, EBS/EFS — *`AWS-1`*
- **W17 (Apr 19–25 · Mods 12–13):** VPC/Subnets, Peering/TGW/NAT/NACL/SGs — *`AWS-2`*
- **W18 (Apr 26–May 02 · Mods 14–18):** ALB/NLB/GWLB, ASG, Route 53, SNS, SQS — *`AWS-3`*
- **W19 (May 03–09 · Mods 19–25):** Lambda, CloudWatch, CloudTrail, CloudFront, RDS intro, DynamoDB, Elastic Beanstalk — *`AWS-4`*
- **W20 (May 10–16 · DB Ops 20h):** RDS Multi-AZ, Read Replicas, RDS Proxy/PgBouncer pooling, slow queries, **tested restore drill** & Expand-and-Contract migrations
- **W21 (May 17–23 · Mods 26–32):** Inspector, WAF & Shield, KMS, Billing/Cost Mgmt, Organizations/SCPs, ECS, EKS + optional **🎯 AWS SAA-C03 Exam (`Sun May 23, 2027`)**

## AWS Projects (8 Total)
- **Phase 5 (`W16–W21`):** `AWS-1` Static Website · `AWS-2` Secure Multi-AZ VPC · `AWS-3` Scalable EC2+ELB+ASG · `AWS-4` 3-Tier Multi-AZ App (+RDS+WAF)
- **Phase 8–9 (`W26–W33`):** `AWS-8` Reusable TF Modules (`W26`) · `AWS-5` Infra w/ Jenkins (`W27`) · `AWS-6` Python Docker CI/CD (`W28`) · `AWS-7` EKS+TF+GitOps (`W33`)

## 🎥 Free Direct YouTube Courses (Validated)
- **Primary DevOps Track:** [Abhishek Veeramalla — AWS Zero to Hero Playlist](https://www.youtube.com/playlist?list=PLdpzxOOAlwvLNOxX0RfndiYSt1Le9azze)
- **SAA-C03 Reference (Chapters Only):** [freeCodeCamp — AWS SAA-C03 Full Course](https://www.youtube.com/watch?v=c3Cn4xYfxJY)
- **VPC / TGW / PrivateLink:** [Cloud with Vin — 50 VPCs Architecture](https://www.youtube.com/watch?v=hLKYlZOK4J0)
- **DB Ops for SREs:** [PostgreSQL Connection Pooling](https://www.youtube.com/watch?v=GTeCtIoV2Tw) · [Expand & Contract](https://www.youtube.com/watch?v=2XhMr0UvU0c) · [RDS Multi-AZ & Proxy](https://www.youtube.com/watch?v=fW_prKJR79Y)
- **Interactive Watch/Skip + 22 Q&As:** [AWS Topic Page](../detail.html?topic=aws) · [DB Ops](../detail.html?topic=db-ops) · [Full Guide](../01-Roadmap/course-resources-guide.md)
