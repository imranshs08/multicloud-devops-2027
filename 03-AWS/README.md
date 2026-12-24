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

## Recommended Resources
- **Primary (Free):** [Abhishek Veeramalla — AWS Zero to Hero Playlist](https://www.youtube.com/playlist?list=PLdpzxOOAlwvLNOxX0RfndiYSt1Le9azze) + [GitHub Repo](https://github.com/iam-veeramalla/aws-devops-zero-to-hero)
- **Official Labs (Free):** [AWS Skill Builder](https://skillbuilder.aws) · [AWS Builder Center Workshops](https://builder.aws)
- **Optional Paid Deep/Fast:** Adrian Cantrill (`learn.cantrill.io`) for deep architecture · Stephane Maarek (Udemy) for fast exam prep
- **Best Practice Exams:** [TutorialsDojo — AWS SAA-C03](https://tutorialsdojo.com)

Full guide: [course-resources-guide.md](../01-Roadmap/course-resources-guide.md)
