# AWS (30+ Core Services & SAA-C03 Architecture) — Deep SRE Field Manual & Visual Guide

> **Weeks:** `W16–W21` (**AWS SAA-C03 Target: Sun May 23, 2027!** · 100h) + `W22` lock  
> **Domain:** Multi-Cloud / IAM, VPC, EC2, EKS, S3, CloudFront, Messaging, KMS & FinOps  
> **Progress:** **0 / 3 resources watched** *(ready to study — pre-built to the 10-Point Gold-Standard Rubric!)*

---

## 1. IAM Policy Evaluation Order, Cross-Account & `IMDSv2`

### Definition
**AWS IAM** evaluates every API call across 5 layered policies: **Explicit `DENY`** → **Org SCPs** → **Permissions Boundaries / Session Policies** → **Identity & Resource `ALLOW`** → **Implicit `DENY`**.

### Analogy
**Airport security checkpoints:** Even a VIP pilot (**`AdministratorAccess`**) gets turned back if **ANY single sign says NO (`Explicit DENY` or `SCP`)**!

![AWS Reference Multi-AZ Architecture & IAM Evaluation](images/aws-multi-az-iam.png)

### Cross-Account Access & Security Rules
- **Same-account:** Needs Identity **OR** Resource policy `Allow`.
- **Cross-account (`Account B` → `Account A` S3):** Requires **BOTH** Identity `Allow` in Account B **AND** Resource Policy `Allow` in Account A *(plus KMS Key Policy if SSE-KMS encrypted!)*.
- **Enforce `IMDSv2` (`http-tokens=required`):** Blocks SSRF attacks from stealing temporary EC2 IAM role credentials via simple HTTP `GET http://169.254.169.254/...`!
- **Zero Static Keys:** Use **IAM Roles** (EC2 instance profiles, **EKS IRSA / Pod Identity**, **GitHub Actions OIDC**) everywhere.

---

## 2. VPC, Transit Gateway, PrivateLink & Load Balancers
- **5 Reserved IPs per subnet** (`.0`, `.1` router, `.2` DNS, `.3` reserved, broadcast → `/28` = `11` usable!).
- **VPC Peering vs Transit Gateway (`TGW`):** Peering is **non-transitive** and becomes an $N(N-1)/2$ spaghetti mesh (`10` VPCs = `45` peerings!). **TGW** is a central hub-and-spoke transitive router (`10` VPCs = `10` attachments!).
- **VPC Endpoints (Save Huge NAT Bills!):**
  - **Gateway Endpoints (FREE!):** **S3 & DynamoDB only** — injected straight into Route Tables, bypassing `$0.045/GB` NAT GW processing fees!
  - **Interface Endpoints (`PrivateLink`):** ENI inside your subnet for ECR, SSM, Secrets Manager, CloudWatch, SQS, custom SaaS.
- **ALB vs NLB vs GWLB:** `ALB` = L7 HTTP/gRPC/WAF · `NLB` = L4 TCP/UDP/TLS static IP & extreme PPS · `GWLB` = L3 inline firewall/IDS inspection appliances.

---

## 3. S3 + CloudFront OAC, Messaging & Serverless
- **S3 Security:** Enable **Block Public Access** + **CloudFront Origin Access Control (`OAC`)** (never public buckets!) + **SSE-KMS** + Lifecycle rules (`Standard → IA → Glacier Instant/Deep Archive`).
- **SQS vs SNS vs EventBridge:**
  - **`SQS`:** Pull-based decoupling queue + **DLQ** (*Dead-Letter Queue*) for retries (FIFO = exact order/dedup).
  - **`SNS`:** Push-based **fan-out pub/sub** (1 event → multiple SQS/Lambda/email subscribers).
  - **`EventBridge`:** Content-filtering event bus + SaaS integrations + cron schedules.

---

## 4. Runnable AWS CLI Commands (`$0` Safe Checks!)
```bash
# Verify current identity & enforce IMDSv2 on an instance
aws sts get-caller-identity
aws ec2 modify-instance-metadata-options --instance-id i-0123456789 \
  --http-tokens required --http-endpoint enabled

# Check unattached EBS volumes & idle EIPs (instant FinOps savings!)
aws ec2 describe-volumes --filters Name=status,Values=available \
  --query 'Volumes[].[VolumeId,Size,VolumeType]' --output table
aws ec2 describe-addresses --query 'Addresses[?AssociationId==null].[PublicIp,AllocationId]' --output table

# List running EC2 instances before 09:55 AM teardown
aws ec2 describe-instances --filters Name=instance-state-name,Values=running \
  --query 'Reservations[].Instances[].[InstanceId,InstanceType,Tags[?Key==`Name`].Value|[0]]' --output table
```

---

## 5. Real-World Production Incident Playbooks

### Incident A — `AdministratorAccess` User Gets `AccessDenied` Calling `ec2:RunInstances`
- **Triage:** Check **Org SCP** (`aws organizations list-policies-for-target`) + **Permissions Boundary** + **Session Policy**!
- **Root Cause:** Region-restriction SCP denied `ap-south-2` (SCPs restrict even account `root`!).

### Incident B — Surprise `$480/month` AWS NAT Gateway Bill on a Small Cluster
- **Triage:** Check VPC Flow Logs + Cost Explorer `NatGateway-Bytes`.
- **Root Cause:** Pods downloading giant ML models & backups from **S3** traversed the NAT Gateway (`$0.045/GB`) instead of a free S3 Gateway Endpoint!
- **Fix:** Add **free S3 & DynamoDB Gateway Endpoints** + 1 NAT GW per AZ (cuts cross-AZ transfer too!).

---

## 6. Senior 5-YOE / AWS SAA Interview Questions & Model Answers

1. **Q: Explain AWS IAM policy evaluation order in 60 seconds.**  
   - **A:** **Explicit `DENY` always wins** across every policy type. Next, the request must pass intersection guardrails (**Org SCPs**, **Permissions Boundaries**, **Session Policies**). Then at least one **Identity or Resource `ALLOW`** must match (cross-account needs **both**!). If nothing matches, it hits **Implicit `DENY`**.

2. **Q: Why do you enforce `IMDSv2` on EC2 instances?**  
   - **A:** `IMDSv1` lets any HTTP `GET` read `169.254.169.254`, so a simple SSRF vulnerability in an app can steal the EC2 IAM role's temporary credentials. **`IMDSv2`** requires a `PUT` token request with a custom header and hop limit (`1` for host-only), blocking SSRF and container-escape metadata theft.

3. **Q: When do you migrate from VPC Peering to Transit Gateway?**  
   - **A:** VPC Peering is **non-transitive** and grows quadratically ($N(N-1)/2$ meshes). Past **~5–10 VPCs** (or when adding centralized egress/inspection firewalls or VPN/Direct Connect sharing), **Transit Gateway** provides a clean hub-and-spoke transitive router.

4. **Q: How do you securely serve private S3 assets globally?**  
   - **A:** Turn **S3 Block Public Access ON**, deploy **CloudFront** with **Origin Access Control (`OAC`)**, and grant only that specific CloudFront distribution ARN `s3:GetObject` in the bucket policy — adding **WAF** & HTTPS-only viewer policies at the edge.

5. **Q: What's the #1 NAT Gateway HA + cost mistake?**  
   - **A:** Putting **1 NAT GW in a single AZ** creates a single point of failure AND charges cross-AZ data transfer fees for every other AZ's outbound traffic. Deploy **1 NAT GW per AZ** with local route tables + **free S3/DynamoDB Gateway Endpoints**.
