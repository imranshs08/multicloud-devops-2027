# Architecture Decision Records — AZ-3 (Secure Hub-Spoke VNet, Global Peering & NSGs)

## ADR-01: Hub-and-Spoke Topology with UDR Next-Hop vs. Full-Mesh VNet Peering
- **Status:** Accepted
- **Context:** Azure VNet peering is strictly **non-transitive**. If `Spoke-App` peers with `Hub` and `Hub` peers with `Spoke-DR`, packets from `10.31.0.0/16` to `10.32.0.0/16` drop unless either (a) every spoke peers directly with every other spoke ($N(N-1)/2$ full mesh), or (b) User-Defined Routes (UDRs) forward inter-spoke traffic to a central NVA/Firewall next-hop in the Hub with `allow_forwarded_traffic = true`.
- **Decision:** Implement Hub-and-Spoke (`Hub 10.30.0.0/16`, `Spoke-App 10.31.0.0/16`, `Spoke-DR 10.32.0.0/16`) with bi-directional peerings (`allow_forwarded_traffic = true`) and reciprocal UDRs (`rt-spoke-app` → `10.32.0.0/16` via `10.30.1.4`; `rt-spoke-dr` → `10.31.0.0/16` via `10.30.1.4`).
- **Consequences:** Scales linearly ($O(N)$ peerings instead of $O(N^2)$), centralizes L4/L7 inspection and audit logging in `snet-nva-inspection`, and guarantees symmetric routing when both spokes carry reciprocal UDRs. Requires disabling BGP route propagation (`bgp_route_propagation_enabled = false`) where forced hub inspection is mandated.

## ADR-02: Bi-Directional Global VNet Peering vs. VNet-to-VNet VPN Gateway
- **Status:** Accepted
- **Context:** Connecting `eastus` (primary) to `westus2` (DR) can use either Global VNet Peering or two Virtual Network Gateways with an IPsec S2S tunnel.
- **Decision:** Use **Global VNet Peering** between `vnet-hub-eastus` and `vnet-spoke-dr-westus2`.
- **Consequences:** Traffic stays 100% on Microsoft's private optical backbone with line-rate throughput (limited only by VM NIC bandwidth, not VPN Gateway SKU caps of 650 Mbps–10 Gbps), minimal latency overhead, zero gateway idle billing (`~$140–$360/month` saved per region), and pay-per-GB transfer (`~$0.035/GB` intra-continental). Trade-off: Global Peering does not add an extra IPsec layer on top of Azure MACsec backbone encryption, so application-layer TLS 1.3 / mTLS remains mandatory.

## ADR-03: Application Security Groups (ASGs) + Explicit DenyAllInbound (4096) vs. Static IP Rules
- **Status:** Accepted
- **Context:** Hardcoding private IP addresses in NSG rules breaks during VMSS autoscale, instance replacement, and rolling upgrades, and invites misconfigured allow-all rules.
- **Decision:** Define logical Application Security Groups (`asg-hub-ops`, `asg-web`, `asg-app`, `asg-data`) alongside subnet-level NSGs enforcing tier-to-tier micro-segmentation (`asg-web -> asg-app:8080`, `asg-app -> asg-data:5432`) and an explicit **`DenyAllInbound`** rule at priority `4096` overriding Azure's default `AllowVnetInBound` (`65000`). Zero rules permit inbound SSH (`22`) or RDP (`3389`) from `*` or `Internet`.
- **Consequences:** Prevents lateral movement (a compromised web host cannot reach `snet-data:5432` even inside the same VNet!). Trade-off: ASGs cannot span across different VNets/regions, so cross-VNet DR rules cleanly reference exact immutable spoke subnet CIDRs (`10.31.2.0/24`, `10.31.3.0/24`).

## ADR-04: Zero Public IPs + FinOps-Safe Optional NAT Gateway & NVA Modeling
- **Status:** Accepted
- **Context:** Azure Firewall Standard costs `~$912/month` (`$1.25/hr`), Azure Bastion costs `~$140/month`, and Azure NAT Gateway costs `~$32/month` (`$0.045/hr`) — leaving them deployed in a personal study subscription creates surprise bills.
- **Decision:** Provision the complete production-ready network skeleton (`VNets`, `Subnets` including exact `/26` `AzureBastionSubnet`, `NSGs`, `ASGs`, `Global Peering`, `UDRs`, `Private DNS`, `Log Analytics`, `Activity Alerts`) at **near-`$0/month`**, model the hub inspection appliance cleanly via `var.nva_next_hop_ip = "10.30.1.4"` (with `var.enable_forced_tunneling = false` default so lab hosts don't blackhole without a live firewall), and gate `azurerm_nat_gateway` via `var.enable_nat_gateway` (default `true` for realistic outbound SNAT architecture, toggleable to `false` for `$0` static lab tests).
- **Consequences:** Delivers authentic enterprise Hub-Spoke architecture and 100% `terraform test` coverage while keeping ephemeral live demo spend under `$0.25`.
