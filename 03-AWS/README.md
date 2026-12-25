# ☁️ 03 — AWS Solutions Architect (Month 2: Jan 25 – Feb 21, 2027)

## 🛡️ Mandatory Cost Guardrails (Before Creating ANY Resource!)
- [ ] Enable MFA on Root account & stop using Root
- [ ] Create IAM admin user/role + **AWS Budget Alert ($5 warning / $10 critical)**
- [ ] Default region pinned (e.g., `ap-south-1` or `us-east-1`)
- [ ] **Sunday Kill-Switch Checklist:** Terminate EC2, NAT GW, ALB/NLB, RDS, EKS, ECS tasks, unattached EBS/Elastic IPs

## 32 Modules → 4 Weekly Blocks
- **W05 (Mods 1–11):** Cloud Intro, Regions/AZs, IAM/MFA, EC2/Launch Types, S3/Glacier, CLI, Apache HTTPD, SG/EIP, AMI/Snapshots, EBS/EFS
- **W06 (Mods 12–18):** VPC/Subnets, Peering/TGW/NAT/NACL, ELB/TG, ASG, GoDaddy + Route 53, SNS, SQS
- **W07 (Mods 19–25):** Lambda, CloudWatch, CloudTrail, CloudFront, RDS Multi-AZ, DynamoDB, Elastic Beanstalk
- **W08 (Mods 26–32):** Inspector, WAF & Shield, KMS, Billing/Cost Mgmt, Organizations/SCPs, ECS, EKS

## AWS Projects (8 Total)
- **Month 2:** `AWS-1` Static Website (S3+CloudFront+R53+ACM) · `AWS-2` Secure Multi-AZ VPC · `AWS-3` Scalable EC2+ELB+ASG · `AWS-4` 3-Tier Multi-AZ App (+RDS+WAF)
- **Month 4:** `AWS-8` Reusable TF Modules (W13) · `AWS-5` Infra w/ Jenkins (W14) · `AWS-6` Python Docker CI/CD (W15) · `AWS-7` EKS+TF+Jenkins (W17)

## 🎥 Free Direct YouTube Courses (Validated)
- **Primary DevOps Track:** [Abhishek Veeramalla — AWS Zero to Hero Playlist](https://www.youtube.com/playlist?list=PLdpzxOOAlwvLNOxX0RfndiYSt1Le9azze)
- **SAA-C03 Reference (Chapters Only):** [freeCodeCamp — AWS SAA-C03 Full Course](https://www.youtube.com/watch?v=c3Cn4xYfxJY)
- **VPC / TGW / PrivateLink:** [Cloud with Vin — 50 VPCs: Transit Gateway & PrivateLink](https://www.youtube.com/watch?v=hLKYlZOK4J0)
- **Interactive Watch/Skip + 22 Q&As:** [AWS Topic Page](../detail.html?topic=aws) · [Full Guide](../01-Roadmap/course-resources-guide.md)
