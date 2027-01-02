# Architecture Decision Records (ADR) — AZ-2

> Engineering rationale and trade-offs for our Zone-Redundant High-Availability VMSS + Standard Load Balancer + NAT Gateway architecture.

---

## ADR-001: Zone-Redundant Standard Load Balancer vs. Basic LB / Application Gateway

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** The workload requires multi-zone high availability across Availability Zones 1, 2, and 3, native Azure Monitor metric visibility (`DipAvailability` / `VipAvailability`), and secure-by-default networking. Azure retired Basic Load Balancer on September 30, 2025 (zero SLA, no Availability Zones, open by default).
- **Decision:** Deploy a **Standard SKU Public Load Balancer** paired with a **Zone-Redundant Static Standard Public IP** (`zones = ["1", "2", "3"]`), delivering a **99.99% SLA** at L4 with microsecond pass-through latency and built-in multi-dimensional metrics.
- **Alternatives Considered:**
  1. *Basic Load Balancer (Rejected):* Retired/deprecated, no Availability Zones, no SLA, no NSG-enforced secure-by-default posture.
  2. *Azure Application Gateway v2 + WAF (Deferred to L7/TLS workloads):* Adds L7 path routing, TLS termination, and WAF, but costs `~$0.25–$0.45/hr` (`~$180–$320/mo` minimum) vs. `~$0.025/hr` for Standard LB. For an L4 VMSS HA blueprint, Standard LB minimizes lab cost while matching AZ-104 exam objectives.
- **Consequences:**
  - *Positive:* Survives entire Availability Zone outages, provides per-backend health visibility (`DipAvailability`), and costs pennies per hour for lab runs.
  - *Trade-off / Risk:* Standard LB operates at L4 (no TLS offload or URL-path routing); production public HTTPS apps place Front Door or App Gateway in front of it.

---

## ADR-002: Azure NAT Gateway vs. Load Balancer Outbound Rules

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Azure is deprecating legacy Default Outbound Access for new VNets, and sharing SNAT ports through Load Balancer Outbound Rules allocates small fixed port blocks per VM instance (commonly 1,024 ports), causing intermittent outbound timeouts (SNAT port exhaustion) under bursty egress or scale-out events.
- **Decision:** Attach a dedicated **Azure NAT Gateway** with a Standard Static Public IP directly to `snet-app` (`10.20.1.0/24`) and set `disable_outbound_snat = true` on the Load Balancer rule. NAT Gateway dynamically allocates up to **64,512 SNAT ports per Public IP** on demand across all VMSS instances.
- **Alternatives Considered:**
  1. *Load Balancer Outbound Rules (Rejected):* Static per-instance SNAT allocation causes port starvation during VMSS scale-out and couples ingress and egress lifecycle.
  2. *Public IPs per VMSS instance (Rejected):* Exposes every VM directly to internet scanning and violates zero-public-IP security baselines.
- **Consequences:**
  - *Positive:* Deterministic static egress IP, zero SNAT port exhaustion during cloud-init `apt` pulls or API bursts, and full compliance with Azure's modern outbound model.
  - *Trade-off / Risk:* NAT Gateway bills `~$0.045/hr` (`~$32.85/mo` if left running continuously); mitigated by mandatory teardown via `demo/destroy.sh` immediately after lab verification.

---

## ADR-003: VMSS Uniform Orchestration + Rolling Upgrades + Automatic Instance Repairs

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** VMSS supports **Uniform** orchestration (homogeneous stateless web tier managed as a single scale-set resource with native `rolling_upgrade_policy`) and **Flexible** orchestration (heterogeneous VMs with individual NICs and mix of Spot/On-Demand). For a stateless Nginx tier demonstrating Rolling Upgrades, `zone_balance = true`, and `automatic_instance_repair`, we need clean, deterministic, single-resource lifecycle management in Terraform.
- **Decision:** Use `azurerm_linux_virtual_machine_scale_set` (Uniform mode) with `zones = ["1", "2", "3"]`, `zone_balance = true`, `upgrade_mode = "Rolling"` (`max_batch_instance_percent = 20`, `pause_time_between_batches = "PT30S"`, `cross_zone_upgrades_enabled = true`), `automatic_instance_repair` (`grace_period = "PT10M"`), and `ApplicationHealthLinux` probing `/healthz`.
- **Alternatives Considered:**
  1. *Manual Upgrade Mode (Rejected):* Requires manual operator intervention per instance during OS/image updates and slows security patching.
  2. *Flexible Orchestration (Noted for heterogeneous/Spot workloads):* Superior when mixing VM SKUs or >1,000 instances, but Uniform directly integrates `rolling_upgrade_policy` + `zone_balance` cleanly for stateless web tiers.
- **Consequences:**
  - *Positive:* Zero-downtime updates keeping `>= 80%` capacity healthy, automatic replacement of unhealthy instances within 10 minutes, and strict zone balancing across Zones 1–3.
  - *Trade-off / Risk:* Rolling upgrades require a valid health signal (`health_probe_id` or `ApplicationHealthLinux`); misconfigured `/healthz` will halt upgrades to protect availability.

---

## ADR-004: Zero Public IPs on VMSS Instances & IMDS-Backed Nginx `/healthz` Design

- **Status:** Accepted
- **Date:** `2027-01-02`
- **Context:** Assigning public IPs to individual VMSS instances creates direct SSH brute-force surfaces and lets clients bypass the Load Balancer. Meanwhile, proving multi-zone load balancing in live demos requires each instance to identify its hostname and Availability Zone dynamically.
- **Decision:** Omit `public_ip_address` from VMSS NIC `ip_configuration`, disable password auth (`disable_password_authentication = true`), explicitly deny inbound TCP/22 in the subnet NSG, and bootstrap Nginx via `cloud-init.yaml` so:
  - `/healthz` returns lightweight HTTP `200 OK` (`ok`) with zero external dependencies (for fast 5s LB and ApplicationHealth probes).
  - `/` renders the VM hostname and live Azure Availability Zone fetched once at boot from Azure IMDS (`http://169.254.169.254/metadata/instance/compute`).
- **Alternatives Considered:**
  1. *Allowing SSH over Public IPs (Rejected):* Violates CIS Azure benchmarks and triggers Trivy `CRITICAL` NSG findings.
- **Consequences:**
  - *Positive:* Zero direct internet exposure on compute nodes, instant visual proof of multi-zone distribution via `curl`, and fast/reliable health probing.
  - *Trade-off / Risk:* Administrative shell access requires Azure Bastion, Serial Console, or `az vmss run-command invoke` (no direct SSH).
