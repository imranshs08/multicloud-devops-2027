# Apache Maven (Build Lifecycle, `pom.xml` & `.m2` Cache) — Deep Field Manual

> **Week:** `W24` (6h) · **Domain:** SCM & CI/CD / Java Enterprise Build & Artifact Hygiene

### Definition & Analogy
**Apache Maven** is a declarative Java build & dependency manager driven by **`pom.xml`** (*Project Object Model*) and a fixed **lifecycle** (`validate → compile → test → package → verify → install → deploy`). **Analogy:** A **restaurant recipe + central pantry** — `pom.xml` lists exact ingredient brands/versions, `.m2/` is your kitchen pantry cache, and ordering `package` automatically preps (`validate`), cooks (`compile`), and taste-tests (`test`) first!

![Apache Maven Build Lifecycle, pom.xml & .m2 Repository](images/maven-lifecycle-m2.png)

### Essential Commands & Troubleshooting
```bash
mvn -B clean verify                       # Batch mode (clean CI logs!)
mvn -B clean package -DskipTests          # Compiles tests, skips execution
mvn dependency:tree -Dverbose             # Find conflicting transitive JARs!
mvn versions:display-dependency-updates   # Audit outdated dependencies
mvn -o package                            # Offline mode (uses cached ~/.m2)
```

### Multi-Cloud, Docker & CI Bridge
- **Multi-stage Java Dockerfile:** Copy `pom.xml` + run `mvn dependency:go-offline` **before** `COPY src/` so dependency layers stay cached!
- **SNAPSHOT vs RELEASE:** `1.2.0-SNAPSHOT` is mutable (dev integration — Maven re-fetches daily); `1.2.0` is **immutable** (prod releases pushed to Nexus / Artifactory / AWS CodeArtifact!).
- **Multi-Module Parent POM:** Centralize dependency versions inside `<dependencyManagement>` so 15 microservices never clash on incompatible Spring/Jackson/Log4j versions!

### 2 Real-World Incident Playbooks
1. **Production Crashes With `NoSuchMethodError` After Minor Dependency Bump:** Two transitive deps pulled different versions of the same library. Run `mvn dependency:tree -Dverbose`, pin the single right version in `<dependencyManagement>`, and add `maven-enforcer-plugin` (`dependencyConvergence`).
2. **Release Pipeline Accidentally Overwrote Production Artifact:** Someone tagged a non-`SNAPSHOT` version twice! Lock Nexus/Artifactory release repos to **"Disable redeploy"** (immutable releases!).

### 5 Senior 5-YOE Interview Q&As
1. **Difference between `mvn package`, `mvn install`, and `mvn deploy`?** `package` builds JAR/WAR in `target/`; `install` copies it to local `~/.m2/repository`; `deploy` publishes it to the remote team registry (Nexus/Artifactory/CodeArtifact).
2. **`-DskipTests` vs `-Dmaven.test.skip=true`?** `-DskipTests` still *compiles* test classes (catches broken test signatures!); `-Dmaven.test.skip=true` skips both compiling and running.
3. **Why is `SNAPSHOT` banned in production?** It's mutable — rebuilding the same commit tomorrow can pull a different JAR, breaking reproducibility and incident rollbacks.
4. **How do you make Maven CI builds 5× faster?** Cache `~/.m2/repository` keyed on `pom.xml` hash, run `mvn -B -T 1C` (parallel multi-core build), and use BuildKit cache mounts in Docker.
5. **What is `pom.xml` `<scope>provided</scope>` vs `<scope>test</scope>`?** `test` (JUnit) is only on test classpath; `provided` (Servlet API) is needed to compile but supplied by the runtime container (not bundled into the artifact).
