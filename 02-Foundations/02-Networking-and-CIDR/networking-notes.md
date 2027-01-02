# Networking & CIDR — Deep SRE Field Manual & Visual Guide

> **Week:** W01 (`Dec 28, 2026 – Jan 03, 2027`) · **Domain:** Foundations / Cloud Networking, IPv4/IPv6, TCP/IP, DNS, TLS & HTTP  
> **Progress:** **16 / 17 resources watched** *(only NetworkChuck Subnetting Playlist remaining; full N10-009 playlist skipped · 10/10 Gold-Standard Quality Gates verified!)*  
> **Purpose:** Complete, interview-ready deep reference covering **Definitions, Real-World Analogies, 5 Dark-Mode Diagrams, Binary/CIDR/IPv6/MTU Math, Runnable Python & Bash CLI Drills, AWS/Azure/K8s/OpenShift Bridges, 2 Incident Playbooks & 10 Senior 5-YOE Model Answers**.

---

## Table of Contents
1. [OSI Model, TCP/IP Stack, Devices & Core Ports](#1-osi-model-tcpip-stack-devices--core-ports)
2. [IPv4, CIDR Subnetting & AWS/Azure 5-Reserved-IP Math](#2-ipv4-cidr-subnetting--awsazure-5-reserved-ip-math)
3. [L2 VLANs (802.1Q), ARP & MTU / Path MTU Black Holes](#3-l2-vlans-8021q-arp--mtu--path-mtu-black-holes)
4. [L3 Routing, Longest-Prefix Match, NAT / SNAT / DNAT / PAT](#4-l3-routing-longest-prefix-match-nat--snat--dnat--pat)
5. [L4 TCP vs UDP, 3-Way Handshake, `TIME_WAIT` & Keep-Alive](#5-l4-tcp-vs-udp-3-way-handshake-time_wait--keep-alive)
6. [Core Cloud Services: DHCP (DORA), DNS & NTP Time Sync](#6-core-cloud-services-dhcp-dora-dns--ntp-time-sync)
7. [HTTP/1.1 vs HTTP/2 vs HTTP/3 (QUIC), Status Codes & CORS](#7-http11-vs-http2-vs-http3-quic-status-codes--cors)
8. [TLS 1.3 Handshake, mTLS & Zero-Trust Microservices](#8-tls-13-handshake-mtls--zero-trust-microservices)
9. [End-to-End Walkthrough: `curl https://api.example.com`](#9-end-to-end-walkthrough-curl-httpsapiexamplecom)
10. [Multi-Cloud & Kubernetes Networking Bridge](#10-multi-cloud--kubernetes-networking-bridge)
11. [Security, HA & Cost / FinOps Notes](#11-security-ha--cost--finops-notes)
12. [2 Real-World Production Incident Playbooks](#12-real-world-production-incident-playbooks)
13. [Core CLI Diagnostic Command Reference](#13-core-cli-diagnostic-command-reference)
14. [Senior 5-YOE Interview Questions & Model Answers](#14-senior-5-yoe-interview-questions--model-answers)

---

## 1. OSI Model, TCP/IP Stack, Devices & Core Ports

- **Target Resources:** [Messer #02 — OSI Model (1.1)](https://www.youtube.com/watch?v=AYgXr1dynKU) · [Messer #03 — Networking Devices (1.2)](https://www.youtube.com/watch?v=iqjj4ZSPV08) · [Messer #08 — Common Ports (1.4)](https://www.youtube.com/watch?v=jX1pobYmZdE)

### Definition
The **OSI (Open Systems Interconnection) 7-layer model** is the conceptual blueprint explaining how application data is packaged (**encapsulated**) down from **L7 Application** to electrical/light bits at **L1 Physical**, transmitted across a network, and unpacked (**decapsulated**) at the receiver. The real internet implements the compact 4-layer **TCP/IP model**.

### Analogy
**Nested mailing envelopes:** You write a letter (**L7 Data**), slip it into a signed receipt pouch (**L4 TCP Segment with ports**), put that inside a city-addressed shipping box (**L3 IP Packet with src/dst IPs**), attach a local mail-truck route sticker (**L2 Ethernet Frame with MAC addresses**), and load it onto the highway (**L1 Bits**). Every hop swaps ONLY the local **L2 MAC sticker** while keeping the L3 IP box intact!

![OSI Model, TCP/IP, PDU Encapsulation & Devices](images/osi-tcpip-devices-ports.png)

### Essential DevOps / Cloud Port Table (Memorize Cold!)
| Port / Proto | Service | Where It Shows Up |
|--------------|---------|-------------------|
| `22 / TCP` | **SSH / SCP / SFTP** | Linux admin, bastion, Git over SSH |
| `53 / UDP+TCP` | **DNS** | UDP for normal queries; TCP for zone transfers & responses `>512B` |
| `67, 68 / UDP` | **DHCP** | Server `67`, client `68` (DORA IP lease) |
| `80 / TCP` | **HTTP** | Plaintext web / ACME Let's Encrypt HTTP-01 challenge |
| `123 / UDP` | **NTP** | Clock sync (critical for TLS, JWT, Kerberos, Raft/etcd!) |
| `443 / TCP+UDP` | **HTTPS / HTTP/3** | TLS APIs, gRPC, OAuth/OIDC, QUIC (UDP 443) |
| `3306 / TCP` | **MySQL / MariaDB** | RDS / database SG rules |
| `5432 / TCP` | **PostgreSQL** | RDS / Aurora PG / DB Ops |
| `6379 / TCP` | **Redis** | Caching, sessions (use `6380`/TLS in prod!) |
| `6443 / TCP` | **Kubernetes API** | `kubectl`, OpenShift API (`6443`!) |
| `9090 / TCP` | **Prometheus** | Metrics scraping & UI |
| `2379–2380 / TCP` | **etcd** | K8s cluster state (`2379` client, `2380` peer Raft) |

### L4 vs L7 Load Balancing
- **L4 (`AWS NLB` / `Azure Load Balancer`):** Routes strictly by **IP + Port + TCP/UDP**. Extreme packets-per-second, ultra-low latency, static IP, **preserves client source IP**, **cannot** inspect HTTP paths, headers, or cookies.
- **L7 (`AWS ALB` / `Azure App Gateway` / `Nginx` / `Ingress`):** Terminates TCP + TLS, reads HTTP path (`/api/v2`), host (`api.example.com`), headers, cookies, JWTs. Supports WAF, sticky sessions, gRPC, and canary weights.

---

## 2. IPv4, CIDR Subnetting & AWS/Azure 5-Reserved-IP Math

- **Target Resources:** [Messer #26 — Seven Second Subnetting (1.7)](https://www.youtube.com/watch?v=I3LBYMXBhus) · [NetworkChuck — You Suck at Subnetting](https://www.youtube.com/playlist?list=PLIhvC56v63IKrRHh3gvZZBAGvsvOhwrRF)

### Definition
**CIDR (*Classless Inter-Domain Routing*)** writes an IPv4 network as `IP/prefix` (e.g., `10.10.4.0/22`), where the **first `prefix` bits identify the network** and the remaining **`32 − prefix` bits identify hosts**.  
- **Total IPs:** $2^{(32 - \text{prefix})}$
- **Traditional Linux / On-Prem Usable:** Total − **2** (network ID + broadcast)
- **AWS VPC / Azure VNet Usable:** Total − **5** *(network, cloud router/GW, DNS, future-reserved, broadcast!)*

### Analogy
Think of a **zip code + street house numbers**: the prefix (`/24`) is the **neighborhood name**; the remaining bits (`8` host bits) are the **house numbers** (`0–255`). AWS and Azure automatically move 5 utility buildings onto every street (mailbox, post office, power station, empty reserved lot, megaphone broadcast) before letting your VMs/Pods move in!

![CIDR Subnetting, Cloud -5 Reserved IPs & 2-AZ VPC Split](images/cidr-subnet-aws-azure.png)

### Quick-Recall CIDR Cheat Table (`/16` through `/32`)

| Prefix | Subnet Mask | Total IPs | On-Prem (`−2`) | AWS / Azure (`−5`) | Typical Cloud / K8s Use Case |
|--------|-------------|----------:|---------------:|-------------------:|------------------------------|
| `/16` | `255.255.0.0` | `65,536` | `65,534` | `65,531` | Full Production VPC / VNet |
| `/20` | `255.255.240.0` | `4,096` | `4,094` | `4,091` | Large EKS / AKS Pod subnet |
| `/22` | `255.255.252.0` | `1,024` | `1,022` | `1,019` | Multi-AZ Private App / K8s worker subnet |
| `/24` | `255.255.255.0` | `256` | `254` | `251` | Standard Public ALB/NAT or Isolated DB subnet |
| `/25` | `255.255.255.128` | `128` | `126` | `123` | Medium private service tier |
| `/26` | `255.255.255.192` | `64` | `62` | `59` | Minimum size for `AzureBastionSubnet` / `AzureFirewallSubnet` |
| `/27` | `255.255.255.224` | `32` | `30` | `27` | Minimum `GatewaySubnet` / small transit attachment |
| `/28` | `255.255.255.240` | `16` | `14` | **`11`** | Smallest AWS VPC subnet (trap for EKS ENIs!) |
| `/32` | `255.255.255.255` | `1` | `1` | `1` | Exact single-host firewall allow-list (`/32` operator IP) |

### 2.1 IPv6 Dual-Stack Essentials (Cloud & Kubernetes)

- **Definition:** **IPv6** expands addresses from 32-bit (`4.3B` IPs) to **128-bit** (`3.4 × 10³⁸` IPs) written as eight 16-bit hex groups (`2001:0db8:85a3::8a2e:0370:7334`). Leading zeros in each group can be dropped, and **one** contiguous run of all-zero groups collapses to `::` (using `::` twice is invalid because the length becomes ambiguous).
- **Key Prefixes to Know Cold:**
  - `::1/128` — Loopback (`127.0.0.1` equivalent)
  - `fe80::/10` — Link-Local (mandatory on every interface; used by **NDP** and router discovery)
  - `fc00::/7` (`fd00::/8`) — Unique Local Address (private RFC 1918 equivalent)
  - `2000::/3` — Global Unicast (publicly routable internet space)
- **Cloud & Kubernetes Impact:**
  - Every standard IPv6 subnet is a **`/64`** ($2^{64} \approx 1.84 \times 10^{19}$ hosts) — **eliminating EKS/AKS Pod IP exhaustion permanently** and avoiding AWS's `$0.005/hr` public IPv4 address surcharge!
  - **No ARP & No Broadcast:** IPv6 replaces L2 ARP broadcasts with **ICMPv6 Neighbor Discovery Protocol (NDP)** multicast — **never blindly block ICMPv6** in Security Groups/NSGs or you break NDP and Path MTU Discovery (`Packet Too Big`).
  - **AWS Egress-Only Internet Gateway (`eigw`):** Gives private IPv6 subnets outbound internet access (`::/0`) while blocking unsolicited inbound traffic at **`$0.00/hr`** (eliminating `$0.045/hr` NAT Gateway fees for IPv6-native workloads!).

![IPv6 Dual-Stack, Longest-Prefix Match & Asymmetric Routing Drops](images/ipv6-lpm-asymmetric-routing.png)

### 3 Worked CIDR Math Examples (Must Do Cold!)
1. **AWS/Azure `/28` EKS/AKS subnet:** `32 − 28 = 4` host bits → $2^4 = 16$ total IPs → `16 − 5 =` **`11 usable IPs`**! *(Common interview trap — never say 14!)*
2. **Splitting `10.10.0.0/16` (65,536 IPs) into a 2-AZ Production VPC (Zero Overlap!):**
   - `Public-A`: `10.10.0.0/24` (`10.10.0.0 – 10.10.0.255`, `251` usable — ALB, NAT GW)
   - `Public-B`: `10.10.1.0/24` (`10.10.1.0 – 10.10.1.255`, `251` usable — ALB, NAT GW)
   - `Private-App-A`: `10.10.4.0/22` (`10.10.4.0 – 10.10.7.255`, `1,019` usable — EKS/AKS nodes & Pods)
   - `Private-App-B`: `10.10.8.0/22` (`10.10.8.0 – 10.10.11.255`, `1,019` usable)
   - `Isolated-DB-A`: `10.10.20.0/24` (`251` usable — RDS primary, **no IGW/NAT route!**)
   - `Isolated-DB-B`: `10.10.21.0/24` (`251` usable — RDS standby)
   - *Note:* Always leave gaps (`10.10.2–3`, `10.10.12–19`, `10.10.22+`) for **future AZs, subnets, or non-overlapping VPC peering/TGW expansion**!
3. **Private RFC 1918 Address Ranges (Never Routed on Public Internet):**
   - `10.0.0.0/8` (16.7M IPs — cloud VPC/VNet gold standard)
   - `172.16.0.0/12` (1.0M IPs — Docker default bridge uses `172.17.0.0/16`!)
   - `192.168.0.0/16` (65K IPs — home Wi-Fi; **avoid for cloud VPCs** so Site-to-Site VPNs don't overlap engineers' home routers!)

### Runnable Python CIDR Verifier (Verify Zero Overlap + AWS/Azure `-5`!)
```python
import ipaddress

vpc = ipaddress.ip_network("10.10.0.0/16")
subnets = [
    ("Public-A",      "10.10.0.0/24"),
    ("Public-B",      "10.10.1.0/24"),
    ("Private-App-A", "10.10.4.0/22"),
    ("Private-App-B", "10.10.8.0/22"),
    ("Isolated-DB-A", "10.10.20.0/24"),
    ("Isolated-DB-B", "10.10.21.0/24"),
]

nets = [(name, ipaddress.ip_network(cidr)) for name, cidr in subnets]
for name, n in nets:
    assert n.subnet_of(vpc), f"{name} outside VPC!"
    print(f"{name:14} {str(n):16} range={n.network_address}..{n.broadcast_address} total={n.num_addresses:5} cloud_usable={n.num_addresses-5}")

# Confirm ZERO pairwise overlap
for i in range(len(nets)):
    for j in range(i + 1, len(nets)):
        assert not nets[i][1].overlaps(nets[j][1]), f"OVERLAP: {nets[i][0]} <-> {nets[j][0]}"
print("PASS: All 6 subnets valid & ZERO overlap!")
```

---

## 3. L2 VLANs (802.1Q), ARP & MTU / Path MTU Black Holes

- **Target Resource:** [Messer #36 — VLANs and Trunking (2.2)](https://www.youtube.com/watch?v=ATbzbST_OIw)

### Definition
- **ARP (*Address Resolution Protocol*):** Broadcasts *"Who owns IP `10.10.0.1`?"* on the local L2 subnet to discover its 48-bit **MAC address**.
- **VLAN (*Virtual LAN*, IEEE `802.1Q`):** Inserts a **4-byte tag** (12-bit VLAN ID, `1–4094`) into Ethernet headers so one physical switch cleanly isolates multiple L2 broadcast domains (*Access port* = 1 untagged VLAN; *Trunk port* = many tagged VLANs).
- **MTU (*Maximum Transmission Unit*):** Largest L3 IP packet (bytes) sent inside one L2 frame without fragmentation (**standard Ethernet = `1500` bytes**, Jumbo Frames = `9000` bytes).

### Analogy
**Highway overpass clearance height (`MTU`):** If your truck (**packet**) is `1500` bytes tall and a VPN/VXLAN tunnel bolts an extra `50`-byte roof rack (**encapsulation header**) onto it inside a `1500`-byte tunnel, the truck smashes into the overpass! Worse: if ICMP *"Fragmentation Needed"* signs are blocked by a firewall, the driver (**TCP sender**) never learns to send smaller trucks — **a Path MTU Black Hole!**

### Worked MTU / MSS Math (Classic VPN & K8s Overlay Bug!)
- Standard Ethernet MTU = **`1500 B`**
- Minus IPv4 header (`20 B`) + TCP header (`20 B`) = **`1460 B` TCP MSS** (*Maximum Segment Size*)
- **Overlay / VPN Encapsulation Overhead:**
  - **VXLAN** (Flannel / Calico / OpenShift OVN-Kubernetes): **`50 B`** → Pod interface MTU must be **`1450 B`** (`MSS = 1410 B`)!
  - **IPSec / WireGuard VPN:** **`~60–80 B`** → safe MTU **`1400–1420 B`** (`MSS = 1360 B`)!
- **Exact Symptom:** Small packets (`ping`, SSH prompt, tiny HTTP GET) **work fine**, while **large TLS certificates or file uploads silently hang forever!**

```bash
# Test Path MTU with Don't Fragment (-M do): 1472 payload + 28 (20 IP + 8 ICMP) = 1500B!
ping -M do -s 1472 -c 2 8.8.8.8
# If dropped ("Frag needed and DF set"), lower size until it passes (e.g. 1372 -> MTU 1400!)
ip neigh show   # inspect ARP cache (IP -> MAC)
```

---

## 4. L3 Routing, Longest-Prefix Match, NAT / SNAT / DNAT / PAT

- **Target Resource:** [Messer #35 — Network Address Translation (2.1)](https://www.youtube.com/watch?v=UILwCNOC5EI)

### Definition
- **Longest-Prefix Match (LPM):** When a packet matches multiple routes in a routing table (e.g., `0.0.0.0/0` *and* `10.10.0.0/16` *and* `10.10.4.0/22`), the router **ALWAYS picks the most specific route (largest `/prefix`)** — *never* the first rule listed!
- **SNAT (*Source NAT*) + PAT (*Port Address Translation*):** Rewrites the **source IP** (and assigns unique **source ports**) so thousands of private instances share one public IP outbound (**AWS NAT Gateway**, home router).
- **DNAT (*Destination NAT*):** Rewrites the **destination IP + port** for inbound traffic (**ALB, Kubernetes `kube-proxy` ClusterIP/NodePort, router port-forward**).

### Analogy
**Company mailroom (`NAT`):**
- **SNAT / PAT:** 500 employees (**private IPs**) send letters out through **1 HQ street address** (`203.0.113.9`), each tagged with a unique **extension number** (`:40001`, `:40002`) so replies reach the exact employee!
- **DNAT:** A customer mails `HQ-Address:443`; the receptionist rewrites the desk label to `Floor-4-Desk-25:8080`.

![TCP 3-Way Handshake, NAT (SNAT/DNAT/PAT) & DHCP DORA](images/tcp-handshake-nat-dora.png)

### Two Critical Routing Gotchas
1. **Asymmetric Routing:** Outbound traffic exits via Router A (firewall creates session state), while return traffic comes back via Router B — **stateful firewalls immediately drop the return packets!** Fix: consistent routing/ECMP hashing or disabling asymmetry across Transit Gateway/Peering.
2. **AWS NAT Gateway Cost & HA Trap:** **1 NAT GW in 1 AZ** = Single Point of Failure **+ Cross-AZ data transfer fees** (`$0.01/GB` each way!). Best practice: **1 NAT GW per AZ** with local AZ route tables + **VPC Gateway Endpoints (FREE!)** for S3 & DynamoDB so giant backups never pay NAT GW `$0.045/GB` processing charges!

---

## 5. L4 TCP vs UDP, 3-Way Handshake, `TIME_WAIT` & Keep-Alive

- **Target Resource:** [Hussein Nasser — TCP vs UDP Crash Course (40m)](https://www.youtube.com/watch?v=qqRYkcta6IE)

### Definition
- **TCP (*Transmission Control Protocol*):** Connection-oriented, reliable, ordered byte stream with **3-way handshake (`SYN → SYN+ACK → ACK`)**, acknowledgments, retransmissions, and flow/congestion control. Used for HTTP/1.1/2, SSH, SQL, TLS.
- **UDP (*User Datagram Protocol*):** Connectionless, lightweight, zero handshake, no guaranteed delivery or order. Used for **DNS**, **NTP**, **DHCP**, **WireGuard**, **HTTP/3 (QUIC)**.

### Why `TIME_WAIT` Exhausts Ephemeral Ports (Classic High-RPS Outage!)
When a TCP connection closes (`FIN → ACK → FIN → ACK`), the **side that initiated close** holds that `(src_ip, src_port, dst_ip, dst_port)` tuple in **`TIME_WAIT`** for **$2 \times \text{MSL}$ (`~60s` on Linux)** so delayed stray packets from the old flow can't corrupt a brand-new connection.
- **Math:** Linux default ephemeral port range (`32768–60999`) ≈ **`28,231` ports**. If a proxy opens **500 brand-new connections/sec** to the same upstream IP:port *without* **HTTP Keep-Alive / connection pooling**, `500 × 60s = 30,000 > 28,231` → **`EADDRNOTAVAIL` (Cannot assign requested address)!**
- **Fix:** Enable **HTTP Keep-Alive / upstream connection pooling** (reuses established TCP sockets, cutting 2 RTTs + eliminating `TIME_WAIT` storms!).

```bash
# Count TCP socket states (spot TIME_WAIT storms immediately!)
ss -tan | awk 'NR>1 {print $1}' | sort | uniq -c | sort -nr
sysctl net.ipv4.ip_local_port_range
```

---

## 6. Core Cloud Services: DHCP (DORA), DNS & NTP Time Sync

- **Target Resources:** [Messer #54 — DHCP](https://www.youtube.com/watch?v=b7fiXM3vO18) · [Messer #57 — DNS](https://www.youtube.com/watch?v=S4s3vgm4h84) · [Messer #58 — DNS Records](https://www.youtube.com/watch?v=qAyVND44jaE) · [Messer #59 — NTP](https://www.youtube.com/watch?v=9MwHexC3Fkc)

### 6.1 DHCP `DORA` (UDP `67/68`)
- **D**iscover (broadcast) → **O**ffer (proposed IP + lease) → **R**equest (broadcast accept) → **A**cknowledge (locks IP + gateway + DNS/NTP). Renews at `50%` of lease (`T1`). If no DHCP server responds, host assigns **APIPA (`169.254.x.x`)** — link-local only, zero internet! *(Diagram in Section 4 above!)*

### 6.2 DNS Recursion, Record Types & TTL Traps
- **Analogy:** **Phonebook directory:** Browser cache → OS `/etc/hosts` → Recursive Resolver (`8.8.8.8` / CoreDNS / Route 53 `.2`) → **Root (`.`)** → **TLD (`.com`)** → **Authoritative NS** (`api.example.com`).
- **Record Types:**
  | Record | Purpose | Gotcha |
  |--------|---------|--------|
  | `A` / `AAAA` | Hostname → IPv4 / IPv6 | Can return multiple IPs for basic round-robin |
  | `CNAME` | Hostname → another Hostname | **Forbidden at zone apex** (`example.com`!) |
  | `ALIAS` / Route 53 `A-Alias` | Apex → AWS ALB / CloudFront | Cloud-specific fix for apex CNAME rule! (Free query!) |
  | `TXT` | Arbitrary text | SPF/DKIM/DMARC email auth + domain verification |
  | `MX` | Mail servers + priority | Lower number = higher priority |
  | `PTR` | Reverse lookup (IP → name) | Used for mail reputation & logging |
- **TTL Trade-Off:** Low TTL (`30–60s`) enables **fast failover/blue-green cutovers**, *but* hammers authoritative DNS & hurts client latency. High TTL (`3600s+`) is fast/cheap, *but* leaves users hitting a dead IP for **an hour** during an outage!
- **Negative Caching:** Even **`NXDOMAIN` (domain doesn't exist)** gets cached (up to the SOA `minimum` TTL) — so checking a brand-new DNS record *before* creating it can cache the failure!

### 6.3 NTP (UDP `123`) — Why Clock Skew Breaks Everything
- **Definition:** Synchronizes system clocks to UTC via **Stratum hierarchy** (Stratum 0 = atomic/GPS clock → Stratum 1 → Stratum 2). Cloud VMs sync against local link-local NTP (`AWS Time Sync: 169.254.169.123`).
- **Failure Impact:** Even **±5 minutes of skew** silently breaks **TLS certificate validity**, **JWT/OIDC tokens**, **Kerberos/AD auth**, **AWS SigV4 API calls**, and **etcd/Raft distributed logs**!

```bash
dig +short api.github.com
dig +trace example.com | tail -n 12     # trace full Root -> TLD -> Auth path
chronyc tracking                        # check NTP offset on modern Linux
```

---

## 7. HTTP/1.1 vs HTTP/2 vs HTTP/3 (QUIC), Status Codes & CORS

- **Target Resources:** [ByteByteGo — HTTP 1 vs 2 vs 3](https://www.youtube.com/watch?v=UMwQjFzTQXw) · [Nginx 502 vs 504](https://www.youtube.com/watch?v=5XDMErJpalg)

### Protocol Evolution
| Version | Transport | Key Feature | Bottleneck / Win |
|---------|-----------|-------------|------------------|
| **HTTP/1.1** | TCP | Plaintext headers, 1 req/response per socket | **HTTP Head-of-Line (HoL) blocking** (browsers open 6 conns) |
| **HTTP/2** | TCP | Binary frames, **multiplexed streams**, HPACK header compression | Eliminates HTTP HoL, **still suffers TCP HoL** on packet loss |
| **HTTP/3** | **UDP 443 (`QUIC`)** | Built-in **TLS 1.3**, independent streams, **Connection IDs** | **Zero TCP HoL!** Survives Wi-Fi ↔ 5G switch seamlessly |

### Status Codes Every Senior SRE Knows Cold
- **`401 Unauthorized`:** Missing/expired/bad **Authentication** (*"Who are you?"*).
- **`403 Forbidden`:** Valid identity, denied **Authorization** (*"I know you, you're not allowed here."*).
- **`502 Bad Gateway`:** Proxy/ALB reached backend, got **invalid/empty/reset response** (app crashed, wrong port, keep-alive race!).
- **`503 Service Unavailable`:** **Zero healthy backends**, maintenance mode, or deliberate rate-limit/backpressure.
- **`504 Gateway Timeout`:** Proxy/ALB **waited too long** for backend reply (hung DB query, SG blocking return traffic, upstream timeout exceeded).
- **CORS error in Browser, `curl` works:** **`CORS` is enforced ONLY by browsers** (Same-Origin Policy) — `curl` doesn't send/check `Origin` preflight `OPTIONS` headers! Fix by returning proper `Access-Control-Allow-Origin` headers on the API/gateway.

---

## 8. TLS 1.3 Handshake, mTLS & Zero-Trust Microservices

- **Target Resources:** [Practical Networking — TLS 1.3 Deep Dive](https://www.youtube.com/watch?v=JA0vaIb4158) · [ByteMonk — mTLS](https://www.youtube.com/watch?v=uWmZZyaHFEY)

### TLS 1.2 vs TLS 1.3
- **TLS 1.3 cuts handshake latency in half:** **`1-RTT`** (vs `2-RTT` in TLS 1.2) by sending the client's **`key_share` right in `ClientHello`**. Supports optional **`0-RTT`** resumption *(warning: replay-attack risk on non-idempotent POSTs!)*.
- **Removed legacy broken ciphers:** Drops RSA static key exchange, SHA-1, RC4, CBC mode — **mandates Forward Secrecy (ECDHE)** so stealing the server's private key later **cannot** decrypt past captured traffic!

### One-Way TLS vs **mTLS (Mutual TLS)**
- **Standard HTTPS:** Client checks **Server's certificate** (*"Am I really talking to `api.github.com`?"*).
- **mTLS:** **BOTH** Client and Server present X.509 certificates signed by a trusted CA (*"Is this caller genuinely the `payments` Pod?"*) — core foundation of **Istio / Linkerd / OpenShift Service Mesh** zero-trust east-west security!

```bash
# Inspect live TLS version, cipher, cert expiry & full chain
openssl s_client -connect github.com:443 -servername github.com </dev/null 2>/dev/null \
  | openssl x509 -noout -subject -issuer -dates
```

---

## 9. End-to-End Walkthrough: `curl https://api.example.com`

![End-to-End curl https://api.example.com (DNS → TLS 1.3 → HTTP)](images/curl-https-dns-tls13.png)

**Exact 6-Step Interview Script (Speak This in 45 Seconds!):**
1. **DNS (`UDP 53`):** Checks cache → resolver → Root → `.com` → Authoritative NS → returns `93.184.216.34`.
2. **Routing & ARP (`L3 + L2`):** Longest-prefix match picks default gateway; ARP resolves gateway's MAC address.
3. **TCP 3-Way Handshake (`Port 443`):** `SYN → SYN+ACK → ACK` (`1 RTT`; verified by SG & NACL).
4. **TLS 1.3 Handshake (`1 RTT`):** `ClientHello` (with `key_share`) + `ServerHello` + cert validation (CA chain, hostname SAN, expiry) + symmetric session key (PFS).
5. **HTTP Request:** Sends encrypted `GET /` with `Host: api.example.com`; ALB/Nginx forwards to a healthy backend Pod.
6. **HTTP Response:** Returns `200 OK` JSON; **Keep-Alive** holds socket open so subsequent calls skip steps 3 & 4!

---

## 10. Multi-Cloud & Kubernetes Networking Bridge

| Concept | AWS | Azure | Kubernetes / OpenShift |
|---------|-----|-------|------------------------|
| **Virtual Network** | VPC | VNet | Pod CIDR + Service CIDR |
| **Stateful Firewall** | **Security Group** (ENI, allow-only) | **NSG** (NIC/subnet, allow+deny) | `NetworkPolicy` (first policy flips to default-deny!) |
| **Stateless Subnet FW** | **NACL** (needs ephemeral `1024–65535`!) | *(NSG covers subnet)* | — |
| **Hub Router** | **Transit Gateway (TGW)** | **Virtual WAN / Hub VNet** | Service Mesh / Submariner |
| **Private Service Access** | **VPC Endpoint / PrivateLink** | **Private Endpoint / Service Endpoint** | `ClusterIP` / Headless DNS |
| **L4 / L7 LB** | **NLB** (L4) / **ALB** (L7) | **Azure LB** (L4) / **App Gateway** (L7) | `Service: LB` / `Ingress` / `Gateway API` / **OpenShift `Route`** |
| **Internal DNS** | Route 53 Private Hosted Zone | Azure Private DNS Zone | **CoreDNS** (`svc.ns.svc.cluster.local`) |

---

## 11. Security, HA & Cost / FinOps Notes
- **Security:** Keep databases in **isolated subnets** (zero IGW/NAT route), enforce **TLS 1.3 + mTLS** inside clusters, restrict SSH to `SSM Session Manager` / `Azure Bastion` (never `0.0.0.0/0` on port `22`!), and remember **NACLs are stateless** (explicitly allow return ephemeral ports!).
- **High Availability:** Always deploy **multi-AZ** subnets, **1 NAT GW per AZ**, and low-TTL health-checked DNS failover.
- **Cost / FinOps:** Add **free S3/DynamoDB Gateway Endpoints** to bypass `$0.045/GB` NAT GW data fees, and keep traffic inside the same AZ to eliminate `$0.01/GB` cross-AZ transfer bills.

---

## 12. Real-World Production Incident Playbooks

### Incident A — Intermittent `HTTP 502 Bad Gateway` After Moving App Behind AWS ALB
- **Symptom:** 1–2% of POST/GET requests return `502`, zero crashes in app logs, CPU/RAM completely fine!
- **Triage Steps:**
  1. Check ALB CloudWatch metrics: **`HTTPCode_ELB_502_Count`** rising, **`TargetResponseTime`** normal.
  2. Compare **ALB Idle Timeout** (`60s` default) vs Node.js/Gunicorn/Nginx **keep-alive timeout** (`5s` default!).
- **Root Cause:** Backend silently closes the idle TCP connection right as ALB reuses it → **TCP `RST` → instant `502` race condition!**
- **Fix & Prevention:** Set backend **`keepAliveTimeout = 65s`** (strictly **greater** than ALB's `60s` idle timeout!) + `headersTimeout = 66s`. Alert on `ELB_502 > 0.1%`.

### Incident B — HTTPS Uploads Hang Forever Inside Site-to-Site VPN / K8s Overlay
- **Symptom:** `ping` & SSH login work fine, tiny API calls return `200 OK`, **but TLS handshakes or >2 KB payloads hang forever!**
- **Triage Steps:**
  1. `ping -M do -s 1472 <target>` → drops silently with zero response!
  2. Binary-search payload size down (`1400`, `1372`) → `1372` succeeds (**effective Path MTU = `1400 B`**).
- **Root Cause:** **Path MTU Black Hole** — IPSec/VXLAN added `~50–80 B` header overhead while a firewall blocked ICMP Type 3 Code 4 (*Fragmentation Needed*).
- **Fix & Prevention:** Clamp overlay/Pod MTU (`1450` for VXLAN, `1400` for VPN) or enable **TCP MSS clamping** on the VPN gateway + allow ICMP `fragmentation-needed`!

---

## 13. Core CLI Diagnostic Command Reference

```bash
# L1/L2/L3: interfaces, MAC/ARP cache & routing table (longest-prefix match!)
ip -br addr
ip neigh show                                # ARP table
ip route get 8.8.8.8                         # exact egress interface + gateway!

# L4: listening sockets + owning PID, active states & quick TCP port check
ss -tulpn                                    # modern replacement for netstat
ss -tan | awk 'NR>1 {print $1}' | sort | uniq -c
nc -zv -w 3 api.github.com 443               # test firewall/SG without HTTP

# L7: DNS, exact curl phase timing & TLS certificate check
dig +short api.github.com
curl -s -o /dev/null -w "dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s total=%{time_total}s code=%{http_code}\n" https://api.github.com
openssl s_client -connect api.github.com:443 -servername api.github.com </dev/null 2>/dev/null | openssl x509 -noout -dates -subject

# Deep packet inspection (live capture)
sudo tcpdump -ni any port 443 -c 20
mtr -r -c 5 8.8.8.8                          # combined traceroute + packet loss

# IPv6 dual-stack inspection
ip -6 -br addr                               # check fe80:: link-local & global /64
dig +short AAAA google.com                   # query IPv6 DNS record
```

### Runnable W01 End-to-End Network Triage Script (Bash `set -euo pipefail`)
Save as `/tmp/w01-net-triage.sh` in WSL2 Ubuntu and run `bash /tmp/w01-net-triage.sh github.com`:

```bash
#!/usr/bin/env bash
set -euo pipefail

HOST="${1:-github.com}"
echo "=== [1/4] DNS A & AAAA Resolution (${HOST}) ==="
dig +short "${HOST}" A | sed 's/^/  A:    /'
dig +short "${HOST}" AAAA | sed 's/^/  AAAA: /'

echo "=== [2/4] Local Route Selection (Longest-Prefix Match) ==="
FIRST_IP="$(dig +short "${HOST}" A | head -n 1)"
if [[ -n "${FIRST_IP}" ]]; then
  ip route get "${FIRST_IP}"
fi

echo "=== [3/4] TLS 1.3 Certificate & Expiry Audit ==="
openssl s_client -connect "${HOST}:443" -servername "${HOST}" </dev/null 2>/dev/null \
  | openssl x509 -noout -subject -issuer -dates

echo "=== [4/4] HTTP Phase Timing Breakdown & Active Socket States ==="
curl -sS -o /dev/null \
  -w "  dns=%{time_namelookup}s tcp=%{time_connect}s tls=%{time_appconnect}s ttfb=%{time_starttransfer}s total=%{time_total}s code=%{http_code}\n" \
  "https://${HOST}"
ss -tan | awk 'NR>1 {print $1}' | sort | uniq -c | sort -nr | head -n 5
```

---

## 14. Senior 5-YOE Interview Questions & Model Answers

1. **Q: How many usable IPs exist in an AWS/Azure `/28` subnet — and why isn't it 14?**  
   - **A:** **`11` usable IPs.** A `/28` has `4` host bits ($2^4 = 16$ total). While Linux/on-prem reserves only `2` (network + broadcast = `14` usable), **both AWS and Azure reserve `5` IPs** in every subnet: `.0` (network), `.1` (VPC router/default GW), `.2` (cloud DNS), `.3` (future use), and `.15` (broadcast).

2. **Q: Walk through every network step when you run `curl https://api.example.com`.**  
   - **A:** First, **DNS (`UDP 53`)** checks local cache → recursive resolver → Root → `.com` → Authoritative NS for the IP. Next, **longest-prefix match** selects the default route and **ARP** gets the gateway's MAC address. Then **TCP 3-way handshake** (`SYN → SYN+ACK → ACK` on port `443`) succeeds past SGs/NACLs, followed by **TLS 1.3 `1-RTT`** key exchange and certificate verification (CA chain, SAN, expiry). Finally, encrypted `GET /` hits the LB/app, returns `200 OK`, and **Keep-Alive** reuses the socket for future requests.

3. **Q: Compare HTTP `502`, `503`, and `504` — and how do you triage each in production?**  
   - **A:** **`502 Bad Gateway`** means the proxy/ALB reached the upstream but got a broken/reset response (app crash, wrong port, or keep-alive timeout race). **`503 Service Unavailable`** means zero healthy backends, maintenance, or rate-limit shedding. **`504 Gateway Timeout`** means the upstream didn't reply in time (SG drop, deadlocked DB query, or backend latency exceeding ALB/Nginx timeout). Check target health + app logs first for `503`, keep-alive & crash logs for `502`, and DB/SG/timeout settings for `504`.

4. **Q: Why do `Security Groups` and `NACLs` behave differently when debugging timeouts?**  
   - **A:** **Security Groups** are **stateful** allow-only rules attached to the ENI/instance — allowing inbound `443` automatically allows the return packet. **NACLs** are **stateless**, ordered allow/deny rules at the subnet boundary — you must explicitly allow **both** inbound `443` AND outbound ephemeral return ports (`1024–65535`), or TCP handshakes hang silently and time out.

5. **Q: What causes `TIME_WAIT` exhaustion (`Cannot assign requested address`), and how do you fix it properly?**  
   - **A:** Every closed TCP flow keeps its 4-tuple in `TIME_WAIT` for `2×MSL (~60s)` on the initiator. Opening hundreds of short-lived connections/sec without reuse fills Linux's default `~28,231` ephemeral ports (`32768–60999`). The real fix is **HTTP Keep-Alive / upstream connection pooling** (reusing sockets cuts handshake RTTs AND eliminates port churn), NOT blindly disabling `TIME_WAIT`.

6. **Q: How do you spot and fix a Path MTU Black Hole?**  
   - **A:** Small packets (`ping`, SSH) pass, while large TLS certs or uploads hang silently. Confirm using **`ping -M do -s 1472 <host>`** (Don't Fragment bit set) and step the size down until packets succeed — revealing the real tunnel MTU (often `1450` on VXLAN or `1400` on IPSec VPN). Fix by setting matching overlay/Pod MTU, enabling **TCP MSS clamping**, and allowing ICMP `fragmentation-needed` through firewalls.

7. **Q: Explain `TLS 1.3` improvements over `TLS 1.2` and why Kubernetes meshes use `mTLS`.**  
   - **A:** TLS 1.3 drops handshake latency from **`2-RTT` to `1-RTT`** (and optional `0-RTT` resume), removes weak ciphers (static RSA, CBC, SHA-1), and mandates **Perfect Forward Secrecy (ECDHE)** so leaked server keys can't decrypt past traffic. Standard TLS only verifies the *server's* identity; **mTLS (Mutual TLS)** forces **both** Pods/services to present CA-signed certs, giving cryptographic zero-trust east-west identity & encryption.

8. **Q: How does DNS negative caching (`NXDOMAIN`) cause surprise outages during cutovers, and how do you plan a zero-downtime DNS migration?**  
   - **A:** Recursive resolvers cache **`NXDOMAIN`** responses up to the zone's SOA `minimum` (negative TTL) value — so if a client queries a brand-new hostname *before* the record is created, it can keep failing even after the record goes live. For a zero-downtime cutover, lower the existing record's TTL from `3600s` to `60s` **at least 24 hours ahead** (waiting for old caches to expire), pre-create and verify the new target endpoint first, flip the DNS/ALIAS record, verify health metrics, and raise the TTL back up once stable.

9. **Q: What causes asymmetric routing in Hub-Spoke / Transit Gateway clouds, and why do stateful firewalls drop traffic silently?**  
   - **A:** In multi-AZ Hub-Spoke topologies with active-active stateful firewalls (`Firewall-A` in AZ-1 and `Firewall-B` in AZ-2), outbound `TCP SYN` packets can traverse `Firewall-A` (creating a session table entry there) while return `SYN-ACK` packets route back through `Firewall-B`, which has no state for that flow and drops the packet silently. On AWS Transit Gateway, enable **Appliance Mode** on the inspection VPC attachment so both directions stay pinned to the same AZ; on Azure, enforce symmetric UDRs pointing both spokes through a single HA Load Balancer / Azure Firewall frontend.

10. **Q: Why are cloud teams adopting IPv6 dual-stack (`/64` subnets) on EKS/AKS — and what breaks if you copy IPv4 firewall rules blindly?**  
    - **A:** IPv6 `/64` subnets provide $2^{64}$ addresses per subnet, completely eliminating Pod IP exhaustion in large EKS/AKS clusters while avoiding AWS public IPv4 hourly charges and NAT Gateway fees (via `$0/hr` Egress-Only Internet Gateways). Unlike IPv4, IPv6 relies on **ICMPv6** for Neighbor Discovery (replacing ARP) and mandatory Path MTU Discovery (`Packet Too Big`) — blindly blocking all ICMP in Security Groups or NSGs breaks connectivity and silently creates Path MTU black holes.
