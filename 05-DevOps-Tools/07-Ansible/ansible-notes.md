# Ansible (Agentless Configuration, Idempotency & Roles) — Deep Field Manual

> **Week:** `W29` (22h) · **Domain:** IaC & Config / Fleet Hardening, Patching & OS Automation

### Definition & Analogy
**Ansible** is an **agentless** configuration management & automation engine communicating over standard **SSH (Linux)** or **WinRM (Windows)**. It pushes small Python modules, executes them to reach desired state, and deletes them. **Analogy:** A **smart thermostat set to `22°C`** — running it **1 time or 100 times** keeps the room at `22°C` without turning the heater back on (**idempotency!**).

![Ansible Agentless Config Management & Idempotency](images/ansible-agentless-idempotency.png)

### Production Idempotent Role Playbook (Copy-Paste Ready!)
```yaml
---
- name: Harden Nginx web fleet (rolling 25% batch!)
  hosts: tag_Role_web
  become: true
  serial: "25%"                 # Canary/rolling safety — never reboot 100% at once!
  max_fail_percentage: 10
  tasks:
    - name: Install Nginx
      ansible.builtin.apt:
        name: nginx
        state: present
        update_cache: true
        cache_valid_time: 3600

    - name: Deploy hardened nginx config
      ansible.builtin.template:
        src: nginx.conf.j2
        dest: /etc/nginx/nginx.conf
        validate: "nginx -t -c %s"   # Validates syntax BEFORE replacing!
      notify: Reload Nginx           # Runs handler ONLY if file changed!

  handlers:
    - name: Reload Nginx
      ansible.builtin.service:
        name: nginx
        state: reloaded
```
```bash
ansible-playbook site.yml -i aws_ec2.yml --check --diff --limit web  # Safe dry-run!
ansible-vault encrypt group_vars/prod/vault.yml                      # AES-256 secrets!
ansible-lint site.yml                                                # Catch bad shell tasks!
```

### Multi-Cloud & Golden Rules
- **Terraform vs Ansible:** Terraform **provisions cloud infra** (`VPC, EC2, RDS, EKS`); Ansible **configures inside OS** (packages, `sshd`, sysctl, patching, CIS hardening) — or combine Terraform + Packer golden images for immutable fleets!
- **Dynamic Inventory (`aws_ec2` / `azure_rm`):** Never hardcode drifting IP lists in `hosts.ini` — query live cloud tags!
- **Avoid `shell:` / `command:` unless wrapped with `creates:` / `changed_when:`** so playbooks stay truly idempotent!

### 2 Real-World Incident Playbooks
1. **Bad Config Reloaded All 40 Web Servers Simultaneously (Total Outage!):** Added `validate: "nginx -t -c %s"` on template + `serial: "25%"` + `max_fail_percentage: 10` so a typo stops on batch 1!
2. **Playbook Broke Prod Secrets Committed in Plaintext:** Encrypted secrets immediately with **`ansible-vault`**, rotated exposed creds, and added `gitleaks` CI check!

### 5 Senior 5-YOE Interview Q&As
1. **What does idempotency mean in Ansible?** Applying the same playbook multiple times produces the **exact same desired state** with zero unintended side effects (`changed=0` on the second run).
2. **Terraform vs Ansible — when use both?** Terraform owns **immutable cloud infrastructure** (tracks `.tfstate`); Ansible owns **OS/software configuration, patching, & day-2 runbooks** (agentless over SSH).
3. **Why use `handlers:` instead of putting a `service: restarted` task directly?** Handlers fire **only** when notified by a task that actually *changed* something — preventing needless production restarts!
4. **How do you safely roll out OS updates across 100 prod servers?** Combine **dynamic inventory**, `--check --diff` dry-run in staging, **`serial: 10%`**, `max_fail_percentage: 0`, and pre/post health-check tasks!
5. **How do you make Ansible fast at scale (500+ hosts)?** Enable **SSH pipelining (`pipelining = True`)**, ControlPersist multiplexing, `forks = 25–50`, fact caching (Redis/JSON), or switch to **Ansible Automation Platform / AWX**.
