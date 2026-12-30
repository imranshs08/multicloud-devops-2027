# AWS (30+ Services) — Mastery Tracker & Resource Checklist

> **Domain:** Cloud · **Weeks:** `W16–W19, W21–W22` · **Topic Page:** [detail.html?topic=aws](../../detail.html?topic=aws) · **Last Synced:** `2026-12-30`

## Mastery Scorecard (Auto-Synced w/ Desktop App)
| Pillar | Done / Total | Status | Standard |
|--------|--------------|--------|----------|
| **🎥 Videos / Playlists** | **0 / 3** | ⬜ Pending | Auto-updates via `Sync Trackers Now` / `Commit & Push` |
| **📝 Deep Visual Notes** | **0 / 10 gates** | ⬜ Pending | Create `aws-notes.md` + `images/` per [notes-template.md](../../01-Roadmap/notes-template.md) |
| **🎤 Senior 5-YOE Q&A Bank** | **0 / 22** | ⬜ Pending | Drill cold in Desktop App `Q&A Bank` tab |
| **🛠️ Hands-On Labs** | Per Week Gate | ⬜ Pending | Zero-skip — finish & clean up every lab |

## 🎯 Watch / Skip Strategy (Verified Audit)
- **Watch:** Verified watch time: Veeramalla Zero to Hero = 25h 10m (40v, recommended primary) + Cloud with Vin VPC = 6:58. WARNING: freeCodeCamp SAA-C03 is 50h 29m — use ONLY for chapter lookup on weak services, NOT linear watching! Veeramalla AWS Zero to Hero (all DevOps days) + VPC/TGW/PrivateLink video. Use freeCodeCamp SAA-C03 ONLY as chapter reference for weak services (IAM/SCP, VPC, EC2/ASG/ELB, S3, RDS, KMS, CloudWatch, EKS).
- **Skip:** SKIP low-ROI SAA-C03 chapters: MediaConvert, WorkSpaces, AppStream, GameLift, Snowball trivia, Lex/Polly, Pinpoint.

## Resource Tracker (0 / 3 Completed)

| # | Status | Category | Duration | Resource | Date Logged |
|---|--------|----------|----------|----------|-------------|
| 1 | ⬜ Pending | Playlist · DevOps Focus | `40v (25h 10m)` | [Abhishek Veeramalla — AWS Zero to Hero](https://www.youtube.com/playlist?list=PLdpzxOOAlwvLNOxX0RfndiYSt1Le9azze) | — |
| 2 | ⬜ Pending | Deep Dive | `50h 29m` | [freeCodeCamp — AWS SAA-C03 Full Course](https://www.youtube.com/watch?v=c3Cn4xYfxJY) | — |
| 3 | ⬜ Pending | Networking | `6:58` | [Cloud with Vin — 50 VPCs: Transit Gateway, Route Tables & PrivateLink](https://www.youtube.com/watch?v=hLKYlZOK4J0) | — |

## Deep Study Notes (10-Point Gold-Standard Gate)
- Target file: `aws-notes.md` + `images/<slug>.svg` + `images/<slug>.png` *(1280px dark #0b1120 theme)*
- Follow the mandatory rubric in [01-Roadmap/notes-template.md](../../01-Roadmap/notes-template.md) (gold example: [hardware-notes.md](../../02-Foundations/01-Hardware-and-Networking/hardware-notes.md)):
  - [ ] 1. Plain-English Definition · 2. Real-World Analogy · 3. 2–5 Dark-Mode Diagrams · 4. Deep Internals & Exact Numbers · 5. 2–3 Worked Math Examples
  - [ ] 6. Runnable Code/Config/YAML/CLI · 7. Multi-Cloud & SRE Bridge · 8. Security/HA/Cost · 9. 2 Incident Playbooks · 10. 5–7 Senior 5-YOE Q&As w/ Model Answers

## Senior 5-YOE Q&A Bank Checklist (0 / 22 Mastered)
> Full model answers live in the Desktop App (**`Q&A Bank`** tab) and [detail.html?topic=aws#quiz](../../detail.html?topic=aws#quiz).

| # | Status | Question |
|---|--------|----------|
| 1 | ⬜ Pending | Why can an AdministratorAccess IAM user still get blocked in a member account? |
| 2 | ⬜ Pending | Explain IAM policy evaluation order in one minute. |
| 3 | ⬜ Pending | Identity-based vs Resource-based policy for cross-account access? |
| 4 | ⬜ Pending | Why enforce IMDSv2 on EC2? |
| 5 | ⬜ Pending | You plan an EKS node subnet as /28 (16 IPs). How many usable IPs exist? |
| 6 | ⬜ Pending | VPC Peering vs Transit Gateway — when do you migrate to TGW? |
| 7 | ⬜ Pending | NAT Gateway cost & HA trap in multi-AZ architectures? |
| 8 | ⬜ Pending | Security Groups vs NACLs in troubleshooting? |
| 9 | ⬜ Pending | ALB vs NLB vs GWLB? |
| 10 | ⬜ Pending | ALB returns HTTP 504 intermittently under load. What do you check? |
| 11 | ⬜ Pending | How does S3 achieve security with CloudFront? |
| 12 | ⬜ Pending | EBS gp3 vs gp2 vs EFS vs Instance Store? |
| 13 | ⬜ Pending | RDS Multi-AZ vs Read Replicas? |
| 14 | ⬜ Pending | Lambda burst hits RDS and exhausts max_connections. Fix? |
| 15 | ⬜ Pending | How does KMS envelope encryption work? |
| 16 | ⬜ Pending | ECS Task Execution Role vs Task Role? |
| 17 | ⬜ Pending | SQS Standard vs FIFO and why DLQs matter? |
| 18 | ⬜ Pending | SNS + SQS fan-out pattern? |
| 19 | ⬜ Pending | Route 53 Alias vs CNAME? |
| 20 | ⬜ Pending | CloudWatch doesn't show EC2 RAM or disk usage — why? |
| 21 | ⬜ Pending | How do you cut a runaway AWS bill by 30–50% fast? |
| 22 | ⬜ Pending | CloudTrail Management vs Data Events? |

## Zero-Skip Next Steps
1. Watch the targeted resources above (check them off in the Desktop App so auto-sync flips rows to `✅ Done`).
2. Write `aws-notes.md` passing all 10 rubric gates (with custom `images/` diagrams).
3. Complete all labs/exit gates, master all 22 Q&As cold, then check off **AWS (30+ Services)** in [syllabus-tracker.md](../../01-Roadmap/syllabus-tracker.md).
