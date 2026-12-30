# Jenkins (Controller / Ephemeral Agents, Declarative & Shared Libs) — Deep Field Manual

> **Week:** `W27` (14h) · **Domain:** SCM & CI/CD / Enterprise Java & Legacy CI Automation

### Definition & Analogy
**Jenkins** is an extensible open-source CI/CD orchestrator built on a **Controller + Agent** architecture. **Analogy:** A **construction dispatcher (`Controller`)** sitting safely behind bulletproof glass (`numExecutors = 0`) assigning tasks to **disposable field crews (`Ephemeral K8s/Docker Agents`)** who build the house and clean up every trace afterward!

![Jenkins Controller / Ephemeral Agents & Declarative Pipeline](images/jenkins-agents-pipeline.png)

### Production Declarative `Jenkinsfile` (Copy-Paste Ready!)
```groovy
@Library('org-ci-shared-lib@v2') _

pipeline {
  agent { kubernetes { yamlFile 'ci/agent-pod.yaml' } }
  options { timeout(time: 20, unit: 'MINUTES'); disableConcurrentBuilds() }
  stages {
    stage('Build & Test') {
      steps { sh 'mvn -B clean verify' }
      post { always { junit 'target/surefire-reports/*.xml' } }
    }
    stage('Scan & Push') {
      when { branch 'main' }
      steps {
        withCredentials([string(credentialsId: 'registry-token', variable: 'REG_TOK')]) {
          sh 'trivy fs --severity HIGH,CRITICAL --exit-code 1 .'
          sh 'echo "$REG_TOK" | docker login ghcr.io -u ci --password-stdin'
        }
      }
    }
  }
  post {
    failure { echo 'Notify Slack / PagerDuty with ${env.BUILD_URL}' }
    always  { cleanWs() }
  }
}
```

### Multi-Cloud, Security & Backup
- **Always set Built-In Node Executors = `0`!** Otherwise any Groovy script executes directly on the Controller holding all encrypted credentials.
- **Single-quoted `sh 'echo $SEC'`** prevents Groovy from printing raw secret strings in console logs!
- **JCasC (*Jenkins Configuration as Code*):** Version-control plugins, clouds & credentials config; back up `$JENKINS_HOME` (`jobs/`, `secrets/`, `config.xml`) to S3/Blob nightly!

### 2 Real-World Incident Playbooks
1. **Controller Out-of-Memory (`HeapSpace`) Every Monday Morning:** Builds were accidentally running on the built-in node + 5-year build logs piled up! Moved all jobs to **K8s ephemeral agents** + added `buildDiscarder(logRotator(numToKeepStr: '30'))`.
2. **Plugin Upgrade Broke 40 Jobs Overnight:** Snapshot `$JENKINS_HOME` before upgrades, test plugin bumps in staging via **JCasC**, and pin exact plugin versions in `plugins.txt`.

### 5 Senior 5-YOE Interview Q&As
1. **Why set `numExecutors = 0` on Jenkins Controller?** Running jobs on the controller risks OOM crashes, workspace exhaustion, and credential/disk compromise from untrusted build code.
2. **Declarative vs Scripted pipelines?** Declarative (`pipeline {}`) is standardized, validates syntax upfront, and gives clean `when`, `post`, and `options` blocks — preferred for 95% of orgs.
3. **Why use Shared Libraries?** Centralizes build/scan/deploy logic in one audited Git repo (`vars/*.groovy`) so 50+ microservices stay DRY and enforce security gates consistently.
4. **How do you prevent secrets from leaking in `Jenkinsfile`?** Bind via `withCredentials`, use **single quotes** (`sh '...'`) so the shell reads env vars instead of Groovy interpolating them, and enable credential masking.
5. **How does Jenkins scale cleanly on Kubernetes?** The **Kubernetes Plugin** spins up ephemeral multi-container Pods (`jnlp` + `maven` + `trivy` + `terraform`) per build and terminates them immediately when finished.
