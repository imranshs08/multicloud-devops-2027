window.PHASE5_PLAYGROUND = {
  "version": "1.0",
  "phase": "P5",
  "title": "Phase 5 Enterprise SRE Playground — AWS Core, SAA-C03 & DB Ops (W16–W21)",
  "subtitle": "10 real-world AWS & Database SRE labs: IAM/IMDSv2, S3 Block Public Access, VPC/TGW/NACL vs SG, ALB/ASG, SQS/SNS, Lambda, RDS Multi-AZ & Proxy, KMS/SCPs & $0 Cleanup.",
  "sections": [
    [
      "w16",
      "W16 IAM & S3 (2)"
    ],
    [
      "w17",
      "W17 VPC & SG/NACL (2)"
    ],
    [
      "w18",
      "W18 ALB/SQS/DNS (2)"
    ],
    [
      "w20",
      "W20 RDS & DB Ops (2)"
    ],
    [
      "w21",
      "W21 KMS & Cleanup (2)"
    ]
  ],
  "challenges": [
    {
      "id": "p5_aws01",
      "section": "w16",
      "code": "AWS-501",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "aws",
      "title": "SSRF Stole EC2 Creds! Enforce IMDSv2 + Least-Privilege IAM Policy",
      "ticketSeverity": "SEV-1 · SEC",
      "scenario": "An SSRF vulnerability hit http://169.254.169.254/latest/meta-data/ and stole temporary IAM credentials! Write a least-privilege IAM Policy JSON (/tmp/pg-p5/s3-ro-policy.json) scoped to 1 bucket prefix + document mandatory IMDSv2 enforcement.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create a least-privilege AWS IAM policy JSON at /tmp/pg-p5/s3-ro-policy.json.",
        "Step 3: Set Statement[0].Action strictly to [\"s3:GetObject\"] (array!) and Statement[0].Resource to an ARN containing 'prod-assets/public/*' (e.g., 'arn:aws:s3:::prod-assets/public/*').",
        "Step 4: Validate JSON with python3 and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/s3-ro-policy.json && echo 'READY: Build least-privilege IAM JSON & IMDSv2 fix.'",
      "resetCmd": "rm -f /tmp/pg-p5/s3-ro-policy.json && echo 'RESET: Removed s3-ro-policy.json'",
      "starterCmd": "# Remember: IMDSv2 requires PUT token header (blocks simple GET SSRF attacks!)",
      "hints": [
        "Goal: Valid JSON at /tmp/pg-p5/s3-ro-policy.json where Statement[0].Action == ['s3:GetObject'] and 'prod-assets/public/*' is inside Statement[0].Resource.",
        "cat >/tmp/pg-p5/s3-ro-policy.json <<'EOF'\n{\"Version\":\"2012-10-17\",\"Statement\":[{\"Effect\":\"Allow\",\"Action\":[\"s3:GetObject\"],\"Resource\":\"arn:aws:s3:::prod-assets/public/*\"}]}\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/s3-ro-policy.json <<'EOF'\n{\n  \"Version\": \"2012-10-17\",\n  \"Statement\": [\n    {\n      \"Sid\": \"ReadPublicAssetsOnly\",\n      \"Effect\": \"Allow\",\n      \"Action\": [\"s3:GetObject\"],\n      \"Resource\": \"arn:aws:s3:::prod-assets/public/*\"\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p5/s3-ro-policy.json\")); s=d[\"Statement\"][0]; assert s[\"Action\"]==[\"s3:GetObject\"] and s[\"Resource\"]!=\"*\"; print(\"IAM_LEAST_PRIV_OK\")'\n# Enforce IMDSv2:\n# aws ec2 modify-instance-metadata-options --instance-id i-0123 --http-tokens required --http-put-response-hop-limit 1"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/s3-ro-policy.json <<'EOF'\n{\n  \"Version\": \"2012-10-17\",\n  \"Statement\": [\n    {\n      \"Sid\": \"ReadPublicAssetsOnly\",\n      \"Effect\": \"Allow\",\n      \"Action\": [\"s3:GetObject\"],\n      \"Resource\": \"arn:aws:s3:::prod-assets/public/*\"\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p5/s3-ro-policy.json\")); s=d[\"Statement\"][0]; assert s[\"Action\"]==[\"s3:GetObject\"] and s[\"Resource\"]!=\"*\"; print(\"IAM_LEAST_PRIV_OK\")'\n# Enforce IMDSv2:\n# aws ec2 modify-instance-metadata-options --instance-id i-0123 --http-tokens required --http-put-response-hop-limit 1",
      "flagBreakdown": [
        [
          "--http-tokens required",
          "Disables vulnerable IMDSv1 (blocks unauthenticated GET SSRF!)."
        ],
        [
          "--http-put-response-hop-limit 1",
          "Prevents Docker containers inside EC2 from stealing host EC2 IAM role!"
        ]
      ],
      "checks": [
        {
          "label": "Valid IAM JSON scoped strictly to s3:GetObject on 1 prefix",
          "cmd": "python3 -c 'import json; d=json.load(open(\"/tmp/pg-p5/s3-ro-policy.json\")); s=d[\"Statement\"][0]; assert s[\"Action\"]==[\"s3:GetObject\"] and \"prod-assets/public/*\" in s[\"Resource\"]'",
          "simMatch": [
            "s3:GetObject",
            "prod-assets"
          ]
        }
      ],
      "concept": {
        "architecture": "App -> IAM Role (short-lived STS creds) + IMDSv2 (--http-tokens required, hop-limit=1) -> S3 Prefix Policy",
        "underTheHood": "AWS Policy eval order: Explicit Deny -> SCP -> Resource Policy -> Permission Boundary -> Session Policy -> Identity Policy -> Implicit Deny.",
        "multiCloud": "AWS IAM Roles / IRSA ↔ Azure Managed Identity / Workload Identity. AWS SCP ↔ Azure Policy.",
        "secCostTraps": "Never create long-lived IAM Access Keys for apps or CI/CD — use IAM Roles / OIDC federation!",
        "interviewPitch": "\"I shut down metadata SSRF attacks by enforcing IMDSv2 (--http-tokens required, hop-limit 1) across EC2 launch templates and scoping IAM policies strictly to exact actions and ARNs. Remember explicit Deny always wins regardless of policy layer.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws02",
      "section": "w16",
      "code": "AWS-502",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "aws",
      "title": "Project AWS-1: S3 Lifecycle + Private Bucket + CloudFront OAC",
      "ticketSeverity": "SEV-2 · STORAGE",
      "scenario": "A public S3 bucket leaked customer PDFs! Build /tmp/pg-p5/s3-lifecycle.json (Standard -> Standard-IA 30d -> Glacier IR 90d -> Expire 365d) and document why CloudFront OAC beats public S3 websites.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create an S3 Bucket Lifecycle policy JSON at /tmp/pg-p5/s3-lifecycle.json.",
        "Step 3: Transition objects to 'STANDARD_IA' at 30 days, 'GLACIER_IR' at 90 days, and expire at '365' days.",
        "Step 4: Validate JSON and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/s3-lifecycle.json && echo 'READY: Build S3 lifecycle JSON.'",
      "resetCmd": "rm -f /tmp/pg-p5/s3-lifecycle.json && echo 'RESET: Removed s3-lifecycle.json'",
      "starterCmd": "# Remember: S3 Block Public Access ON + CloudFront Origin Access Control (OAC)!",
      "hints": [
        "Goal: /tmp/pg-p5/s3-lifecycle.json must contain 'STANDARD_IA', 'GLACIER_IR', and '365'.",
        "cat >/tmp/pg-p5/s3-lifecycle.json <<'EOF'\n{\"Rules\":[{\"ID\":\"tier-logs\",\"Status\":\"Enabled\",\"Filter\":{\"Prefix\":\"logs/\"},\"Transitions\":[{\"Days\":30,\"StorageClass\":\"STANDARD_IA\"},{\"Days\":90,\"StorageClass\":\"GLACIER_IR\"}],\"Expiration\":{\"Days\":365}}]}\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/s3-lifecycle.json <<'EOF'\n{\n  \"Rules\": [\n    {\n      \"ID\": \"logs-lifecycle\",\n      \"Status\": \"Enabled\",\n      \"Filter\": { \"Prefix\": \"logs/\" },\n      \"Transitions\": [\n        { \"Days\": 30, \"StorageClass\": \"STANDARD_IA\" },\n        { \"Days\": 90, \"StorageClass\": \"GLACIER_IR\" }\n      ],\n      \"Expiration\": { \"Days\": 365 }\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p5/s3-lifecycle.json\")); assert len(d[\"Rules\"][0][\"Transitions\"])==2; print(\"S3_LC_OK\")'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/s3-lifecycle.json <<'EOF'\n{\n  \"Rules\": [\n    {\n      \"ID\": \"logs-lifecycle\",\n      \"Status\": \"Enabled\",\n      \"Filter\": { \"Prefix\": \"logs/\" },\n      \"Transitions\": [\n        { \"Days\": 30, \"StorageClass\": \"STANDARD_IA\" },\n        { \"Days\": 90, \"StorageClass\": \"GLACIER_IR\" }\n      ],\n      \"Expiration\": { \"Days\": 365 }\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p5/s3-lifecycle.json\")); assert len(d[\"Rules\"][0][\"Transitions\"])==2; print(\"S3_LC_OK\")'",
      "flagBreakdown": [
        [
          "CloudFront OAC",
          "Keeps S3 bucket 100% private while serving HTTPS globally at edge."
        ],
        [
          "GLACIER_IR",
          "Archive pricing with MILLISECOND retrieval (vs 3-12h Glacier Flexible!)."
        ]
      ],
      "checks": [
        {
          "label": "Valid S3 lifecycle JSON (IA 30d -> GLACIER_IR 90d -> 365d)",
          "cmd": "grep -q 'STANDARD_IA' /tmp/pg-p5/s3-lifecycle.json && grep -q 'GLACIER_IR' /tmp/pg-p5/s3-lifecycle.json && grep -q '365' /tmp/pg-p5/s3-lifecycle.json",
          "simMatch": [
            "STANDARD_IA",
            "GLACIER_IR"
          ]
        }
      ],
      "concept": {
        "architecture": "User -> Route 53 -> CloudFront (HTTPS + WAF + OAC) -> Private S3 Bucket (Block Public Access ON + SSE-KMS)",
        "underTheHood": "S3 offers 11 nines durability across >=3 AZs automatically. Objects <128 KB aren't cost-effective to transition to IA!",
        "multiCloud": "S3 + CloudFront OAC ↔ Azure Blob + Front Door Private Link.",
        "secCostTraps": "Use Free S3 Gateway VPC Endpoints so EC2/EKS traffic avoids paying $0.045/GB NAT Gateway fees!",
        "interviewPitch": "\"For static sites and assets I keep S3 Block Public Access enabled and serve exclusively through CloudFront with Origin Access Control (OAC), automate tiering via Lifecycle rules, and add free S3 Gateway Endpoints inside VPCs to eliminate NAT fees.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws03",
      "section": "w17",
      "code": "AWS-503",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "aws",
      "title": "Project AWS-2: Stateful SG vs Stateless NACL Ephemeral Port Outage!",
      "ticketSeverity": "SEV-1 · NETWORK",
      "scenario": "A private subnet can send HTTPS (443) outbound, yet return packets get DROPPED silently! Build /tmp/pg-p5/sg-vs-nacl.txt diagnosing the classic stateless NACL trap (missing outbound/inbound ephemeral ports 1024-65535!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create /tmp/pg-p5/sg-vs-nacl.txt explaining why Security Groups are STATEFUL (return traffic auto-allowed) while Network ACLs are STATELESS (require explicit allow rules for ephemeral return ports '1024-65535').",
        "Step 3: Ensure 'STATEFUL', 'STATELESS', and '1024-65535' appear in the file, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/sg-vs-nacl.txt && echo 'READY: Document SG vs NACL outage fix.'",
      "resetCmd": "rm -f /tmp/pg-p5/sg-vs-nacl.txt && echo 'RESET: Removed sg-vs-nacl.txt'",
      "starterCmd": "# Remember: SG = Instance level, Stateful, Allow-only! NACL = Subnet level, Stateless, Allow+Deny!",
      "hints": [
        "Goal: /tmp/pg-p5/sg-vs-nacl.txt must contain 'STATEFUL', 'STATELESS', and '1024-65535'.",
        "cat >/tmp/pg-p5/sg-vs-nacl.txt <<'EOF'\nSecurity Group: STATEFUL (instance/ENI level; allow rules only; return traffic auto-allowed)\nNetwork ACL: STATELESS (subnet level; allow+deny; MUST allow ephemeral return ports 1024-65535)\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/sg-vs-nacl.txt <<'EOF'\nSecurity Group: Instance/ENI level | STATEFUL  | Allow rules ONLY (all evaluated)\nNetwork ACL:    Subnet level       | STATELESS | Allow & Deny (lowest rule # wins)\nReturn trap:    NACL MUST allow ephemeral ports 1024-65535 for return traffic!\nDebug tool:     VPC Flow Logs (ACCEPT vs REJECT) + Reachability Analyzer\nEOF\ncat /tmp/pg-p5/sg-vs-nacl.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/sg-vs-nacl.txt <<'EOF'\nSecurity Group: Instance/ENI level | STATEFUL  | Allow rules ONLY (all evaluated)\nNetwork ACL:    Subnet level       | STATELESS | Allow & Deny (lowest rule # wins)\nReturn trap:    NACL MUST allow ephemeral ports 1024-65535 for return traffic!\nDebug tool:     VPC Flow Logs (ACCEPT vs REJECT) + Reachability Analyzer\nEOF\ncat /tmp/pg-p5/sg-vs-nacl.txt",
      "flagBreakdown": [
        [
          "1024-65535",
          "Ephemeral return port range required on stateless NACLs."
        ],
        [
          "VPC Flow Logs",
          "Records REJECT entries immediately confirming SG/NACL drops."
        ]
      ],
      "checks": [
        {
          "label": "Explains Stateful SG, Stateless NACL & 1024-65535",
          "cmd": "grep -qi 'STATEFUL' /tmp/pg-p5/sg-vs-nacl.txt && grep -qi 'STATELESS' /tmp/pg-p5/sg-vs-nacl.txt && grep -q '1024-65535' /tmp/pg-p5/sg-vs-nacl.txt",
          "simMatch": [
            "1024-65535",
            "STATELESS"
          ]
        }
      ],
      "concept": {
        "architecture": "Internet -> IGW -> [Subnet NACL (stateless, check 1024-65535!)] -> [ENI SG (stateful)] -> EC2",
        "underTheHood": "Security Groups can reference OTHER Security Group IDs (sg-app -> sg-db:5432), avoiding brittle IP allowlists during autoscaling!",
        "multiCloud": "AWS SG ≈ Azure NSG (both stateful!). AWS has stateless NACLs; Azure doesn't.",
        "secCostTraps": "Use Reachability Analyzer to trace silent route/NACL/SG drops in 10 seconds instead of blind ssh guessing!",
        "interviewPitch": "\"Security Groups are stateful at the ENI level with allow-only rules, whereas NACLs are stateless at the subnet boundary with numbered Allow/Deny rules — so return traffic requires ephemeral ports 1024-65535. I verify drops using VPC Flow Logs and Reachability Analyzer.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws04",
      "section": "w17",
      "code": "AWS-504",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "aws",
      "title": "VPC Peering vs Transit Gateway + NAT Gateway FinOps",
      "ticketSeverity": "ARCH · VPC",
      "scenario": "Mesh-peering 10 VPCs created 45 peering connections! Verify the mesh formula N*(N-1)/2 in Python and calculate NAT Gateway cross-AZ savings using S3 Gateway Endpoints.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Write /tmp/pg-p5/tgw-math.py calculating full-mesh VPC peerings for N=10 VPCs using N*(N-1)//2 (= 45) vs Transit Gateway (10 attachments) plus monthly NAT Gateway savings using a free S3 Gateway Endpoint ($0.045/GB).",
        "Step 3: Print the EXACT string 'mesh_peerings=45' and run 'python3 /tmp/pg-p5/tgw-math.py', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/tgw-math.py && echo 'READY: Calculate VPC mesh vs TGW scaling.'",
      "resetCmd": "rm -f /tmp/pg-p5/tgw-math.py && echo 'RESET: Removed tgw-math.py'",
      "starterCmd": "# Full mesh = N * (N - 1) / 2! TGW = N attachments (transitive!)",
      "hints": [
        "Goal: Running 'python3 /tmp/pg-p5/tgw-math.py' must exit 0 and print 'mesh_peerings=45'.",
        "cat >/tmp/pg-p5/tgw-math.py <<'PY'\nn = 10\nprint(f'mesh_peerings={n*(n-1)//2} vs tgw_attachments={n}')\nPY",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/tgw-math.py <<'PY'\nn = 10\nmesh = n * (n - 1) // 2\nprint(f\"VPCs={n} mesh_peerings={mesh} vs tgw_attachments={n}\")\n# NAT GW FinOps: 10 TB/mo S3 traffic via NAT = $450/mo vs Gateway Endpoint = $0!\ngb = 10_000\nprint(f\"S3 via NAT=${gb*0.045:.2f}/mo vs Gateway Endpoint=$0.00/mo\")\nPY\npython3 /tmp/pg-p5/tgw-math.py"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/tgw-math.py <<'PY'\nn = 10\nmesh = n * (n - 1) // 2\nprint(f\"VPCs={n} mesh_peerings={mesh} vs tgw_attachments={n}\")\n# NAT GW FinOps: 10 TB/mo S3 traffic via NAT = $450/mo vs Gateway Endpoint = $0!\ngb = 10_000\nprint(f\"S3 via NAT=${gb*0.045:.2f}/mo vs Gateway Endpoint=$0.00/mo\")\nPY\npython3 /tmp/pg-p5/tgw-math.py",
      "flagBreakdown": [
        [
          "Transit Gateway",
          "Transitive hub router connecting hundreds of VPCs + VPN/Direct Connect."
        ],
        [
          "Gateway vs Interface Endpoint",
          "S3/DynamoDB Gateway Endpoints are $0! Interface Endpoints (PrivateLink) bill ~$7.20/mo/AZ."
        ]
      ],
      "checks": [
        {
          "label": "Calculates mesh_peerings=45 & S3 savings",
          "cmd": "python3 /tmp/pg-p5/tgw-math.py | grep -q 'mesh_peerings=45'",
          "simMatch": [
            "mesh_peerings=45",
            "tgw"
          ]
        }
      ],
      "concept": {
        "architecture": "10 VPCs Mesh = 45 non-transitive peerings | 10 VPCs Transit GW = 10 transitive attachments!",
        "underTheHood": "Deploy 1 NAT Gateway PER AZ in production so an AZ outage doesn't take out outbound egress for healthy AZs!",
        "multiCloud": "AWS TGW ↔ Azure Virtual WAN / Hub-Spoke AzFW.",
        "secCostTraps": "Top surprise AWS bill item: NAT Gateway data processing ($0.045/GB)! Always deploy free S3/DynamoDB Gateway Endpoints.",
        "interviewPitch": "\"Full-mesh VPC peering grows quadratically (N(N-1)/2 = 45 links for 10 VPCs) and isn't transitive, so at scale I switch to Transit Gateway. I deploy one NAT Gateway per AZ for HA and add free S3/DynamoDB Gateway Endpoints to eliminate $0.045/GB NAT processing charges.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws05",
      "section": "w18",
      "code": "AWS-505",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "aws",
      "title": "Project AWS-3: ALB vs NLB, ASG & SQS Dead-Letter Queue",
      "ticketSeverity": "ARCH · HA",
      "scenario": "Spiky flash-sale traffic dropped synchronous API requests! Document the decoupled architecture in /tmp/pg-p5/alb-sqs.txt combining ALB (L7), NLB (L4 static IP), ASG, and SQS + DLQ (redrive policy).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create /tmp/pg-p5/alb-sqs.txt summarizing HA load balancing & async queue decoupling.",
        "Step 3: Include exact labeled lines for 'ALB:' (L7 HTTP/path routing), 'NLB:' (L4 ultra-low latency static IP), and 'DLQ:' (Dead-Letter Queue isolating poison messages after maxReceiveCount).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/alb-sqs.txt && echo 'READY: Build HA + async decoupling brief.'",
      "resetCmd": "rm -f /tmp/pg-p5/alb-sqs.txt && echo 'RESET: Removed alb-sqs.txt'",
      "starterCmd": "# Remember: SNS (1-to-many pub/sub) -> multiple SQS queues (fan-out buffering!)",
      "hints": [
        "Goal: /tmp/pg-p5/alb-sqs.txt must contain exact substrings 'ALB:', 'NLB:', and 'DLQ:'.",
        "cat >/tmp/pg-p5/alb-sqs.txt <<'EOF'\nALB: Layer-7 HTTP/HTTPS host/path routing + WAF\nNLB: Layer-4 TCP/UDP ultra-low latency + static IP\nDLQ: Dead-Letter Queue catches poison SQS messages after maxReceiveCount\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/alb-sqs.txt <<'EOF'\nALB: L7 HTTP/S, path/host routing, WAF, sticky sessions\nNLB: L4 TCP/UDP, ultra-low latency, static Elastic IP per AZ\nSQS Standard: At-least-once, unlimited TPS (idempotent consumers!)\nSQS FIFO: Exact ordering + deduplication (.fifo)\nDLQ: Move poison messages after maxReceiveCount=3 (alert on DLQ depth > 0!)\nSNS+SQS Fan-out: 1 event -> Email + Billing Queue + Analytics Queue\nEOF\ncat /tmp/pg-p5/alb-sqs.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/alb-sqs.txt <<'EOF'\nALB: L7 HTTP/S, path/host routing, WAF, sticky sessions\nNLB: L4 TCP/UDP, ultra-low latency, static Elastic IP per AZ\nSQS Standard: At-least-once, unlimited TPS (idempotent consumers!)\nSQS FIFO: Exact ordering + deduplication (.fifo)\nDLQ: Move poison messages after maxReceiveCount=3 (alert on DLQ depth > 0!)\nSNS+SQS Fan-out: 1 event -> Email + Billing Queue + Analytics Queue\nEOF\ncat /tmp/pg-p5/alb-sqs.txt",
      "flagBreakdown": [
        [
          "maxReceiveCount=3",
          "Prevents bad messages from infinitely looping & burning consumer CPU."
        ],
        [
          "Visibility Timeout",
          "Hides in-flight message from other workers while processing (set >= 6x avg job time!)."
        ]
      ],
      "checks": [
        {
          "label": "Covers ALB, NLB, SQS FIFO & DLQ",
          "cmd": "grep -q 'ALB:' /tmp/pg-p5/alb-sqs.txt && grep -q 'NLB:' /tmp/pg-p5/alb-sqs.txt && grep -q 'DLQ:' /tmp/pg-p5/alb-sqs.txt",
          "simMatch": [
            "DLQ",
            "SQS"
          ]
        }
      ],
      "concept": {
        "architecture": "Client -> ALB -> API -> SNS (Fan-out) -> [SQS Order] -> Workers (ASG) | Poison msgs -> DLQ (Alarm!)",
        "underTheHood": "With SQS Standard at-least-once delivery, consumers MUST be idempotent (dedup by order_id!).",
        "multiCloud": "ALB/NLB ↔ Azure AppGW/LB. SNS/SQS ↔ Azure Service Bus Topics/Queues.",
        "secCostTraps": "Use Long Polling (WaitTimeSeconds=20) on SQS to slash empty ReceiveMessage API costs by >90%!",
        "interviewPitch": "\"I decouple bursty services with SNS fan-out into SQS queues, make consumers idempotent for Standard at-least-once delivery, enable Long Polling to cut API costs, and attach a DLQ with maxReceiveCount and CloudWatch alarms on queue depth.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws06",
      "section": "w18",
      "code": "AWS-506",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "aws",
      "title": "Route 53 Routing Policies & ALIAS vs CNAME Apex Trap",
      "ticketSeverity": "OPS · DNS",
      "scenario": "A developer tried creating a CNAME on root domain example.com and DNS broke! Document why ALIAS beats CNAME at zone apex plus all 6 Route 53 routing policies.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create /tmp/pg-p5/r53-policies.txt explaining why zone apex (example.com) requires Route 53 'ALIAS' (not CNAME) and comparing 'Failover' (active-passive DR) vs 'Weighted' (canary % splits) vs Latency routing.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/r53-policies.txt && echo 'READY: Build Route 53 guide.'",
      "resetCmd": "rm -f /tmp/pg-p5/r53-policies.txt && echo 'RESET: Removed r53-policies.txt'",
      "starterCmd": "# Remember: DNS RFC forbids CNAME on apex (example.com) — use Route 53 ALIAS (free!).",
      "hints": [
        "Goal: /tmp/pg-p5/r53-policies.txt must contain 'ALIAS', 'Failover', and 'Weighted'.",
        "cat >/tmp/pg-p5/r53-policies.txt <<'EOF'\nALIAS: Free Route 53 apex record (example.com -> ALB/CloudFront); CNAME forbidden at zone apex.\nFailover: Active-Passive DR health-checked switchover.\nWeighted: Canary traffic splits (e.g., 90/10).\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/r53-policies.txt <<'EOF'\nALIAS vs CNAME: ALIAS works at zone apex (example.com), auto-tracks AWS LB/CF IP changes, FREE queries!\nPolicies: Simple | Weighted (canary 90/10) | Latency | Failover (active/passive + health check) | Geolocation (compliance) | Multivalue\nEOF\ncat /tmp/pg-p5/r53-policies.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/r53-policies.txt <<'EOF'\nALIAS vs CNAME: ALIAS works at zone apex (example.com), auto-tracks AWS LB/CF IP changes, FREE queries!\nPolicies: Simple | Weighted (canary 90/10) | Latency | Failover (active/passive + health check) | Geolocation (compliance) | Multivalue\nEOF\ncat /tmp/pg-p5/r53-policies.txt",
      "flagBreakdown": [
        [
          "Weighted 90/10",
          "Gradual DNS canary split across regions or ALB endpoints."
        ],
        [
          "Failover + Health Check",
          "Auto-switches primary -> secondary on 3 consecutive check failures."
        ]
      ],
      "checks": [
        {
          "label": "Explains ALIAS apex rule & routing policies",
          "cmd": "grep -qi 'ALIAS' /tmp/pg-p5/r53-policies.txt && grep -qi 'Failover' /tmp/pg-p5/r53-policies.txt && grep -qi 'Weighted' /tmp/pg-p5/r53-policies.txt",
          "simMatch": [
            "ALIAS",
            "Failover"
          ]
        }
      ],
      "concept": {
        "architecture": "example.com (Apex) --ALIAS (free)--> CloudFront / ALB -> Multi-AZ Targets",
        "underTheHood": "Keep TTL short (60s) before planned DNS cutovers, then raise back (300-3600s) for lower query cost & latency.",
        "multiCloud": "Route 53 ↔ Azure DNS + Traffic Manager.",
        "secCostTraps": "Use DNSSEC + CAA records to restrict which CAs may issue certs for your domain!",
        "interviewPitch": "\"At the zone apex RFC rules forbid CNAME records, so I use Route 53 ALIAS records pointing directly to ALB or CloudFront — free of query fees and auto-tracking IP changes. Before cutovers I lower TTL ahead of time for fast rollback.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws07",
      "section": "w20",
      "code": "DB-507",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "dbops",
      "title": "RDS Multi-AZ (HA) vs Read Replicas (Scale) & Connection Storms",
      "ticketSeverity": "SEV-1 · DB",
      "scenario": "500 Lambda functions just hit 'FATAL: too many connections' on RDS Postgres! Document the exact fix in /tmp/pg-p5/rds-sre.txt: RDS Multi-AZ vs Read Replicas, RDS Proxy pooling, and zero-downtime Expand-and-Contract schema migrations.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create /tmp/pg-p5/rds-sre.txt covering RDS Multi-AZ ('SYNCHRONOUS' replication for HA failover), Read Replicas (async read scaling), 'RDS Proxy' (connection pooling for Lambda/K8s bursts), and 'Expand-and-Contract' zero-downtime schema migrations.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/rds-sre.txt && echo 'READY: Build RDS SRE playbook.'",
      "resetCmd": "rm -f /tmp/pg-p5/rds-sre.txt && echo 'RESET: Removed rds-sre.txt'",
      "starterCmd": "# Remember: Multi-AZ = SYNC standby (HA, no read scaling!). Read Replica = ASYNC (scale reads!).",
      "hints": [
        "Goal: /tmp/pg-p5/rds-sre.txt must contain 'SYNCHRONOUS', 'RDS Proxy', and 'Expand-and-Contract'.",
        "cat >/tmp/pg-p5/rds-sre.txt <<'EOF'\nMulti-AZ: SYNCHRONOUS standby replication for HA (~60s failover).\nRead Replicas: Async replication for read scaling.\nRDS Proxy: Pools connections to stop max_connections storms.\nMigrations: Use Expand-and-Contract for zero-downtime schema changes.\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/rds-sre.txt <<'EOF'\nMulti-AZ:     SYNCHRONOUS standby in AZ-2 (HA failover ~60-120s, automatic DNS flip, NOT for reads!)\nRead Replica: ASYNCHRONOUS copy (scales read queries, disaster promotion possible, slight lag!)\nRDS Proxy:    Pools/multiplexes Lambda & K8s connections -> prevents 'too many connections'!\nMigrations:   Expand-and-Contract (1. Add nullable col -> 2. Dual-write -> 3. Backfill -> 4. Switch -> 5. Drop old!)\nEOF\ncat /tmp/pg-p5/rds-sre.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/rds-sre.txt <<'EOF'\nMulti-AZ:     SYNCHRONOUS standby in AZ-2 (HA failover ~60-120s, automatic DNS flip, NOT for reads!)\nRead Replica: ASYNCHRONOUS copy (scales read queries, disaster promotion possible, slight lag!)\nRDS Proxy:    Pools/multiplexes Lambda & K8s connections -> prevents 'too many connections'!\nMigrations:   Expand-and-Contract (1. Add nullable col -> 2. Dual-write -> 3. Backfill -> 4. Switch -> 5. Drop old!)\nEOF\ncat /tmp/pg-p5/rds-sre.txt",
      "flagBreakdown": [
        [
          "Multi-AZ vs Replica",
          "Never confuse them — HA durability vs read horizontal scaling!"
        ],
        [
          "Expand-and-Contract",
          "Zero-downtime DDL pattern preventing table locks & broken rolling deploys."
        ]
      ],
      "checks": [
        {
          "label": "Covers Multi-AZ, Read Replica, RDS Proxy & Expand-and-Contract",
          "cmd": "grep -qi 'SYNCHRONOUS' /tmp/pg-p5/rds-sre.txt && grep -qi 'RDS Proxy' /tmp/pg-p5/rds-sre.txt && grep -qi 'Expand-and-Contract' /tmp/pg-p5/rds-sre.txt",
          "simMatch": [
            "RDS Proxy",
            "Expand-and-Contract"
          ]
        }
      ],
      "concept": {
        "architecture": "500 Lambdas/Pods -> [RDS Proxy (Pool)] -> [RDS Primary (AZ-a)] ==SYNC==> [Standby (AZ-b)]  |  --ASYNC--> [Read Replica]",
        "underTheHood": "On Postgres, `ALTER TABLE ... ADD COLUMN x NOT NULL DEFAULT ...` on old versions or creating indexes without `CONCURRENTLY` locks writes and causes instant outage!",
        "multiCloud": "AWS RDS Proxy ↔ PgBouncer on AKS/Azure Flexible Server Postgres.",
        "secCostTraps": "Always connect via RDS Endpoint FQDN (never IP!) so Multi-AZ DNS failover works automatically.",
        "interviewPitch": "\"Multi-AZ gives synchronous HA failover without read scaling, while Read Replicas scale reads asynchronously. For serverless or large K8s fleets I front Postgres with RDS Proxy or PgBouncer, and ship schema changes via Expand-and-Contract with CONCURRENTLY indexes.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws08",
      "section": "w20",
      "code": "DB-508",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "dbops",
      "title": "PostgreSQL Slow Query & Backup Restore Drill Checklist",
      "ticketSeverity": "OPS · DB",
      "scenario": "A checkout query slowed from 8 ms to 4,200 ms after a table hit 50M rows! Record the exact EXPLAIN ANALYZE + pg_restore verification runbook.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create /tmp/pg-p5/pg-triage.sql with real PostgreSQL triage queries.",
        "Step 3: Include BOTH 'EXPLAIN (ANALYZE, BUFFERS)' (exact syntax!) to inspect query plans AND a query against 'pg_stat_activity' to spot long-running/blocked queries.",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/pg-triage.sql && echo 'READY: Build Postgres slow-query triage SQL.'",
      "resetCmd": "rm -f /tmp/pg-p5/pg-triage.sql && echo 'RESET: Removed pg-triage.sql'",
      "starterCmd": "# Remember: Look for 'Seq Scan' on millions of rows -> missing index!",
      "hints": [
        "Goal: /tmp/pg-p5/pg-triage.sql must contain 'EXPLAIN (ANALYZE, BUFFERS)' and 'pg_stat_activity'.",
        "cat >/tmp/pg-p5/pg-triage.sql <<'EOF'\nSELECT pid, now() - query_start AS duration, state, query FROM pg_stat_activity WHERE state != 'idle' ORDER BY duration DESC;\nEXPLAIN (ANALYZE, BUFFERS) SELECT * FROM orders WHERE customer_id = 42;\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/pg-triage.sql <<'EOF'\n-- 1. Plan & real buffer hits (wrap writes in BEGIN; ... ROLLBACK;!)\nEXPLAIN (ANALYZE, BUFFERS) SELECT * FROM orders WHERE user_id = 42;\n-- 2. Find slow/blocked queries right now\nSELECT pid, state, now() - query_start AS duration, query\nFROM pg_stat_activity\nWHERE state <> 'idle'\nORDER BY duration DESC LIMIT 10;\n-- 3. Add index safely without locking writes\n-- CREATE INDEX CONCURRENTLY idx_orders_user ON orders(user_id);\nEOF\ncat /tmp/pg-p5/pg-triage.sql"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/pg-triage.sql <<'EOF'\n-- 1. Plan & real buffer hits (wrap writes in BEGIN; ... ROLLBACK;!)\nEXPLAIN (ANALYZE, BUFFERS) SELECT * FROM orders WHERE user_id = 42;\n-- 2. Find slow/blocked queries right now\nSELECT pid, state, now() - query_start AS duration, query\nFROM pg_stat_activity\nWHERE state <> 'idle'\nORDER BY duration DESC LIMIT 10;\n-- 3. Add index safely without locking writes\n-- CREATE INDEX CONCURRENTLY idx_orders_user ON orders(user_id);\nEOF\ncat /tmp/pg-p5/pg-triage.sql",
      "flagBreakdown": [
        [
          "EXPLAIN (ANALYZE, BUFFERS)",
          "Executes query and shows exact rows, time & shared cache vs disk reads."
        ],
        [
          "CREATE INDEX CONCURRENTLY",
          "Builds index online without blocking live INSERT/UPDATE!"
        ]
      ],
      "checks": [
        {
          "label": "Includes EXPLAIN (ANALYZE, BUFFERS) & pg_stat_activity",
          "cmd": "grep -qi 'EXPLAIN (ANALYZE, BUFFERS)' /tmp/pg-p5/pg-triage.sql && grep -qi 'pg_stat_activity' /tmp/pg-p5/pg-triage.sql",
          "simMatch": [
            "EXPLAIN",
            "pg_stat_activity"
          ]
        }
      ],
      "concept": {
        "architecture": "Slow Alert -> pg_stat_activity (locks/long runs) -> EXPLAIN (ANALYZE, BUFFERS) -> Spot Seq Scan -> CREATE INDEX CONCURRENTLY!",
        "underTheHood": "Remember to also run `pg_restore` into an isolated staging DB quarterly to verify real RTO & backup integrity.",
        "multiCloud": "Pair with RDS Performance Insights / Azure Query Store.",
        "secCostTraps": "Every extra index speeds reads but slows writes + burns disk IOPS — drop unused indexes (`idx_scan = 0`).",
        "interviewPitch": "\"I isolate slow Postgres queries using pg_stat_activity and EXPLAIN (ANALYZE, BUFFERS) to catch sequential scans or buffer thrashing, then build indexes online with CREATE INDEX CONCURRENTLY.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws09",
      "section": "w21",
      "code": "AWS-509",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "aws",
      "title": "AWS KMS Envelope Encryption & Multi-Account SCP Guardrails",
      "ticketSeverity": "SEC · KMS",
      "scenario": "Security requires encrypting 100 GB files without sending raw bytes over the network to KMS (4 KB API limit!). Document Envelope Encryption + Organization SCP guardrail JSON.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p5).",
        "Step 2: Create /tmp/pg-p5/kms-envelope.txt explaining AWS KMS Envelope Encryption: why direct KMS Encrypt has a '4 KB' limit, how KMS generates a plaintext + encrypted Data Encryption Key ('DEK') to encrypt large payloads locally, and how AWS Organizations 'SCP' enforces encryption guardrails.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p5 && rm -f /tmp/pg-p5/kms-envelope.txt && echo 'READY: Document KMS Envelope Encryption.'",
      "resetCmd": "rm -f /tmp/pg-p5/kms-envelope.txt && echo 'RESET: Removed kms-envelope.txt'",
      "starterCmd": "# KMS Encrypt API max payload = 4 KB! Larger data uses GenerateDataKey -> local AES-256-GCM!",
      "hints": [
        "Goal: /tmp/pg-p5/kms-envelope.txt must contain '4 KB', 'DEK', and 'SCP'.",
        "cat >/tmp/pg-p5/kms-envelope.txt <<'EOF'\nKMS Direct Encrypt Limit: 4 KB.\nEnvelope Encryption: KMS GenerateDataKey issues a DEK; app encrypts GBs locally, discards plaintext DEK, stores encrypted DEK alongside data.\nSCP: Org-level Service Control Policy denies unencrypted S3/EBS creation across all member accounts.\nEOF",
        "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/kms-envelope.txt <<'EOF'\nKMS Direct Limit: 4 KB max!\nEnvelope Encryption: KMS generates DEK (plaintext + encrypted) -> Encrypt 100GB locally w/ plaintext DEK -> Wipe plaintext DEK -> Save [encrypted data + encrypted DEK].\nCMK vs AWS-Managed Key: Use Customer-Managed Key (CMK) for cross-account sharing, rotation control & strict key policies!\nSCP Guardrail: Deny leaving Org, Deny disabling CloudTrail, Deny unencrypted S3/EBS!\nEOF\ncat /tmp/pg-p5/kms-envelope.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p5\ncat >/tmp/pg-p5/kms-envelope.txt <<'EOF'\nKMS Direct Limit: 4 KB max!\nEnvelope Encryption: KMS generates DEK (plaintext + encrypted) -> Encrypt 100GB locally w/ plaintext DEK -> Wipe plaintext DEK -> Save [encrypted data + encrypted DEK].\nCMK vs AWS-Managed Key: Use Customer-Managed Key (CMK) for cross-account sharing, rotation control & strict key policies!\nSCP Guardrail: Deny leaving Org, Deny disabling CloudTrail, Deny unencrypted S3/EBS!\nEOF\ncat /tmp/pg-p5/kms-envelope.txt",
      "flagBreakdown": [
        [
          "Envelope Encryption",
          "Encrypts arbitrarily large files fast using KMS only for the tiny data key."
        ],
        [
          "CMK vs AWS-Managed",
          "CMKs allow cross-account access & custom IAM key policies."
        ]
      ],
      "checks": [
        {
          "label": "Documents 4 KB limit, DEK & SCP guardrail",
          "cmd": "grep -q '4 KB' /tmp/pg-p5/kms-envelope.txt && grep -q 'DEK' /tmp/pg-p5/kms-envelope.txt && grep -q 'SCP' /tmp/pg-p5/kms-envelope.txt",
          "simMatch": [
            "Envelope",
            "DEK"
          ]
        }
      ],
      "concept": {
        "architecture": "KMS CMK (KEK) -> GenerateDataKey -> [Plaintext DEK encrypts data locally, then wiped!] -> Store [Ciphertext + Encrypted DEK]",
        "underTheHood": "An AWS Organization SCP can NEVER grant permissions — it only caps the maximum ceiling (even for member account Root!).",
        "multiCloud": "AWS KMS ↔ Azure Key Vault Keys. AWS SCP ↔ Azure Management Group Policy.",
        "secCostTraps": "CMK costs $1/mo + API calls — enable S3 Bucket Keys to cut KMS S3 request charges by up to 99%!",
        "interviewPitch": "\"Because AWS KMS encrypts at most 4 KB directly, large workloads use envelope encryption: KMS issues a data key to encrypt locally and we store only the encrypted DEK alongside the ciphertext. Enabling S3 Bucket Keys slashes KMS request cost dramatically.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p5_aws10",
      "section": "w21",
      "code": "AWS-510",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "aws",
      "title": "Phase 5 Cleanup Sweep ($0 AWS Bill + Local Clean)",
      "ticketSeverity": "OPS · SWEEP",
      "scenario": "Wipe /tmp/pg-p5 scratch artifacts and verify zero running EC2/NAT/LB/RDS instances in your AWS sandbox before moving to Phase 6!",
      "mission": [
        "Step 1: Verify zero lingering AWS resources in any active sandbox account.",
        "Step 2: Remove the local Phase 5 scratch directory with 'rm -rf /tmp/pg-p5'.",
        "Step 3: Click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Clean /tmp/pg-p5'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/pg-p5 2>/dev/null || echo 'Clean!'",
      "hints": [
        "Goal: Remove /tmp/pg-p5 so 'test ! -e /tmp/pg-p5' passes.",
        "rm -rf /tmp/pg-p5",
        "# aws ec2 describe-nat-gateways --filter Name=state,Values=available\n# aws ec2 describe-addresses --query \"Addresses[?AssociationId==null]\"\nrm -rf /tmp/pg-p5 && echo 'P5_CLEAN_OK'"
      ],
      "solutionCmd": "# Live AWS sanity check (when logged in):\n# aws ec2 describe-nat-gateways --filter Name=state,Values=available\n# aws ec2 describe-addresses --query \"Addresses[?AssociationId==null]\"\nrm -rf /tmp/pg-p5 && echo 'P5_CLEAN_OK'",
      "flagBreakdown": [
        [
          "NAT GW check",
          "Single biggest forgotten AWS sandbox bill ($32+/mo per AZ!)."
        ],
        [
          "rm -rf /tmp/pg-p5",
          "Clears disposable local lab files."
        ]
      ],
      "checks": [
        {
          "label": "/tmp/pg-p5 removed cleanly",
          "cmd": "test ! -e /tmp/pg-p5",
          "simMatch": [
            "rm -rf",
            "pg-p5"
          ]
        }
      ],
      "concept": {
        "architecture": "P5 Complete -> All 3 Certs Ready (< June 1!) -> Next: P6 Cert Buffer!",
        "underTheHood": "Always check us-east-1 AND your primary region for leftover global/regional lab resources.",
        "multiCloud": "Set AWS Budgets ($10 alert) on day 1 of every sandbox account.",
        "secCostTraps": "Delete RDS snapshots, unattached EBS, ALBs, and NAT Gateways immediately after labs.",
        "interviewPitch": "\"I enforce nightly teardown checks on high-burn AWS resources like NAT Gateways, ALBs, RDS instances, and idle Elastic IPs across regions alongside strict budget alerts.\""
      },
      "simWidget": "none"
    }
  ]
};
