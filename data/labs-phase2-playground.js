window.PHASE2_PLAYGROUND = {
  "version": "1.0",
  "phase": "P2",
  "title": "Phase 2 Enterprise SRE Playground — Microsoft Azure & AZ-104 (W04–W08)",
  "subtitle": "15 real-world Azure incident tickets covering Entra ID/RBAC, Policy, Key Vault, VMs, Storage, App Service, VNet/NSG/Private Endpoint, DNS, KQL Monitor, Backups & $0 Cleanup.",
  "sections": [
    [
      "w04",
      "W04 IAM & KV (3)"
    ],
    [
      "w05",
      "W05 Compute & Storage (3)"
    ],
    [
      "w06",
      "W06 VNet & NSG (3)"
    ],
    [
      "w07",
      "W07 DNS, KQL & DR (3)"
    ],
    [
      "w08",
      "W08 FinOps & Exam (3)"
    ]
  ],
  "challenges": [
    {
      "id": "p2_az01",
      "section": "w04",
      "code": "AZ-101",
      "difficulty": "Core",
      "estMinutes": 10,
      "topic": "azure",
      "title": "RBAC Over-Privilege Breach! Audit Contributor vs Custom Least-Privilege Role",
      "ticketSeverity": "SEV-2 · IAM",
      "scenario": "A dev team was granted 'Owner' at the Subscription scope just to start/stop staging VMs! Audit the RBAC scope hierarchy, author a least-privilege custom role JSON (/tmp/pg-p2/vm-operator-role.json) allowing ONLY VM start/stop/read, and verify it passes JSON validation with zero wildcard '*' actions.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create valid JSON at /tmp/pg-p2/vm-operator-role.json with keys: Name, IsCustom (true), Description, Actions, NotActions ([]), and AssignableScopes.",
        "Step 3: Populate Actions strictly with Compute VM actions including 'Microsoft.Compute/virtualMachines/start/action' and 'Microsoft.Compute/virtualMachines/deallocate/action' (plus read/powerOff/restart) — ZERO '*' wildcard entries!",
        "Step 4: Validate JSON syntax with python3 and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/vm-operator-role.json && echo 'READY: Author least-privilege custom Azure VM Operator role JSON at /tmp/pg-p2/vm-operator-role.json'",
      "resetCmd": "rm -f /tmp/pg-p2/vm-operator-role.json && echo 'RESET: Removed vm-operator-role.json'",
      "starterCmd": "cat >/tmp/pg-p2/vm-operator-role.json <<'EOF'\n{\n  \"Name\": \"Lab-VM-Operator\",\n  \"IsCustom\": true,\n  \"Description\": \"Read/Start/Stop VMs only\",\n  \"Actions\": [\"Microsoft.Compute/virtualMachines/read\"],\n  \"NotActions\": [],\n  \"AssignableScopes\": [\"/subscriptions/00000000-0000-0000-0000-000000000000\"]\n}\nEOF",
      "hints": [
        "Goal: Valid JSON at /tmp/pg-p2/vm-operator-role.json where Actions is a list containing both 'start' and 'deallocate' VM actions and ZERO wildcard '*' strings.",
        "cat >/tmp/pg-p2/vm-operator-role.json <<'EOF'\n{\n  \"Name\": \"Lab-VM-Operator\",\n  \"IsCustom\": true,\n  \"Actions\": [\"Microsoft.Compute/virtualMachines/read\", \".../start/action\", \".../deallocate/action\"],\n  \"NotActions\": [],\n  \"AssignableScopes\": [\"/subscriptions/00000000-0000-0000-0000-000000000000\"]\n}\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/vm-operator-role.json <<'EOF'\n{\n  \"Name\": \"Lab-VM-Operator\",\n  \"IsCustom\": true,\n  \"Description\": \"Least-privilege VM operator (no delete/network/IAM access)\",\n  \"Actions\": [\n    \"Microsoft.Compute/virtualMachines/read\",\n    \"Microsoft.Compute/virtualMachines/start/action\",\n    \"Microsoft.Compute/virtualMachines/deallocate/action\",\n    \"Microsoft.Compute/virtualMachines/powerOff/action\",\n    \"Microsoft.Compute/virtualMachines/restart/action\"\n  ],\n  \"NotActions\": [],\n  \"AssignableScopes\": [\"/subscriptions/00000000-0000-0000-0000-000000000000\"]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/vm-operator-role.json\")); assert \"*\" not in d[\"Actions\"]; print(\"VALID_CUSTOM_ROLE:\", len(d[\"Actions\"]), \"actions\")'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/vm-operator-role.json <<'EOF'\n{\n  \"Name\": \"Lab-VM-Operator\",\n  \"IsCustom\": true,\n  \"Description\": \"Least-privilege VM operator (no delete/network/IAM access)\",\n  \"Actions\": [\n    \"Microsoft.Compute/virtualMachines/read\",\n    \"Microsoft.Compute/virtualMachines/start/action\",\n    \"Microsoft.Compute/virtualMachines/deallocate/action\",\n    \"Microsoft.Compute/virtualMachines/powerOff/action\",\n    \"Microsoft.Compute/virtualMachines/restart/action\"\n  ],\n  \"NotActions\": [],\n  \"AssignableScopes\": [\"/subscriptions/00000000-0000-0000-0000-000000000000\"]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/vm-operator-role.json\")); assert \"*\" not in d[\"Actions\"]; print(\"VALID_CUSTOM_ROLE:\", len(d[\"Actions\"]), \"actions\")'\n# Live Azure CLI (when logged in): az role definition create --role-definition /tmp/pg-p2/vm-operator-role.json",
      "flagBreakdown": [
        [
          "az role definition create --role-definition",
          "Registers a custom RBAC JSON role in Entra ID / Azure Subscription."
        ],
        [
          "deallocate vs powerOff",
          "deallocate releases compute hardware & stops billing; powerOff keeps VM allocated & STILL CHARGES!"
        ],
        [
          "NotActions",
          "Subtracts permissions from Actions (does NOT create an explicit Deny — use Azure Deny Assignments/Policy for hard blocks!)."
        ],
        [
          "AssignableScopes",
          "Restricts where this custom role can even be assigned (e.g., specific RG or Subscription)."
        ]
      ],
      "checks": [
        {
          "label": "Valid JSON at /tmp/pg-p2/vm-operator-role.json",
          "cmd": "python3 -c 'import json; json.load(open(\"/tmp/pg-p2/vm-operator-role.json\"))'",
          "simMatch": [
            "vm-operator-role.json",
            "role"
          ]
        },
        {
          "label": "Contains start & deallocate actions (no wildcard '*')",
          "cmd": "python3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/vm-operator-role.json\")); a=d[\"Actions\"]; assert not any(x==\"*\" for x in a); assert any(\"deallocate\" in x for x in a) and any(\"start\" in x for x in a)'",
          "simMatch": [
            "deallocate",
            "start"
          ]
        }
      ],
      "concept": {
        "architecture": "Management Group -> Subscription -> Resource Group -> Resource\nPermissions inherit DOWNWARD · Explicit Deny Assignment / Azure Policy beats Allow!\nData-plane (Blob/KeyVault) uses DataActions separately from control-plane Actions!",
        "underTheHood": "Azure RBAC splits Control Plane (Actions — ARM APIs like creating VMs/disks) from Data Plane (DataActions — reading blobs or Key Vault secrets). Classic AZ-104 trap: 'NotActions' does NOT deny access if another role grants it!",
        "multiCloud": "Azure RBAC ↔ AWS IAM Policies + SCPs. Entra ID ↔ AWS IAM Identity Center (SSO). Azure 'Owner' ≈ AWS AdministratorAccess + IAMFullAccess. OpenShift: ClusterRole / RoleBinding scoped to Namespace/Project.",
        "secCostTraps": "FinOps Trap: Stopping a VM from inside Windows/Linux OS or 'powerOff' STILL BILLS compute! Always 'deallocate'. Security: enable PIM (Privileged Identity Management) JIT elevation for Owners.",
        "interviewPitch": "\"In Azure I apply least privilege using RBAC scoped tightly to the Resource Group, separating control-plane Actions from data-plane DataActions. I remember NotActions merely subtracts from the same role — it doesn't override another Allow — and I always deallocate VMs rather than just powering them off so compute billing actually stops.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az02",
      "section": "w04",
      "code": "AZ-102",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "azure",
      "title": "Unapproved Regions! Azure Policy Guardrail & Resource Locks",
      "ticketSeverity": "SEV-3 · GOVERNANCE",
      "scenario": "Engineers spun up GPU VMs outside approved EU/India compliance regions with zero env/owner tags! Draft an Azure Policy rule JSON denying deployments outside ['centralindia','westeurope'] and explain ReadOnly vs CanNotDelete locks.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create valid JSON at /tmp/pg-p2/allowed-locations-policy.json containing a top-level 'policyRule' object.",
        "Step 3: Inside policyRule, use 'notIn' on field 'location' (e.g., ['centralindia','westeurope','global']) and set 'then.effect' to 'deny'.",
        "Step 4: Verify valid JSON with python3 and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/allowed-locations-policy.json && echo 'READY: Create Azure Policy rule JSON denying unapproved regions.'",
      "resetCmd": "rm -f /tmp/pg-p2/allowed-locations-policy.json && echo 'RESET: Removed policy JSON'",
      "starterCmd": "# Author policyRule with if.not.field=location notIn [...] -> then.effect=deny",
      "hints": [
        "Goal: Valid JSON at /tmp/pg-p2/allowed-locations-policy.json with top-level key 'policyRule' containing both 'notIn' and 'deny'.",
        "cat >/tmp/pg-p2/allowed-locations-policy.json <<'EOF'\n{\n  \"policyRule\": {\n    \"if\": { \"field\": \"location\", \"notIn\": [\"centralindia\", \"westeurope\", \"global\"] },\n    \"then\": { \"effect\": \"deny\" }\n  }\n}\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/allowed-locations-policy.json <<'EOF'\n{\n  \"mode\": \"All\",\n  \"parameters\": {\n    \"listOfAllowedLocations\": {\n      \"type\": \"Array\",\n      \"defaultValue\": [\"centralindia\", \"westeurope\", \"global\"]\n    }\n  },\n  \"policyRule\": {\n    \"if\": {\n      \"allOf\": [\n        { \"field\": \"location\", \"notIn\": \"[parameters('listOfAllowedLocations')]\" },\n        { \"field\": \"type\", \"notEquals\": \"Microsoft.Resources/subscriptions/resourceGroups\" }\n      ]\n    },\n    \"then\": { \"effect\": \"deny\" }\n  }\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/allowed-locations-policy.json\")); assert d[\"policyRule\"][\"then\"][\"effect\"]==\"deny\"; print(\"POLICY_OK\")'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/allowed-locations-policy.json <<'EOF'\n{\n  \"mode\": \"All\",\n  \"parameters\": {\n    \"listOfAllowedLocations\": {\n      \"type\": \"Array\",\n      \"defaultValue\": [\"centralindia\", \"westeurope\", \"global\"]\n    }\n  },\n  \"policyRule\": {\n    \"if\": {\n      \"allOf\": [\n        { \"field\": \"location\", \"notIn\": \"[parameters('listOfAllowedLocations')]\" },\n        { \"field\": \"type\", \"notEquals\": \"Microsoft.Resources/subscriptions/resourceGroups\" }\n      ]\n    },\n    \"then\": { \"effect\": \"deny\" }\n  }\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/allowed-locations-policy.json\")); assert d[\"policyRule\"][\"then\"][\"effect\"]==\"deny\"; print(\"POLICY_OK\")'\n# Live CLI: az policy assignment create --name deny-bad-regions --policy <policy-id> --scope /subscriptions/<id>",
      "flagBreakdown": [
        [
          "effect: deny / audit / modify",
          "deny blocks creation at ARM; audit logs non-compliance; modify auto-injects tags."
        ],
        [
          "global exclusion",
          "Essential so Entra/DNS/FrontDoor global resources aren't accidentally blocked!"
        ],
        [
          "CanNotDelete vs ReadOnly Lock",
          "CanNotDelete prevents accidental delete (allows writes); ReadOnly blocks writes too (breaks Storage key listing & VM start!)."
        ]
      ],
      "checks": [
        {
          "label": "Valid policy JSON exists",
          "cmd": "python3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/allowed-locations-policy.json\")); assert \"policyRule\" in d'",
          "simMatch": [
            "policy",
            "allowed-locations"
          ]
        },
        {
          "label": "Uses deny effect & location notIn",
          "cmd": "grep -q 'deny' /tmp/pg-p2/allowed-locations-policy.json && grep -q 'notIn' /tmp/pg-p2/allowed-locations-policy.json",
          "simMatch": [
            "deny",
            "notIn"
          ]
        }
      ],
      "concept": {
        "architecture": "Deploy Request -> ARM -> [1. RBAC Check] -> [2. Locks Check] -> [3. Azure Policy Evaluate] -> Resource Provisioned",
        "underTheHood": "Resource Locks override even Subscription Owners! Before deleting a locked RG, you must remove the lock first (User Access Admin or Owner).",
        "multiCloud": "Azure Policy ↔ AWS Organizations SCPs + AWS Config Rules. Azure Blueprints/Landing Zones ↔ AWS Control Tower. OpenShift: Gatekeeper / Kyverno Admission Controllers.",
        "secCostTraps": "AZ-104 Trap: Always put 'CanNotDelete' (NOT 'ReadOnly') on production RGs — ReadOnly locks block VM start/stop and Storage Account access-key reads!",
        "interviewPitch": "\"RBAC controls who can call an API, whereas Azure Policy enforces compliance guardrails like allowed regions and mandatory cost tags even against Owners. On production databases I pair Policy with CanNotDelete locks rather than ReadOnly locks so operations keep working.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az03",
      "section": "w04",
      "code": "AZ-103",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "azure",
      "title": "Project AZ-4: Key Vault RBAC, Soft-Delete & Managed Identity",
      "ticketSeverity": "SEV-2 · SECRETS",
      "scenario": "A developer hard-coded DB passwords inside appsettings.json! Design the Azure Key Vault CLI rollout using RBAC mode (NOT legacy access policies), Soft-Delete + Purge Protection enabled, and System-Assigned Managed Identity for zero stored credentials.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Write a valid Bash script at /tmp/pg-p2/az4-kv-runbook.sh (starting with #!/usr/bin/env bash and set -euo pipefail).",
        "Step 3: Include an 'az keyvault create' command with '--enable-rbac-authorization true' and '--enable-purge-protection true', plus a role assignment granting 'Key Vault Secrets User' to a Managed Identity.",
        "Step 4: Syntax-check with 'bash -n /tmp/pg-p2/az4-kv-runbook.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/az4-kv-runbook.sh && echo 'READY: Build /tmp/pg-p2/az4-kv-runbook.sh (dry-run script, zero real cloud cost!)'",
      "resetCmd": "rm -f /tmp/pg-p2/az4-kv-runbook.sh && echo 'RESET: Removed az4-kv-runbook.sh'",
      "starterCmd": "# Remember: --enable-rbac-authorization true & --enable-purge-protection true",
      "hints": [
        "Goal: /tmp/pg-p2/az4-kv-runbook.sh must pass 'bash -n' AND contain the exact strings 'enable-rbac-authorization', 'enable-purge-protection', and 'Key Vault Secrets User'.",
        "cat >/tmp/pg-p2/az4-kv-runbook.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\naz keyvault create -n \"kv-demo\" -g \"rg-demo\" -l centralindia --enable-rbac-authorization true --enable-purge-protection true\n# Role: \"Key Vault Secrets User\"\nEOF\nbash -n /tmp/pg-p2/az4-kv-runbook.sh",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/az4-kv-runbook.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nRG=\"rg-az4-demo\"\nKV=\"kv-az4-demo-$RANDOM\"\nLOC=\"centralindia\"\n# 1. Create Key Vault in RBAC + Purge Protection mode\naz keyvault create -n \"$KV\" -g \"$RG\" -l \"$LOC\" \\\n  --enable-rbac-authorization true \\\n  --enable-purge-protection true \\\n  --retention-days 90\n# 2. Grant least-privilege read access to Managed Identity\n# MI_ID=$(az webapp identity show -g \"$RG\" -n my-app --query principalId -o tsv)\n# az role assignment create --role \"Key Vault Secrets User\" --assignee-object-id \"$MI_ID\" --scope \"$(az keyvault show -n \"$KV\" --query id -o tsv)\"\n# 3. Store & retrieve secret without hardcoding in Git!\n# az keyvault secret set --vault-name \"$KV\" --name db-password --value \"<from-stdin>\"\n# az keyvault secret show --vault-name \"$KV\" --name db-password --query value -o tsv\nEOF\nbash -n /tmp/pg-p2/az4-kv-runbook.sh && echo 'KV_RUNBOOK_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/az4-kv-runbook.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nRG=\"rg-az4-demo\"\nKV=\"kv-az4-demo-$RANDOM\"\nLOC=\"centralindia\"\n# 1. Create Key Vault in RBAC + Purge Protection mode\naz keyvault create -n \"$KV\" -g \"$RG\" -l \"$LOC\" \\\n  --enable-rbac-authorization true \\\n  --enable-purge-protection true \\\n  --retention-days 90\n# 2. Grant least-privilege read access to Managed Identity\n# MI_ID=$(az webapp identity show -g \"$RG\" -n my-app --query principalId -o tsv)\n# az role assignment create --role \"Key Vault Secrets User\" --assignee-object-id \"$MI_ID\" --scope \"$(az keyvault show -n \"$KV\" --query id -o tsv)\"\n# 3. Store & retrieve secret without hardcoding in Git!\n# az keyvault secret set --vault-name \"$KV\" --name db-password --value \"<from-stdin>\"\n# az keyvault secret show --vault-name \"$KV\" --name db-password --query value -o tsv\nEOF\nbash -n /tmp/pg-p2/az4-kv-runbook.sh && echo 'KV_RUNBOOK_OK'",
      "flagBreakdown": [
        [
          "--enable-rbac-authorization true",
          "Uses modern Azure RBAC per-secret instead of legacy vault-wide access policies."
        ],
        [
          "--enable-purge-protection true",
          "Prevents irreversible deletion during retention window (even by compromised Owners!)."
        ],
        [
          "Key Vault Secrets User",
          "Data-plane read-only secret value role (never grant Secrets Officer to apps!)."
        ],
        [
          "Managed Identity",
          "Zero-secret auth via local IMDS token endpoint — no client secret rotation needed!"
        ]
      ],
      "checks": [
        {
          "label": "Runbook exists & passes bash -n syntax check",
          "cmd": "bash -n /tmp/pg-p2/az4-kv-runbook.sh",
          "simMatch": [
            "az4-kv-runbook",
            "keyvault"
          ]
        },
        {
          "label": "Enables RBAC + purge protection + Secrets User role",
          "cmd": "grep -q 'enable-rbac-authorization' /tmp/pg-p2/az4-kv-runbook.sh && grep -q 'enable-purge-protection' /tmp/pg-p2/az4-kv-runbook.sh && grep -q 'Key Vault Secrets User' /tmp/pg-p2/az4-kv-runbook.sh",
          "simMatch": [
            "purge-protection",
            "Secrets User"
          ]
        }
      ],
      "concept": {
        "architecture": "App / VM / AKS Pod -> Local IMDS Token -> Entra ID JWT -> Azure Key Vault (RBAC + Private Endpoint) -> Secret Returned",
        "underTheHood": "Soft-delete is ON by default (7-90d). Once Purge Protection is turned ON, it CANNOT be turned off — protecting prod encryption keys from ransomware!",
        "multiCloud": "Azure Key Vault ↔ AWS Secrets Manager / KMS. Managed Identity ↔ AWS IAM Role / IRSA. OpenShift: External Secrets Operator (ESO) syncing KV/Vault into K8s Secrets.",
        "secCostTraps": "AZ-104 Trap: Creating a KV with the same name after soft-delete fails until purged or recovered! Disable public network access + use Private Endpoint in prod.",
        "interviewPitch": "\"I eliminate hardcoded secrets using Azure Key Vault in RBAC mode with purge protection enabled and Managed Identity granted only 'Key Vault Secrets User'. For AKS/OpenShift I sync secrets via the CSI Secrets Store driver or External Secrets Operator.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az04",
      "section": "w05",
      "code": "AZ-104",
      "difficulty": "Core",
      "estMinutes": 10,
      "topic": "azure",
      "title": "Project AZ-1: HA VM Sizing, Availability Zones vs Sets & Disks",
      "ticketSeverity": "SEV-2 · COMPUTE",
      "scenario": "A single-VM app suffered 45 min downtime during an Azure datacenter maintenance event! Design the AZ-1 HA SLA comparison & multi-zone az vm create commands (Zone 1 + Zone 2, Premium SSD, Load Balancer Standard) and verify SLA math (99.9% vs 99.95% vs 99.99%).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create /tmp/pg-p2/az1-ha-plan.txt documenting Azure VM SLA tiers: Single VM Premium SSD (99.9%), Availability Set (99.95%), and 2+ Availability Zones (99.99%).",
        "Step 3: Include multi-zone 'az vm create' commands using '--zone 1' and '--zone 2' (Standard_B2s / Premium_LRS).",
        "Step 4: Confirm all 3 SLA numbers and both zone flags appear in /tmp/pg-p2/az1-ha-plan.txt, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/az1-ha-plan.txt && echo 'READY: Document AZ-1 HA VM SLA math & zone CLI commands.'",
      "resetCmd": "rm -f /tmp/pg-p2/az1-ha-plan.txt && echo 'RESET: Removed az1-ha-plan.txt'",
      "starterCmd": "# Remember: 2+ Availability Zones = 99.99% (~52.6 min/yr max downtime!)",
      "hints": [
        "Goal: /tmp/pg-p2/az1-ha-plan.txt must contain '99.9%', '99.95%', '99.99%', '--zone 1', and '--zone 2'.",
        "cat >/tmp/pg-p2/az1-ha-plan.txt <<'EOF'\nSingle VM (Premium SSD): 99.9%\nAvailability Set (FD/UD): 99.95%\n2+ Availability Zones: 99.99%\naz vm create -g rg-az1 -n vm1 --zone 1 ...\naz vm create -g rg-az1 -n vm2 --zone 2 ...\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/az1-ha-plan.txt <<'EOF'\nSingle VM (Premium SSD):  99.9%  (~8h 46m downtime/yr)\nAvailability Set (FD/UD): 99.95% (~4h 23m downtime/yr)\nAvailability Zones (2+):  99.99% (~52.6m downtime/yr)\n\naz vm create -g rg-az1 -n vm-web-z1 --zone 1 --image Ubuntu2404 --size Standard_B2s --storage-sku Premium_LRS --public-ip-sku Standard\naz vm create -g rg-az1 -n vm-web-z2 --zone 2 --image Ubuntu2404 --size Standard_B2s --storage-sku Premium_LRS --public-ip-sku Standard\nEOF\ncat /tmp/pg-p2/az1-ha-plan.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/az1-ha-plan.txt <<'EOF'\nSingle VM (Premium SSD):  99.9%  (~8h 46m downtime/yr)\nAvailability Set (FD/UD): 99.95% (~4h 23m downtime/yr)\nAvailability Zones (2+):  99.99% (~52.6m downtime/yr)\n\naz vm create -g rg-az1 -n vm-web-z1 --zone 1 --image Ubuntu2404 --size Standard_B2s --storage-sku Premium_LRS --public-ip-sku Standard\naz vm create -g rg-az1 -n vm-web-z2 --zone 2 --image Ubuntu2404 --size Standard_B2s --storage-sku Premium_LRS --public-ip-sku Standard\nEOF\ncat /tmp/pg-p2/az1-ha-plan.txt",
      "flagBreakdown": [
        [
          "--zone 1 / --zone 2",
          "Places VMs in physically separate datacenters with independent power/cooling/network."
        ],
        [
          "--storage-sku Premium_LRS",
          "Required on single VM to qualify for 99.9% SLA (Standard HDD = only 95%!)."
        ],
        [
          "--public-ip-sku Standard",
          "Required for Zone-redundant / Standard Load Balancer workloads (Basic SKU retiring!)."
        ]
      ],
      "checks": [
        {
          "label": "az1-ha-plan.txt lists 99.9%, 99.95% & 99.99% SLAs",
          "cmd": "grep -q '99.9%' /tmp/pg-p2/az1-ha-plan.txt && grep -q '99.95%' /tmp/pg-p2/az1-ha-plan.txt && grep -q '99.99%' /tmp/pg-p2/az1-ha-plan.txt",
          "simMatch": [
            "99.99",
            "99.95"
          ]
        },
        {
          "label": "Includes --zone 1 and --zone 2 commands",
          "cmd": "grep -q -- '--zone 1' /tmp/pg-p2/az1-ha-plan.txt && grep -q -- '--zone 2' /tmp/pg-p2/az1-ha-plan.txt",
          "simMatch": [
            "--zone 1",
            "--zone 2"
          ]
        }
      ],
      "concept": {
        "architecture": "Region -> [Zone 1 (DC A)] + [Zone 2 (DC B)] + [Zone 3 (DC C)] (<2 ms RTT fiber!)\nFault Domain (FD) = Rack/Power · Update Domain (UD) = Planned Reboot Group",
        "underTheHood": "Availability Zones are logically mapped PER SUBSCRIPTION (your Zone 1 may be physically different from another company's Zone 1!).",
        "multiCloud": "Azure AvZone ↔ AWS AZ. Azure AvSet ↔ AWS Spread/Partition Placement Group. Azure VMSS ↔ AWS Auto Scaling Group (ASG). Azure Managed Disks ↔ AWS EBS.",
        "secCostTraps": "FinOps Trap: Standard_B2s burstable VMs are cheap for dev/labs; NEVER run steady 90% CPU prod DBs on B-series or CPU credits exhaust and throttle!",
        "interviewPitch": "\"I place production VMs across at least two Availability Zones behind a Standard Load Balancer to achieve a 99.99% SLA (~52 min/year max downtime) instead of 99.95% for an Availability Set, and always remember single VMs must use Premium SSD to qualify for 99.9%.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az05",
      "section": "w05",
      "code": "AZ-105",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "azure",
      "title": "Project AZ-2: Blob Storage Tiering, Lifecycle JSON & SAS Traps",
      "ticketSeverity": "SEV-3 · STORAGE",
      "scenario": "50 TB of old app logs are sitting in Azure Hot tier forever — burning 10× the storage bill! Author a valid Azure Blob Lifecycle Management rule JSON transitioning logs: Hot -> Cool (30d) -> Archive (90d) -> Delete (365d), and review LRS/ZRS/GRS durability.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create valid JSON at /tmp/pg-p2/blob-lifecycle.json defining an Azure Blob Lifecycle Management rule.",
        "Step 3: Include baseBlob actions for 'tierToCool' (daysAfterModificationGreaterThan: 30), 'tierToArchive' (90), and 'delete' (365).",
        "Step 4: Validate JSON with python3 and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/blob-lifecycle.json && echo 'READY: Build Azure Blob Lifecycle policy JSON.'",
      "resetCmd": "rm -f /tmp/pg-p2/blob-lifecycle.json && echo 'RESET: Removed blob-lifecycle.json'",
      "starterCmd": "# Remember: Archive tier requires REHYDRATION (hours!) before reading blobs!",
      "hints": [
        "Goal: Valid JSON at /tmp/pg-p2/blob-lifecycle.json containing 'tierToCool', 'tierToArchive', and '365'.",
        "cat >/tmp/pg-p2/blob-lifecycle.json <<'EOF'\n{\"rules\":[{\"name\":\"tier-logs\",\"enabled\":true,\"type\":\"Lifecycle\",\"definition\":{\"actions\":{\"baseBlob\":{\"tierToCool\":{\"daysAfterModificationGreaterThan\":30},\"tierToArchive\":{\"daysAfterModificationGreaterThan\":90},\"delete\":{\"daysAfterModificationGreaterThan\":365}}},\"filters\":{\"blobTypes\":[\"blockBlob\"]}}}]}\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/blob-lifecycle.json <<'EOF'\n{\n  \"rules\": [\n    {\n      \"enabled\": true,\n      \"name\": \"logs-cost-optimizer\",\n      \"type\": \"Lifecycle\",\n      \"definition\": {\n        \"filters\": { \"blobTypes\": [\"blockBlob\"], \"prefixMatch\": [\"logs/\"] },\n        \"actions\": {\n          \"baseBlob\": {\n            \"tierToCool\": { \"daysAfterModificationGreaterThan\": 30 },\n            \"tierToArchive\": { \"daysAfterModificationGreaterThan\": 90 },\n            \"delete\": { \"daysAfterModificationGreaterThan\": 365 }\n          }\n        }\n      }\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/blob-lifecycle.json\")); a=d[\"rules\"][0][\"definition\"][\"actions\"][\"baseBlob\"]; assert a[\"tierToCool\"][\"daysAfterModificationGreaterThan\"]==30; assert a[\"tierToArchive\"][\"daysAfterModificationGreaterThan\"]==90; print(\"LIFECYCLE_OK\")'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/blob-lifecycle.json <<'EOF'\n{\n  \"rules\": [\n    {\n      \"enabled\": true,\n      \"name\": \"logs-cost-optimizer\",\n      \"type\": \"Lifecycle\",\n      \"definition\": {\n        \"filters\": { \"blobTypes\": [\"blockBlob\"], \"prefixMatch\": [\"logs/\"] },\n        \"actions\": {\n          \"baseBlob\": {\n            \"tierToCool\": { \"daysAfterModificationGreaterThan\": 30 },\n            \"tierToArchive\": { \"daysAfterModificationGreaterThan\": 90 },\n            \"delete\": { \"daysAfterModificationGreaterThan\": 365 }\n          }\n        }\n      }\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/blob-lifecycle.json\")); a=d[\"rules\"][0][\"definition\"][\"actions\"][\"baseBlob\"]; assert a[\"tierToCool\"][\"daysAfterModificationGreaterThan\"]==30; assert a[\"tierToArchive\"][\"daysAfterModificationGreaterThan\"]==90; print(\"LIFECYCLE_OK\")'",
      "flagBreakdown": [
        [
          "LRS / ZRS / GRS / RA-GRS",
          "11 nines (LRS) -> 12 nines (ZRS) -> 16 nines (GRS cross-region!)."
        ],
        [
          "Archive Tier Trap",
          "Cheapest $/GB BUT offline — requires rehydration (up to 15h Standard / <1h High)!"
        ],
        [
          "Stored Access Policy + SAS",
          "Use User Delegation SAS (Entra ID) or Stored Access Policy so leaked SAS can be revoked!"
        ]
      ],
      "checks": [
        {
          "label": "Valid lifecycle JSON at /tmp/pg-p2/blob-lifecycle.json",
          "cmd": "python3 -c 'import json; json.load(open(\"/tmp/pg-p2/blob-lifecycle.json\"))'",
          "simMatch": [
            "blob-lifecycle",
            "tierToCool"
          ]
        },
        {
          "label": "Transitions Cool(30d) -> Archive(90d) -> Delete(365d)",
          "cmd": "grep -q 'tierToCool' /tmp/pg-p2/blob-lifecycle.json && grep -q 'tierToArchive' /tmp/pg-p2/blob-lifecycle.json && grep -q '365' /tmp/pg-p2/blob-lifecycle.json",
          "simMatch": [
            "tierToArchive",
            "365"
          ]
        }
      ],
      "concept": {
        "architecture": "Hot (frequent) --30d--> Cool (min 30d) --90d--> Archive (min 180d, offline!) --365d--> Delete",
        "underTheHood": "Deleting/moving blobs early out of Cool (<30d) or Archive (<180d) triggers early-deletion pro-rated charges!",
        "multiCloud": "Azure Blob ↔ AWS S3. Hot/Cool/Cold/Archive ↔ S3 Standard / IA / Glacier Instant / Deep Archive. SAS Token ↔ S3 Presigned URL.",
        "secCostTraps": "Never use account-key SAS tokens for long-lived sharing — prefer Entra ID RBAC or User Delegation SAS with short expiry + HTTPS only.",
        "interviewPitch": "\"To cut Azure Blob spend without losing compliance retention, I automate Lifecycle rules (Hot -> Cool at 30d -> Archive at 90d -> Delete at 365d), watch early-deletion minimums (30d/180d), and use User Delegation SAS or Entra RBAC instead of raw storage account keys.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az06",
      "section": "w05",
      "code": "AZ-106",
      "difficulty": "Core",
      "estMinutes": 8,
      "topic": "azure",
      "title": "Zero-Downtime App Service Swap Using Deployment Slots",
      "ticketSeverity": "OPS · RELEASE",
      "scenario": "Friday deployments keep causing 502 errors during container restart! Build the Azure App Service deployment-slot swap runbook (/tmp/pg-p2/appsvc-swap.sh) using Standard S1+ tier, health warmup, slot-sticky app settings, and 1-command rollback.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create a valid Bash runbook at /tmp/pg-p2/appsvc-swap.sh showing zero-downtime Azure App Service slot deployment.",
        "Step 3: Include sticky slot settings ('--slot-settings') so prod DB connection strings don't swap, plus 'az webapp deployment slot swap'.",
        "Step 4: Validate syntax with 'bash -n /tmp/pg-p2/appsvc-swap.sh' and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/appsvc-swap.sh && echo 'READY: Build zero-downtime App Service slot swap script.'",
      "resetCmd": "rm -f /tmp/pg-p2/appsvc-swap.sh && echo 'RESET: Removed appsvc-swap.sh'",
      "starterCmd": "# Remember: Deployment Slots require Standard (S1), Premium, or Isolated tier!",
      "hints": [
        "Goal: /tmp/pg-p2/appsvc-swap.sh must pass 'bash -n' AND contain '--slot-settings' and 'slot swap'.",
        "cat >/tmp/pg-p2/appsvc-swap.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\naz webapp config appsettings set -g \"$RG\" -n \"$APP\" --slot staging --slot-settings ENV=staging\naz webapp deployment slot swap -g \"$RG\" -n \"$APP\" --slot staging --target-slot production\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/appsvc-swap.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nRG=\"rg-appsvc-demo\"\nAPP=\"my-api-prod\"\naz webapp deployment slot create -g \"$RG\" -n \"$APP\" --slot staging\n# Sticky setting stays pinned to staging (never swaps into prod!)\naz webapp config appsettings set -g \"$RG\" -n \"$APP\" --slot staging --slot-settings ENV_NAME=staging\n# Zero-downtime swap (auto warms up staging before flipping VIP!)\naz webapp deployment slot swap -g \"$RG\" -n \"$APP\" --slot staging --target-slot production\n# Instant rollback: re-run exact same swap!\n# az webapp deployment slot swap -g \"$RG\" -n \"$APP\" --slot staging --target-slot production\nEOF\nbash -n /tmp/pg-p2/appsvc-swap.sh && echo 'SWAP_SCRIPT_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/appsvc-swap.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\nRG=\"rg-appsvc-demo\"\nAPP=\"my-api-prod\"\naz webapp deployment slot create -g \"$RG\" -n \"$APP\" --slot staging\n# Sticky setting stays pinned to staging (never swaps into prod!)\naz webapp config appsettings set -g \"$RG\" -n \"$APP\" --slot staging --slot-settings ENV_NAME=staging\n# Zero-downtime swap (auto warms up staging before flipping VIP!)\naz webapp deployment slot swap -g \"$RG\" -n \"$APP\" --slot staging --target-slot production\n# Instant rollback: re-run exact same swap!\n# az webapp deployment slot swap -g \"$RG\" -n \"$APP\" --slot staging --target-slot production\nEOF\nbash -n /tmp/pg-p2/appsvc-swap.sh && echo 'SWAP_SCRIPT_OK'",
      "flagBreakdown": [
        [
          "--slot staging",
          "Isolated staging endpoint sharing the SAME App Service Plan (no extra VM cost!)."
        ],
        [
          "--slot-settings",
          "Pins connection strings/env flags to the slot so prod DB never gets staging config!"
        ],
        [
          "slot swap",
          "Warms up staging worker, swaps VIP atomically (0 downtime!), keeps old prod in staging for 5s rollback!"
        ]
      ],
      "checks": [
        {
          "label": "Valid Bash script /tmp/pg-p2/appsvc-swap.sh",
          "cmd": "bash -n /tmp/pg-p2/appsvc-swap.sh",
          "simMatch": [
            "appsvc-swap",
            "slot"
          ]
        },
        {
          "label": "Uses --slot-settings & deployment slot swap",
          "cmd": "grep -q -- '--slot-settings' /tmp/pg-p2/appsvc-swap.sh && grep -q 'slot swap' /tmp/pg-p2/appsvc-swap.sh",
          "simMatch": [
            "slot-settings",
            "slot swap"
          ]
        }
      ],
      "concept": {
        "architecture": "[Staging Slot (new build, warm)]  <== VIP Atomic Swap ==>  [Production Slot (old build kept warm for rollback!)]",
        "underTheHood": "The App Service Plan defines your CPU/RAM/tier (pricing boundary); multiple web apps & slots share that plan.",
        "multiCloud": "Azure App Service ↔ AWS Elastic Beanstalk / App Runner. Deployment Slots ↔ Blue/Green ALB Target Group or Argo Rollouts!",
        "secCostTraps": "AZ-104 Trap: VNet Integration is outbound; Private Endpoint is inbound! Enable autoscale rules on CPU/HTTP Queue Length, not blind max instances.",
        "interviewPitch": "\"For zero-downtime Azure App Service releases I deploy to a staging slot on Standard/Premium tier, pin environment-specific variables with --slot-settings, warm up the health endpoint, and perform an atomic VIP swap — keeping the previous version warm in staging for instant rollback.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az07",
      "section": "w06",
      "code": "AZ-107",
      "difficulty": "SRE",
      "estMinutes": 10,
      "topic": "azure",
      "title": "Hub-Spoke VNet Peering Broken! Non-Transitive Routing & UDR",
      "ticketSeverity": "SEV-1 · NETWORK",
      "scenario": "Spoke-A (10.20.0.0/16) and Spoke-B (10.30.0.0/16) both peer with Hub (10.10.0.0/16), yet Spoke-A CANNOT ping Spoke-B! Prove non-overlap in Python, and explain why VNet Peering is NON-transitive (fix: Firewall/NVA + UDR 0.0.0.0/0 OR Gateway Transit!).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Write /tmp/pg-p2/hub-spoke-check.py using Python's 'ipaddress' module to check Hub (10.0.0.0/16), Spoke-A (10.1.0.0/16), and Spoke-B (10.2.0.0/16) for zero CIDR overlaps.",
        "Step 3: When zero overlaps exist, print the EXACT status string 'HUB_SPOKE_ZERO_OVERLAP'.",
        "Step 4: Run 'python3 /tmp/pg-p2/hub-spoke-check.py' to confirm it prints HUB_SPOKE_ZERO_OVERLAP, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/hub-spoke-check.py && echo 'READY: Verify Hub-Spoke VNet non-overlap.'",
      "resetCmd": "rm -f /tmp/pg-p2/hub-spoke-check.py && echo 'RESET: Removed hub-spoke-check.py'",
      "starterCmd": "# Remember: VNet Peering is NOT transitive! Spoke-A <-> Hub <-> Spoke-B needs Firewall/NVA + UDR!",
      "hints": [
        "Goal: Running 'python3 /tmp/pg-p2/hub-spoke-check.py' must exit 0 and print 'HUB_SPOKE_ZERO_OVERLAP'.",
        "cat >/tmp/pg-p2/hub-spoke-check.py <<'PY'\nimport ipaddress\nnets = [ipaddress.ip_network(c) for c in ['10.0.0.0/16','10.1.0.0/16','10.2.0.0/16']]\nassert not any(nets[i].overlaps(nets[j]) for i in range(len(nets)) for j in range(i+1,len(nets)))\nprint('HUB_SPOKE_ZERO_OVERLAP')\nPY",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/hub-spoke-check.py <<'PY'\nimport ipaddress\nvnets = {\"hub\": \"10.10.0.0/16\", \"spoke-a\": \"10.20.0.0/16\", \"spoke-b\": \"10.30.0.0/16\"}\nnets = {k: ipaddress.ip_network(v) for k, v in vnets.items()}\nkeys = list(nets.keys())\nfor i in range(len(keys)):\n    for j in range(i+1, len(keys)):\n        assert not nets[keys[i]].overlaps(nets[keys[j]]), f\"OVERLAP {keys[i]} vs {keys[j]}\"\nprint(\"HUB_SPOKE_ZERO_OVERLAP\")\nPY\npython3 /tmp/pg-p2/hub-spoke-check.py"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/hub-spoke-check.py <<'PY'\nimport ipaddress\nvnets = {\"hub\": \"10.10.0.0/16\", \"spoke-a\": \"10.20.0.0/16\", \"spoke-b\": \"10.30.0.0/16\"}\nnets = {k: ipaddress.ip_network(v) for k, v in vnets.items()}\nkeys = list(nets.keys())\nfor i in range(len(keys)):\n    for j in range(i+1, len(keys)):\n        assert not nets[keys[i]].overlaps(nets[keys[j]]), f\"OVERLAP {keys[i]} vs {keys[j]}\"\nprint(\"HUB_SPOKE_ZERO_OVERLAP\")\nPY\npython3 /tmp/pg-p2/hub-spoke-check.py",
      "flagBreakdown": [
        [
          "Non-Transitive Peering",
          "Spoke-A -> Hub -> Spoke-B fails by default; route via Azure Firewall/NVA + UDR!"
        ],
        [
          "AllowForwardedTraffic",
          "Required on peering link so Hub Firewall can forward traffic from Spoke-A to Spoke-B."
        ],
        [
          "UseRemoteGateways",
          "Spoke flag letting it share Hub's VPN/ExpressRoute Gateway (cuts cost!)."
        ]
      ],
      "checks": [
        {
          "label": "hub-spoke-check.py prints HUB_SPOKE_ZERO_OVERLAP",
          "cmd": "python3 /tmp/pg-p2/hub-spoke-check.py | grep -q 'HUB_SPOKE_ZERO_OVERLAP'",
          "simMatch": [
            "HUB_SPOKE_ZERO_OVERLAP",
            "overlaps"
          ]
        }
      ],
      "concept": {
        "architecture": "[Spoke-A 10.20/16] <-> Peering <-> [Hub 10.10/16 + AzFW/VPN] <-> Peering <-> [Spoke-B 10.30/16]\nUDR on Spoke-A: 10.30.0.0/16 -> Next Hop: Virtual Appliance (Hub Firewall IP)",
        "underTheHood": "Azure System Routes automatically handle intra-VNet and peered traffic. Adding a User-Defined Route (UDR) with a more-specific prefix overrides System Routes!",
        "multiCloud": "Azure Hub-Spoke + AzFW/vWAN ↔ AWS Transit Gateway (TGW). Both VPC Peering and VNet Peering are non-transitive!",
        "secCostTraps": "Egress charges apply across peered VNets ($0.01/GB ingress + $0.01/GB egress in same region — watch chatty microservices!).",
        "interviewPitch": "\"VNet peering is non-transitive, so Spoke-A can't reach Spoke-B directly through the Hub by default. I solve it with User-Defined Routes sending spoke-to-spoke traffic to an Azure Firewall/NVA in the Hub with AllowForwardedTraffic enabled, and validate all VNet CIDRs never overlap.\""
      },
      "simWidget": "cidr"
    },
    {
      "id": "p2_az08",
      "section": "w06",
      "code": "AZ-108",
      "difficulty": "5-YOE Trap",
      "estMinutes": 8,
      "topic": "azure",
      "title": "Project AZ-3: NSG Priority Evaluation & Subnet+NIC Double-Lock",
      "ticketSeverity": "SEV-1 · FIREWALL",
      "scenario": "A web VM allows TCP/443 in its NIC NSG (priority 100), yet users STILL get timeouts! Trace Azure's dual-NSG evaluation order (Subnet NSG AND NIC NSG must BOTH allow inbound!) and author a clean Python NSG rule evaluator verifying lowest-number-wins!",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Write /tmp/pg-p2/nsg-eval.py simulating Azure's double-NSG evaluation: Subnet NSG evaluates ALLOW, then NIC NSG evaluates DENY — proving traffic must pass BOTH NSGs.",
        "Step 3: Print the final verdict string 'FINAL=DROP' when either Subnet NSG or NIC NSG denies the packet.",
        "Step 4: Run 'python3 /tmp/pg-p2/nsg-eval.py' to verify it prints 'FINAL=DROP', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/nsg-eval.py && echo 'READY: Build NSG dual-evaluation simulator in Python.'",
      "resetCmd": "rm -f /tmp/pg-p2/nsg-eval.py && echo 'RESET: Removed nsg-eval.py'",
      "starterCmd": "# Inbound: Subnet NSG checked FIRST -> then NIC NSG. Outbound: NIC FIRST -> then Subnet!",
      "hints": [
        "Goal: Running 'python3 /tmp/pg-p2/nsg-eval.py' must exit 0 and print 'FINAL=DROP'.",
        "cat >/tmp/pg-p2/nsg-eval.py <<'PY'\nsubnet_action, nic_action = 'ALLOW', 'DENY'\nprint('FINAL=' + ('ALLOW' if subnet_action=='ALLOW' and nic_action=='ALLOW' else 'DROP'))\nPY",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/nsg-eval.py <<'PY'\ndef eval_nsg(rules, port):\n    for prio, action, ports in sorted(rules, key=lambda r: r[0]):\n        if port in ports or \"*\" in ports:\n            return action, prio\n    return \"Deny\", 65500\n\nsubnet_in = [(120, \"Deny\", {443}), (200, \"Allow\", {443})]\nnic_in    = [(100, \"Allow\", {443})]\ns_act, s_p = eval_nsg(subnet_in, 443)\nn_act, n_p = eval_nsg(nic_in, 443)\nresult = \"ALLOW\" if (s_act == \"Allow\" and n_act == \"Allow\") else \"DROP\"\nprint(f\"SUBNET={s_act}(p{s_p}) NIC={n_act}(p{n_p}) => FINAL={result}\")\nPY\npython3 /tmp/pg-p2/nsg-eval.py"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/nsg-eval.py <<'PY'\ndef eval_nsg(rules, port):\n    for prio, action, ports in sorted(rules, key=lambda r: r[0]):\n        if port in ports or \"*\" in ports:\n            return action, prio\n    return \"Deny\", 65500\n\nsubnet_in = [(120, \"Deny\", {443}), (200, \"Allow\", {443})]\nnic_in    = [(100, \"Allow\", {443})]\ns_act, s_p = eval_nsg(subnet_in, 443)\nn_act, n_p = eval_nsg(nic_in, 443)\nresult = \"ALLOW\" if (s_act == \"Allow\" and n_act == \"Allow\") else \"DROP\"\nprint(f\"SUBNET={s_act}(p{s_p}) NIC={n_act}(p{n_p}) => FINAL={result}\")\nPY\npython3 /tmp/pg-p2/nsg-eval.py",
      "flagBreakdown": [
        [
          "Inbound order",
          "Subnet NSG FIRST -> then VM NIC NSG. BOTH must Allow!"
        ],
        [
          "Outbound order",
          "VM NIC NSG FIRST -> then Subnet NSG. BOTH must Allow!"
        ],
        [
          "Priority 100..4096",
          "First match wins; lowest number wins! Default DenyAllInbound = 65500."
        ],
        [
          "ASG (App Security Groups)",
          "Groups VMs logically (Web/App/DB) inside NSG rules — zero brittle IP lists!"
        ]
      ],
      "checks": [
        {
          "label": "nsg-eval.py runs & prints FINAL=DROP",
          "cmd": "python3 /tmp/pg-p2/nsg-eval.py | grep -q 'FINAL=DROP'",
          "simMatch": [
            "FINAL=DROP",
            "nsg-eval"
          ]
        }
      ],
      "concept": {
        "architecture": "Inbound:  Internet -> [Subnet NSG] -> [NIC NSG] -> VM\nOutbound: VM -> [NIC NSG] -> [Subnet NSG] -> Internet\n(Default rules: 65000 AllowVnetInBound · 65001 AllowAzureLoadBalancerInBound · 65500 DenyAllInBound)",
        "underTheHood": "Always use 'Effective Security Rules' / IP Flow Verify in Azure Network Watcher instead of guessing which NSG rule dropped a packet!",
        "multiCloud": "Azure NSG is STATEFUL (like AWS Security Groups, NOT stateless AWS NACLs!). Azure ASG ≈ SG-referencing-SG in AWS.",
        "secCostTraps": "Never expose TCP/22 or TCP/3389 to 0.0.0.0/0 — use Azure Bastion or JIT VM access!",
        "interviewPitch": "\"Azure NSGs are stateful and evaluated at both Subnet and NIC layers — Inbound checks Subnet then NIC, Outbound checks NIC then Subnet, and both must allow with lowest priority number winning. I verify drops fast using Network Watcher IP Flow Verify.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az09",
      "section": "w06",
      "code": "AZ-109",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "azure",
      "title": "Private Endpoint vs Service Endpoint & Private DNS Zone",
      "ticketSeverity": "SEV-2 · SECURITY",
      "scenario": "Compliance demands zero public IP traffic between AKS/VMs and Azure Storage/SQL! Compare Service Endpoint vs Private Endpoint and verify the mandatory Private DNS Zone name for Blob Storage (privatelink.blob.core.windows.net).",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create /tmp/pg-p2/private-link-map.txt comparing Private Endpoint (private IP in subnet, works over VPN/ER) vs Service Endpoint (routes to public IP over Azure backbone).",
        "Step 3: Include the exact Azure Private DNS Zone FQDNs for Blob Storage ('privatelink.blob.core.windows.net') and Key Vault ('privatelink.vaultcore.azure.net').",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/private-link-map.txt && echo 'READY: Map Azure Private Link DNS zones.'",
      "resetCmd": "rm -f /tmp/pg-p2/private-link-map.txt && echo 'RESET: Removed private-link-map.txt'",
      "starterCmd": "# Blob: privatelink.blob.core.windows.net | KV: privatelink.vaultcore.azure.net",
      "hints": [
        "Goal: /tmp/pg-p2/private-link-map.txt must contain both exact DNS zone strings: 'privatelink.blob.core.windows.net' and 'privatelink.vaultcore.azure.net'.",
        "cat >/tmp/pg-p2/private-link-map.txt <<'EOF'\nBlob Storage Private DNS: privatelink.blob.core.windows.net\nKey Vault Private DNS:    privatelink.vaultcore.azure.net\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/private-link-map.txt <<'EOF'\nBlob Storage: privatelink.blob.core.windows.net\nKey Vault:    privatelink.vaultcore.azure.net\nAzure SQL:    privatelink.database.windows.net\nPostgres:     privatelink.postgres.database.azure.com\nACR:          privatelink.azurecr.io\n\nRule: Always link Private DNS Zone to VNet so app resolves to 10.x.x.x private IP (not public!).\nEOF\ncat /tmp/pg-p2/private-link-map.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/private-link-map.txt <<'EOF'\nBlob Storage: privatelink.blob.core.windows.net\nKey Vault:    privatelink.vaultcore.azure.net\nAzure SQL:    privatelink.database.windows.net\nPostgres:     privatelink.postgres.database.azure.com\nACR:          privatelink.azurecr.io\n\nRule: Always link Private DNS Zone to VNet so app resolves to 10.x.x.x private IP (not public!).\nEOF\ncat /tmp/pg-p2/private-link-map.txt",
      "flagBreakdown": [
        [
          "Private Endpoint",
          "Injects private NIC (10.x IP) in your subnet; disables public internet exposure completely."
        ],
        [
          "Service Endpoint",
          "Routes over MS backbone to service PUBLIC IP (no on-prem access, free!)."
        ],
        [
          "Azure NAT Gateway",
          "Gives private subnets predictable static outbound egress IP (solves SNAT port exhaustion!)."
        ]
      ],
      "checks": [
        {
          "label": "Lists privatelink.blob.core.windows.net & vaultcore",
          "cmd": "grep -q 'privatelink.blob.core.windows.net' /tmp/pg-p2/private-link-map.txt && grep -q 'privatelink.vaultcore.azure.net' /tmp/pg-p2/private-link-map.txt",
          "simMatch": [
            "privatelink.blob",
            "vaultcore"
          ]
        }
      ],
      "concept": {
        "architecture": "VM -> DNS Query (myacct.blob.core.windows.net) -> CNAME (privatelink.blob.core.windows.net) -> Private DNS Zone -> 10.20.2.5 (Private NIC!)",
        "underTheHood": "The #1 real-world Private Endpoint failure is forgetting the Private DNS Zone VNet link — apps keep resolving the PUBLIC IP and hit Firewall 403!",
        "multiCloud": "Azure Private Endpoint ↔ AWS PrivateLink Interface Endpoint. Service Endpoint ↔ AWS S3/DynamoDB Gateway Endpoint.",
        "secCostTraps": "Private Endpoint costs ~$7.30/mo + $0.01/GB data — use Service Endpoints for low-risk dev accounts and Private Endpoints for prod/PCI/HIPAA.",
        "interviewPitch": "\"I choose Private Endpoint over Service Endpoint whenever on-prem VPN/ExpressRoute access or zero public-IP exposure is required — and always wire the matching privatelink.* Private DNS Zone linked to our VNets so FQDNs resolve cleanly to private IPs.\""
      },
      "simWidget": "waterfall"
    },
    {
      "id": "p2_az10",
      "section": "w07",
      "code": "AZ-110",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "azure",
      "title": "Azure Traffic Manager Routing vs Front Door / App Gateway",
      "ticketSeverity": "OPS · DNS/LB",
      "scenario": "Users in India and Europe need lowest-latency multi-region routing + instant failover if a region goes dark! Create the Layer-4/7/DNS decision matrix in /tmp/pg-p2/lb-matrix.txt covering ALB/NLB equivalents: Azure LB, App Gateway, Front Door, and Traffic Manager.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create /tmp/pg-p2/lb-matrix.txt comparing Azure's 4 load-balancing services by Layer (L4 vs L7 vs DNS) and Scope (Regional vs Global).",
        "Step 3: Explicitly cover all 4 service names: 'Load Balancer' (Regional L4), 'Application Gateway' (Regional L7 + WAF), 'Front Door' (Global L7 + CDN + WAF), and 'Traffic Manager' (Global DNS).",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/lb-matrix.txt && echo 'READY: Build Azure Load Balancing decision matrix.'",
      "resetCmd": "rm -f /tmp/pg-p2/lb-matrix.txt && echo 'RESET: Removed lb-matrix.txt'",
      "starterCmd": "# Remember: Traffic Manager is DNS-only (never proxies packets — TTL affects failover speed!)",
      "hints": [
        "Goal: /tmp/pg-p2/lb-matrix.txt must mention all 4 exact service names: 'Load Balancer', 'Application Gateway', 'Front Door', and 'Traffic Manager'.",
        "cat >/tmp/pg-p2/lb-matrix.txt <<'EOF'\nAzure Load Balancer: Regional L4 TCP/UDP\nApplication Gateway: Regional L7 HTTP/HTTPS + WAF\nAzure Front Door: Global L7 Anycast + WAF + CDN\nTraffic Manager: Global DNS routing\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/lb-matrix.txt <<'EOF'\nAzure Load Balancer:   L4 (TCP/UDP), Regional  -> AWS NLB\nApplication Gateway:   L7 (HTTP/S),  Regional  -> AWS ALB (+WAF)\nAzure Front Door:      L7 (HTTP/S),  Global    -> AWS CloudFront + WAF\nTraffic Manager:       DNS routing,  Global    -> AWS Route 53 routing\nEOF\ncat /tmp/pg-p2/lb-matrix.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/lb-matrix.txt <<'EOF'\nAzure Load Balancer:   L4 (TCP/UDP), Regional  -> AWS NLB\nApplication Gateway:   L7 (HTTP/S),  Regional  -> AWS ALB (+WAF)\nAzure Front Door:      L7 (HTTP/S),  Global    -> AWS CloudFront + WAF\nTraffic Manager:       DNS routing,  Global    -> AWS Route 53 routing\nEOF\ncat /tmp/pg-p2/lb-matrix.txt",
      "flagBreakdown": [
        [
          "Traffic Manager Modes",
          "Priority (active/passive), Weighted (canary), Performance (lowest latency), Geographic (data residency!)."
        ],
        [
          "Front Door Anycast",
          "Terminates TLS at nearest edge POP globally -> instant failover ignoring client DNS TTL!"
        ]
      ],
      "checks": [
        {
          "label": "lb-matrix.txt covers all 4 Azure LBs",
          "cmd": "grep -qi 'Load Balancer' /tmp/pg-p2/lb-matrix.txt && grep -qi 'Application Gateway' /tmp/pg-p2/lb-matrix.txt && grep -qi 'Front Door' /tmp/pg-p2/lb-matrix.txt && grep -qi 'Traffic Manager' /tmp/pg-p2/lb-matrix.txt",
          "simMatch": [
            "Front Door",
            "Traffic Manager"
          ]
        }
      ],
      "concept": {
        "architecture": "Global HTTP/WAF -> Front Door (Anycast Edge) -> Regional App Gateway (L7 + Path/TLS) -> Backend Pool / AKS",
        "underTheHood": "Traffic Manager returns DNS records only — clients talk directly to backend IPs, so failover speed is limited by DNS TTL caching!",
        "multiCloud": "LB ↔ NLB · AppGW ↔ ALB · Front Door ↔ CloudFront+WAF · Traffic Manager ↔ Route 53.",
        "secCostTraps": "Use Front Door WAF at edge to drop DDoS/SQLi traffic before it hits your VNet.",
        "interviewPitch": "\"I pick Azure Front Door for global HTTP failover and edge WAF because Anycast ignores DNS TTL caching; Traffic Manager for global non-HTTP DNS routing; App Gateway for regional L7 path routing; and Azure Load Balancer for low-latency regional TCP/UDP.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az11",
      "section": "w07",
      "code": "AZ-111",
      "difficulty": "SRE",
      "estMinutes": 8,
      "topic": "azure",
      "title": "Azure Monitor KQL Alert: Catch 5xx Surge & High CPU VM",
      "ticketSeverity": "SEV-2 · OBS",
      "scenario": "On-call needs Kusto Query Language (KQL) queries inside Log Analytics Workspace to pinpoint VMs with >85% CPU over the last 1 hour AND top 5 HTTP 5xx endpoints! Author and validate both KQL queries.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create /tmp/pg-p2/alerts.kql with TWO Azure Monitor KQL queries.",
        "Step 3: Query 1: Query the 'Perf' table over 'ago(1h)' using 'summarize' to detect VMs with average CPU > 85%.",
        "Step 4: Query 2: Query App/HTTP logs filtering status >= '500' and returning the 'top 5' failing endpoints, then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/alerts.kql && echo 'READY: Author Azure Monitor KQL alert queries.'",
      "resetCmd": "rm -f /tmp/pg-p2/alerts.kql && echo 'RESET: Removed alerts.kql'",
      "starterCmd": "// KQL syntax: Table | where ... | summarize ... by ... | order by ...",
      "hints": [
        "Goal: /tmp/pg-p2/alerts.kql must contain 'Perf', 'ago(1h)', 'summarize', '500', and 'top 5'.",
        "cat >/tmp/pg-p2/alerts.kql <<'EOF'\nPerf | where TimeGenerated > ago(1h) and CounterName == \"% Processor Time\" | summarize AvgCPU=avg(CounterValue) by Computer | where AvgCPU > 85\nAppRequests | where TimeGenerated > ago(1h) and toint(ResultCode) >= 500 | summarize Errors=count() by Name | top 5 by Errors desc\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/alerts.kql <<'EOF'\n// 1. VMs exceeding 85% avg CPU in last 1h\nPerf\n| where TimeGenerated > ago(1h)\n| where ObjectName == \"Processor\" and CounterName == \"% Processor Time\" and InstanceName == \"_Total\"\n| summarize AvgCPU = avg(CounterValue) by Computer, bin(TimeGenerated, 5m)\n| where AvgCPU > 85\n| order by AvgCPU desc\n\n// 2. Top HTTP 5xx endpoints\nAzureDiagnostics\n| where TimeGenerated > ago(1h) and httpStatus_d >= 500\n| summarize Errors = count() by requestUri_s\n| top 5 by Errors desc\nEOF\ncat /tmp/pg-p2/alerts.kql"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/alerts.kql <<'EOF'\n// 1. VMs exceeding 85% avg CPU in last 1h\nPerf\n| where TimeGenerated > ago(1h)\n| where ObjectName == \"Processor\" and CounterName == \"% Processor Time\" and InstanceName == \"_Total\"\n| summarize AvgCPU = avg(CounterValue) by Computer, bin(TimeGenerated, 5m)\n| where AvgCPU > 85\n| order by AvgCPU desc\n\n// 2. Top HTTP 5xx endpoints\nAzureDiagnostics\n| where TimeGenerated > ago(1h) and httpStatus_d >= 500\n| summarize Errors = count() by requestUri_s\n| top 5 by Errors desc\nEOF\ncat /tmp/pg-p2/alerts.kql",
      "flagBreakdown": [
        [
          "where TimeGenerated > ago(1h)",
          "Always filter time partition FIRST — drastically speeds queries and shrinks scan cost!"
        ],
        [
          "summarize avg(...) by ..., bin(..., 5m)",
          "Groups metrics into 5-minute buckets per VM."
        ],
        [
          "top 5 by Errors desc",
          "Instant offender ranking during P1 outages."
        ]
      ],
      "checks": [
        {
          "label": "alerts.kql contains Perf CPU query & ago(1h)",
          "cmd": "grep -q 'Perf' /tmp/pg-p2/alerts.kql && grep -q 'ago(1h)' /tmp/pg-p2/alerts.kql && grep -q 'summarize' /tmp/pg-p2/alerts.kql",
          "simMatch": [
            "Perf",
            "summarize"
          ]
        },
        {
          "label": "Contains HTTP 5xx top-5 query",
          "cmd": "grep -q '500' /tmp/pg-p2/alerts.kql && grep -qi 'top 5' /tmp/pg-p2/alerts.kql",
          "simMatch": [
            "500",
            "top 5"
          ]
        }
      ],
      "concept": {
        "architecture": "VMs/AKS/AppGW -> Diagnostic Settings (AMA Agent) -> Log Analytics Workspace -> KQL Queries -> Action Group (Email/Teams/Webhook)",
        "underTheHood": "Azure Monitor distinguishes Metrics (fast numeric time-series, 93d retention) from Logs (Log Analytics KQL, billed per GB ingested!).",
        "multiCloud": "Azure Monitor + KQL ↔ AWS CloudWatch Logs Insights. Action Group ↔ AWS SNS. Log Analytics ↔ Grafana Loki.",
        "secCostTraps": "FinOps Trap: Verbose container/diagnostic logs can easily burn $1,000+/mo in Log Analytics ingestion! Switch noisy tables to Basic Logs tier & filter healthcheck spam.",
        "interviewPitch": "\"I always filter TimeGenerated first in KQL and aggregate with summarize/bin() to keep alerts sharp and low-latency. To prevent surprise Log Analytics bills I drop noisy health-check logs at ingestion and put archive-only logs on Basic Logs tier.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az12",
      "section": "w07",
      "code": "AZ-112",
      "difficulty": "Core",
      "estMinutes": 7,
      "topic": "azure",
      "title": "Backup vs Replication! Recovery Services Vault & Restore Runbook",
      "ticketSeverity": "OPS · DR",
      "scenario": "A ransomware drill demands restoring a wiped VM to 24 hours ago! Distinguish Azure Backup (point-in-time Recovery Services Vault) vs Azure Site Recovery (continuous replication DR) and document the safe restore + RPO/RTO SLA checklist.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create /tmp/pg-p2/dr-runbook.txt comparing Azure Backup (point-in-time recovery, hours RPO) vs Azure Site Recovery (continuous replication, low RPO/RTO regional failover).",
        "Step 3: Include the exact Azure CLI restore subcommand 'restore-disks' ('az backup restore restore-disks ...').",
        "Step 4: Click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/dr-runbook.txt && echo 'READY: Build Azure Backup vs ASR DR runbook.'",
      "resetCmd": "rm -f /tmp/pg-p2/dr-runbook.txt && echo 'RESET: Removed dr-runbook.txt'",
      "starterCmd": "# Remember: Backup = accidental delete/ransomware; ASR = region outage failover!",
      "hints": [
        "Goal: /tmp/pg-p2/dr-runbook.txt must contain 'Backup', 'Site Recovery', and 'restore-disks'.",
        "cat >/tmp/pg-p2/dr-runbook.txt <<'EOF'\nAzure Backup: Point-in-time snapshots (RPO ~24h). Restore: az backup restore restore-disks ...\nAzure Site Recovery (ASR): Continuous cross-region replication (low RPO/RTO failover).\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/dr-runbook.txt <<'EOF'\nAzure Backup (RSV):     Point-in-time restore (ransomware/accidental delete) -> RPO ~24h (or 4h Enhanced)\nAzure Site Recovery:    Continuous block replication (region failover)      -> RPO ~seconds-mins, RTO ~mins\nSoft-Delete (14d):      Protects vault backups from malicious deletion!\nCLI: az backup restore restore-disks --resource-group rg-dr --vault-name rsv-prod --container-name vm-web --item-name vm-web --storage-account saprod --rp-name rp-yesterday\nEOF\ncat /tmp/pg-p2/dr-runbook.txt"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/dr-runbook.txt <<'EOF'\nAzure Backup (RSV):     Point-in-time restore (ransomware/accidental delete) -> RPO ~24h (or 4h Enhanced)\nAzure Site Recovery:    Continuous block replication (region failover)      -> RPO ~seconds-mins, RTO ~mins\nSoft-Delete (14d):      Protects vault backups from malicious deletion!\nCLI: az backup restore restore-disks --resource-group rg-dr --vault-name rsv-prod --container-name vm-web --item-name vm-web --storage-account saprod --rp-name rp-yesterday\nEOF\ncat /tmp/pg-p2/dr-runbook.txt",
      "flagBreakdown": [
        [
          "RPO vs RTO",
          "RPO = max acceptable data LOSS (time); RTO = max acceptable DOWNTIME to recover."
        ],
        [
          "Vault Soft-Delete",
          "Retains deleted backups 14 extra days (must disable + purge before deleting lab vault!)."
        ]
      ],
      "checks": [
        {
          "label": "dr-runbook.txt documents Backup, ASR, RPO/RTO & restore-disks",
          "cmd": "grep -qi 'Backup' /tmp/pg-p2/dr-runbook.txt && grep -qi 'Site Recovery' /tmp/pg-p2/dr-runbook.txt && grep -qi 'restore-disks' /tmp/pg-p2/dr-runbook.txt",
          "simMatch": [
            "Site Recovery",
            "restore-disks"
          ]
        }
      ],
      "concept": {
        "architecture": "Accidental Delete / Ransomware -> Azure Backup (RSV + Soft-Delete + GRS)\nRegion Outage -> Azure Site Recovery (ASR) -> Secondary Region Failover",
        "underTheHood": "An untested backup is NOT a backup! Schedule quarterly restore drills into an isolated VNet and verify app health + DB checksums.",
        "multiCloud": "Azure Backup ↔ AWS Backup. Azure Site Recovery ↔ AWS DRS. Always follow 3-2-1 backup rule (immutable copy!).",
        "secCostTraps": "AZ-104 Cleanup Trap: Deleting a lab Resource Group fails if a Recovery Services Vault still has soft-deleted backups!",
        "interviewPitch": "\"I separate point-in-time Azure Backup (for accidental deletes and ransomware, protected by soft-delete and immutability) from Azure Site Recovery (for low-RPO/RTO regional failover), and validate backups regularly with isolated restore drills.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az13",
      "section": "w08",
      "code": "AZ-113",
      "difficulty": "Core",
      "estMinutes": 6,
      "topic": "azure",
      "title": "FinOps Budget Guardrails & Orphaned Disk/IP Detector Script",
      "ticketSeverity": "SEV-3 · FINOPS",
      "scenario": "Orphaned Managed Disks and idle Public IPs quietly drained $400 last month after VMs were deleted! Write a reusable Bash audit script (/tmp/pg-p2/az-orphan-audit.sh) that detects unattached disks and unassigned Public IPs using az CLI JMESPath queries.",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create an executable Bash script at /tmp/pg-p2/az-orphan-audit.sh using 'az disk list' and 'az network public-ip list'.",
        "Step 3: Include JMESPath filters 'managedBy==null' (unattached disks) and 'ipConfiguration==null' (unassociated public IPs).",
        "Step 4: Run 'chmod +x /tmp/pg-p2/az-orphan-audit.sh && bash -n /tmp/pg-p2/az-orphan-audit.sh', then click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/az-orphan-audit.sh && echo 'READY: Build Azure orphan disk & IP auditor.'",
      "resetCmd": "rm -f /tmp/pg-p2/az-orphan-audit.sh && echo 'RESET: Removed az-orphan-audit.sh'",
      "starterCmd": "# JMESPath filter: --query \"[?managedBy==null].[name,resourceGroup,diskSizeGb]\"",
      "hints": [
        "Goal: /tmp/pg-p2/az-orphan-audit.sh must be executable (+x), pass 'bash -n', and contain both 'managedBy==null' and 'ipConfiguration==null'.",
        "cat >/tmp/pg-p2/az-orphan-audit.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\naz disk list --query \"[?managedBy==null].[name,resourceGroup,diskSizeGb]\" -o table\naz network public-ip list --query \"[?ipConfiguration==null].[name,resourceGroup,ipAddress]\" -o table\nEOF\nchmod +x /tmp/pg-p2/az-orphan-audit.sh",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/az-orphan-audit.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\necho '=== Unattached Managed Disks (Billing Leak!) ==='\naz disk list --query \"[?managedBy==null].[name,resourceGroup,diskSizeGb,sku.name]\" -o table\necho '=== Unassigned Public IPs (Billing Leak!) ==='\naz network public-ip list --query \"[?ipConfiguration==null].[name,resourceGroup,ipAddress]\" -o table\nEOF\nchmod +x /tmp/pg-p2/az-orphan-audit.sh && bash -n /tmp/pg-p2/az-orphan-audit.sh && echo 'ORPHAN_AUDIT_OK'"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/az-orphan-audit.sh <<'EOF'\n#!/usr/bin/env bash\nset -euo pipefail\necho '=== Unattached Managed Disks (Billing Leak!) ==='\naz disk list --query \"[?managedBy==null].[name,resourceGroup,diskSizeGb,sku.name]\" -o table\necho '=== Unassigned Public IPs (Billing Leak!) ==='\naz network public-ip list --query \"[?ipConfiguration==null].[name,resourceGroup,ipAddress]\" -o table\nEOF\nchmod +x /tmp/pg-p2/az-orphan-audit.sh && bash -n /tmp/pg-p2/az-orphan-audit.sh && echo 'ORPHAN_AUDIT_OK'",
      "flagBreakdown": [
        [
          "managedBy==null",
          "JMESPath filter catching Managed Disks detached from every VM."
        ],
        [
          "ipConfiguration==null",
          "Finds static Public IPs sitting idle and billing ~$3.65/mo each."
        ],
        [
          "-o table",
          "Clean human-readable table for weekly Slack/Teams FinOps digests."
        ]
      ],
      "checks": [
        {
          "label": "Executable bash script passes bash -n",
          "cmd": "test -x /tmp/pg-p2/az-orphan-audit.sh && bash -n /tmp/pg-p2/az-orphan-audit.sh",
          "simMatch": [
            "az-orphan-audit"
          ]
        },
        {
          "label": "Queries both managedBy==null and ipConfiguration==null",
          "cmd": "grep -q 'managedBy==null' /tmp/pg-p2/az-orphan-audit.sh && grep -q 'ipConfiguration==null' /tmp/pg-p2/az-orphan-audit.sh",
          "simMatch": [
            "managedBy",
            "ipConfiguration"
          ]
        }
      ],
      "concept": {
        "architecture": "Delete VM -> Leaves Disk + NIC + Public IP! -> Weekly Cron / Azure Logic App -> JMESPath Audit -> Alert/Cleanup",
        "underTheHood": "Azure Budgets send alerts at 50/80/100% forecast — they do NOT automatically delete resources unless wired to an Action Group/Automation Runbook!",
        "multiCloud": "Same script works in AWS via boto3/CLI (--query \"Volumes[?State=='available']\").",
        "secCostTraps": "Always set a $10-$25 budget alert BEFORE creating any cloud lab resource.",
        "interviewPitch": "\"In Azure, deleting a VM often leaves behind unattached Managed Disks and static Public IPs. I run scheduled JMESPath audits for managedBy==null and ipConfiguration==null alongside budget alerts to keep sandbox and production cloud spend lean.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az14",
      "section": "w08",
      "code": "AZ-114",
      "difficulty": "5-YOE Trap",
      "estMinutes": 10,
      "topic": "azure",
      "title": "AZ-104 Exam Drill: ARM Template JSON Schema & What-If Check",
      "ticketSeverity": "EXAM · BICEP/ARM",
      "scenario": "AZ-104 tests reading ARM templates under clock pressure! Author a minimal valid ARM template (/tmp/pg-p2/storage-arm.json) deploying a StorageV2 account with Standard_LRS + HTTPS-only + TLS1_2, and know the difference between Incremental vs Complete mode!",
      "mission": [
        "Step 1: Click 'Setup' (creates /tmp/pg-p2).",
        "Step 2: Create valid ARM Template JSON at /tmp/pg-p2/storage-arm.json with a 'resources' array whose first resource (resources[0]) is a Microsoft.Storage/storageAccounts resource.",
        "Step 3: Inside resources[0].properties, explicitly set: \"supportsHttpsTrafficOnly\": true, \"minimumTlsVersion\": \"TLS1_2\", and \"allowBlobPublicAccess\": false.",
        "Step 4: Validate JSON with python3 and click 'Verify My Fix'."
      ],
      "setupCmd": "mkdir -p /tmp/pg-p2 && rm -f /tmp/pg-p2/storage-arm.json && echo 'READY: Author secure ARM Storage Account template.'",
      "resetCmd": "rm -f /tmp/pg-p2/storage-arm.json && echo 'RESET: Removed storage-arm.json'",
      "starterCmd": "# Remember: Incremental keeps existing RG resources; Complete DELETES unlisted resources!",
      "hints": [
        "Goal: Valid JSON at /tmp/pg-p2/storage-arm.json with resources[0].properties setting supportsHttpsTrafficOnly=true, minimumTlsVersion='TLS1_2', and allowBlobPublicAccess=false.",
        "cat >/tmp/pg-p2/storage-arm.json <<'EOF'\n{\"$schema\":\"https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#\",\"contentVersion\":\"1.0.0.0\",\"resources\":[{\"type\":\"Microsoft.Storage/storageAccounts\",\"apiVersion\":\"2023-01-01\",\"name\":\"stlabdemo01\",\"location\":\"eastus\",\"sku\":{\"name\":\"Standard_LRS\"},\"kind\":\"StorageV2\",\"properties\":{\"supportsHttpsTrafficOnly\":true,\"minimumTlsVersion\":\"TLS1_2\",\"allowBlobPublicAccess\":false}}]}\nEOF",
        "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/storage-arm.json <<'EOF'\n{\n  \"$schema\": \"https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#\",\n  \"contentVersion\": \"1.0.0.0\",\n  \"parameters\": {\n    \"saName\": { \"type\": \"string\", \"minLength\": 3, \"maxLength\": 24 }\n  },\n  \"resources\": [\n    {\n      \"type\": \"Microsoft.Storage/storageAccounts\",\n      \"apiVersion\": \"2023-05-01\",\n      \"name\": \"[parameters('saName')]\",\n      \"location\": \"[resourceGroup().location]\",\n      \"sku\": { \"name\": \"Standard_LRS\" },\n      \"kind\": \"StorageV2\",\n      \"properties\": {\n        \"supportsHttpsTrafficOnly\": true,\n        \"minimumTlsVersion\": \"TLS1_2\",\n        \"allowBlobPublicAccess\": false\n      }\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/storage-arm.json\")); p=d[\"resources\"][0][\"properties\"]; assert p[\"supportsHttpsTrafficOnly\"] and p[\"minimumTlsVersion\"]==\"TLS1_2\" and not p[\"allowBlobPublicAccess\"]; print(\"ARM_SECURE_OK\")'\n# Preview safely: az deployment group what-if -g rg-lab --template-file /tmp/pg-p2/storage-arm.json"
      ],
      "solutionCmd": "mkdir -p /tmp/pg-p2\ncat >/tmp/pg-p2/storage-arm.json <<'EOF'\n{\n  \"$schema\": \"https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#\",\n  \"contentVersion\": \"1.0.0.0\",\n  \"parameters\": {\n    \"saName\": { \"type\": \"string\", \"minLength\": 3, \"maxLength\": 24 }\n  },\n  \"resources\": [\n    {\n      \"type\": \"Microsoft.Storage/storageAccounts\",\n      \"apiVersion\": \"2023-05-01\",\n      \"name\": \"[parameters('saName')]\",\n      \"location\": \"[resourceGroup().location]\",\n      \"sku\": { \"name\": \"Standard_LRS\" },\n      \"kind\": \"StorageV2\",\n      \"properties\": {\n        \"supportsHttpsTrafficOnly\": true,\n        \"minimumTlsVersion\": \"TLS1_2\",\n        \"allowBlobPublicAccess\": false\n      }\n    }\n  ]\n}\nEOF\npython3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/storage-arm.json\")); p=d[\"resources\"][0][\"properties\"]; assert p[\"supportsHttpsTrafficOnly\"] and p[\"minimumTlsVersion\"]==\"TLS1_2\" and not p[\"allowBlobPublicAccess\"]; print(\"ARM_SECURE_OK\")'\n# Preview safely: az deployment group what-if -g rg-lab --template-file /tmp/pg-p2/storage-arm.json",
      "flagBreakdown": [
        [
          "az deployment group what-if",
          "Terraform-plan equivalent previewing creates/modifies/deletes before apply!"
        ],
        [
          "Incremental vs Complete",
          "Complete mode wipes unlisted resources in the RG — dangerous in prod!"
        ],
        [
          "allowBlobPublicAccess: false",
          "Blocks accidental anonymous public blob buckets at creation."
        ]
      ],
      "checks": [
        {
          "label": "Valid ARM JSON with HTTPS, TLS1_2 & no public blob",
          "cmd": "python3 -c 'import json; d=json.load(open(\"/tmp/pg-p2/storage-arm.json\")); p=d[\"resources\"][0][\"properties\"]; assert p[\"supportsHttpsTrafficOnly\"] and p[\"minimumTlsVersion\"]==\"TLS1_2\" and not p[\"allowBlobPublicAccess\"]'",
          "simMatch": [
            "storage-arm",
            "TLS1_2"
          ]
        }
      ],
      "concept": {
        "architecture": "Bicep (clean DSL) -> Compiles to ARM JSON -> az deployment group what-if -> Incremental Apply",
        "underTheHood": "Storage account names must be globally unique, 3-24 chars, lowercase alphanumeric only (no hyphens!).",
        "multiCloud": "ARM/Bicep ↔ AWS CloudFormation/CDK. For multi-cloud IaC we use Terraform (Phase 8!).",
        "secCostTraps": "Use Bicep/Terraform in real projects; never run Complete mode against a shared production Resource Group!",
        "interviewPitch": "\"I enforce secure defaults in ARM/Bicep — HTTPS only, TLS 1.2 minimum, and public blob access disabled — preview every change with what-if, and keep deployments Incremental so unlisted resources are never wiped accidentally.\""
      },
      "simWidget": "none"
    },
    {
      "id": "p2_az15",
      "section": "w08",
      "code": "AZ-115",
      "difficulty": "Core",
      "estMinutes": 5,
      "topic": "azure",
      "title": "Phase 2 Cleanup Sweep ($0.00 Azure Bill + Local Temp Clean)",
      "ticketSeverity": "OPS · SWEEP",
      "scenario": "After finishing AZ-104 exam prep, delete every lab Resource Group cleanly (with locks/soft-deleted vaults checklist!) and wipe /tmp/pg-p2 so both your Azure bill and WSL2 stay spotless.",
      "mission": [
        "Step 1: Verify zero lingering Azure lab Resource Groups if logged in ('az group list -o table').",
        "Step 2: Remove the local Phase 2 scratch folder with 'rm -rf /tmp/pg-p2'.",
        "Step 3: Confirm /tmp/pg-p2 no longer exists and click 'Verify My Fix'."
      ],
      "setupCmd": "echo 'AUDIT READY: Clean /tmp/pg-p2 and confirm zero lab RGs left running!'",
      "resetCmd": "echo 'Cleanup step.'",
      "starterCmd": "ls -la /tmp/pg-p2 2>/dev/null || echo 'Already clean!'",
      "hints": [
        "Goal: Delete /tmp/pg-p2 cleanly so 'test ! -e /tmp/pg-p2' passes.",
        "rm -rf /tmp/pg-p2 && ls -la /tmp/pg-p2 2>&1 || echo CLEAN",
        "# for rg in rg-az1 rg-az2 rg-az3 rg-az4-demo rg-appsvc-demo; do az group delete -n \"$rg\" --yes --no-wait || true; done\nrm -rf /tmp/pg-p2\necho 'P2_CLEAN_OK'"
      ],
      "solutionCmd": "# Live Azure teardown (run ONLY for lab RGs!):\n# for rg in rg-az1 rg-az2 rg-az3 rg-az4-demo rg-appsvc-demo; do az group delete -n \"$rg\" --yes --no-wait || true; done\nrm -rf /tmp/pg-p2\necho 'P2_CLEAN_OK'",
      "flagBreakdown": [
        [
          "az group delete --yes --no-wait",
          "Deletes entire Resource Group asynchronously so zero resources keep billing."
        ],
        [
          "rm -rf /tmp/pg-p2",
          "Removes disposable local Phase 2 playground JSON/scripts."
        ]
      ],
      "checks": [
        {
          "label": "Local /tmp/pg-p2 directory removed",
          "cmd": "test ! -e /tmp/pg-p2",
          "simMatch": [
            "rm -rf",
            "pg-p2"
          ]
        }
      ],
      "concept": {
        "architecture": "Nightly 09:55 AM Teardown Habit -> az group delete --yes --no-wait -> Cost Management Check = $0.00!",
        "underTheHood": "Resource Groups give Azure a huge cleanup advantage over AWS — one command removes VNet, NICs, disks, IPs, and VMs atomically.",
        "multiCloud": "In AWS (Phase 5) always use Terraform destroy or tagging + aws-nuke to achieve the same spotless teardown.",
        "secCostTraps": "Wait 24h and verify Cost Management shows zero running meters after finishing any cloud sprint!",
        "interviewPitch": "\"I isolate every cloud lab inside its own Resource Group so nightly teardown is a single az group delete --no-wait, keeping cloud sandbox costs near zero.\""
      },
      "simWidget": "none"
    }
  ]
};
