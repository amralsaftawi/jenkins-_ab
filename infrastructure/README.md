# Jenkins Agent Docker Infrastructure

This directory contains custom Docker images for the Jenkins agents used in the MiniInventory CI/CD lab.

## Lab Context

- The Jenkins Controller is already running in Docker (separate container) and is **not** managed here.
- All Jenkins containers run on the same Docker host and communicate over an existing Docker bridge network: `jenkins-net`.
- Agents connect to the controller using **inbound WebSocket** connections.
- The application under test/build is **MiniInventory** (ASP.NET Core, .NET 10).

## Agent Images

| Agent | Image tag (example) | Purpose | Tools installed (in addition to base image) |
|---|---|---|---|
| Build Agent | `mini-inventory-build-agent:dotnet10` | Build/publish the ASP.NET Core app | Git, .NET 10 SDK (`dotnet-sdk-10.0`) |
| Test Agent | `mini-inventory-test-agent:dotnet10` | Run automated xUnit tests | Git, .NET 10 SDK (`dotnet-sdk-10.0`) |
| Deploy Agent | `mini-inventory-deploy-agent:latest` | Run deployment/Docker commands | Git, Docker CLI (`docker-ce-cli`), Docker Compose plugin (`docker-compose-plugin`) |

**Base image (all agents):** `jenkins/inbound-agent:jdk21`  
This base image already provides Java 21 and the Jenkins inbound-agent runtime (remoting/WebSocket agent process). The base is Debian 13 (Trixie) compatible.

### Why separate agents/tools?

- **Build Agent** needs the .NET SDK to restore, compile, and publish. It does not need Docker.
- **Test Agent** needs the .NET SDK to run the xUnit test suite (`dotnet test`). It does not need Docker.
- **Deploy Agent** needs Docker tooling to run deployment commands against Docker-based environments. It does **not** need the .NET SDK and does **not** run the Docker Engine.

## Why Custom Docker Images (not manual installs in running containers)

- **Reproducible:** the same Dockerfile always produces the same toolset.
- **Fast startup:** tools are preinstalled; no repeated `apt-get`/SDK setup on every container start.
- **Immutable/auditable:** image definitions are versioned in source control.
- **Consistent across team/CI:** avoids "works on my agent" drift.
- **Disposable containers:** agents can be replaced safely without losing required tooling.

Manual installation inside a running container is ephemeral, error-prone, and hard to track.

## Dockerfile vs Docker Image vs Container

- **Dockerfile:** the text recipe (instructions) that defines how to build an image.
- **Docker image:** the immutable, layered artifact built from a Dockerfile (a packaged filesystem + metadata).
- **Container:** a running (or stopped) instance of an image with its own writable layer and runtime configuration (env vars, network, mounts, etc.).

## Dockerfile Design Notes

All three Dockerfiles:

- Start from `jenkins/inbound-agent:jdk21`.
- Install packages from official/trusted repositories (Microsoft for .NET, Docker for Docker CLI).
- Use `USER root` only for package installation, then return to `USER jenkins`.
- Clean apt caches (`apt-get clean` and remove `/var/lib/apt/lists/*`).
- Do **not** hardcode Jenkins URL/agent name/secret/connection settings.
- Do **not** embed credentials.
- Do **not** override the base image `ENTRYPOINT`/`CMD` (the Jenkins inbound-agent entrypoint is preserved).

## Build Commands

Run from the repository root:

```bash
docker build -t mini-inventory-build-agent:dotnet10 ./infrastructure/build-agent

docker build -t mini-inventory-test-agent:dotnet10 ./infrastructure/test-agent

docker build -t mini-inventory-deploy-agent:latest ./infrastructure/deploy-agent
```

## Verify Installed Tools

Use these commands to verify the built images (runs a command inside a container; no Jenkins connection required for the tool checks):

### Build Agent

```bash
docker run --rm --entrypoint java mini-inventory-build-agent:dotnet10 -version
docker run --rm --entrypoint git mini-inventory-build-agent:dotnet10 --version
docker run --rm --entrypoint dotnet mini-inventory-build-agent:dotnet10 --info
```

### Test Agent

```bash
docker run --rm --entrypoint java mini-inventory-test-agent:dotnet10 -version
docker run --rm --entrypoint git mini-inventory-test-agent:dotnet10 --version
docker run --rm --entrypoint dotnet mini-inventory-test-agent:dotnet10 --info
```

### Deploy Agent

```bash
docker run --rm --entrypoint java mini-inventory-deploy-agent:latest -version
docker run --rm --entrypoint git mini-inventory-deploy-agent:latest --version
docker run --rm --entrypoint docker mini-inventory-deploy-agent:latest --version
docker run --rm --entrypoint docker mini-inventory-deploy-agent:latest compose version
```

### Verify Jenkins agent entrypoint / default user

The images should keep the base inbound-agent entrypoint and default to the `jenkins` user:

```bash
docker image inspect mini-inventory-build-agent:dotnet10 --format 'User={{.Config.User}} Entrypoint={{.Config.Entrypoint}} Cmd={{.Config.Cmd}}'
docker image inspect mini-inventory-test-agent:dotnet10 --format 'User={{.Config.User}} Entrypoint={{.Config.Entrypoint}} Cmd={{.Config.Cmd}}'
docker image inspect mini-inventory-deploy-agent:latest --format 'User={{.Config.User}} Entrypoint={{.Config.Entrypoint}} Cmd={{.Config.Cmd}}'
```

Expected: `User=jenkins` (or inherited as the jenkins user) and the inbound-agent entrypoint/cmd from the base image.

## Runtime Configuration (Examples)

> **Do not copy real secrets into files or images.** Use Jenkins-provided agent secrets as placeholders below.

These examples connect agents to the existing Jenkins Controller over the existing `jenkins-net` Docker network using WebSocket inbound-agent mode.

Common environment variables:

- `JENKINS_URL` — Jenkins controller URL (`http://jenkins:8080` in this lab; `jenkins` is the controller container name on `jenkins-net`)
- `JENKINS_AGENT_NAME` — agent name configured in Jenkins
- `JENKINS_SECRET` — agent secret from Jenkins (**placeholder only**)
- `JENKINS_WEB_SOCKET=true` — use WebSocket transport
- `JENKINS_AGENT_WORKDIR` — agent work directory (e.g. `/home/jenkins/agent`)

### Build Agent (example)

```bash
docker run -d \
  --name build-agent \
  --network jenkins-net \
  -e JENKINS_URL=http://jenkins:8080 \
  -e JENKINS_AGENT_NAME=build-agent \
  -e JENKINS_SECRET=<JENKINS_BUILD_AGENT_SECRET> \
  -e JENKINS_WEB_SOCKET=true \
  -e JENKINS_AGENT_WORKDIR=/home/jenkins/agent \
  mini-inventory-build-agent:dotnet10
```

### Test Agent (example)

```bash
docker run -d \
  --name test-agent \
  --network jenkins-net \
  -e JENKINS_URL=http://jenkins:8080 \
  -e JENKINS_AGENT_NAME=test-agent \
  -e JENKINS_SECRET=<JENKINS_TEST_AGENT_SECRET> \
  -e JENKINS_WEB_SOCKET=true \
  -e JENKINS_AGENT_WORKDIR=/home/jenkins/agent \
  mini-inventory-test-agent:dotnet10
```

### Deploy Agent (example, with Docker socket mount)

```bash
docker run -d \
  --name deploy-agent \
  --network jenkins-net \
  -e JENKINS_URL=http://jenkins:8080 \
  -e JENKINS_AGENT_NAME=deploy-agent \
  -e JENKINS_SECRET=<JENKINS_DEPLOY_AGENT_SECRET> \
  -e JENKINS_WEB_SOCKET=true \
  -e JENKINS_AGENT_WORKDIR=/home/jenkins/agent \
  -v /var/run/docker.sock:/var/run/docker.sock \
  mini-inventory-deploy-agent:latest
```

> The socket mount is shown only for the Deploy Agent. Do not mount the Docker socket into Build/Test agents.

#### Docker socket mount: security implications (important)

Mounting `/var/run/docker.sock` gives the container access to the **host Docker daemon API**. This is effectively **root-equivalent control over the Docker host**, because a process with socket access can:

- Start privileged containers, mount any host path, or read/modify host files via bind mounts.
- Stop/remove other containers (including Jenkins itself).
- Pull/run arbitrary images (supply-chain/malware risk).
- Exfiltrate secrets available to other containers or the host filesystem.
- Escalate to host-level compromise.

**Lab-only guidance:**

- Mount the socket **only** into the Deploy Agent (least privilege among agents).
- Do not expose the Docker socket over TCP.
- Do not use this pattern in untrusted/multi-tenant environments without stronger isolation (dedicated VM/runner, rootless Docker, or a controlled API proxy).
- Treat the Deploy Agent as highly trusted; restrict who can edit Jenkins jobs/pipelines that run on it.
- If the socket is owned by `root:docker` with a restrictive group, you may need to align group access at runtime (for example `--group-add <HOST_DOCKER_GID>` where `<HOST_DOCKER_GID>` is the GID of `/var/run/docker.sock` on the host). Do not bake host-specific GIDs into the image.

The Docker Engine is **not** installed inside the Deploy Agent image; the CLI talks to the host daemon through the mounted socket.

## Connecting to the Existing Jenkins Controller (WebSocket)

1. In Jenkins, create/confirm inbound agents named `build-agent`, `test-agent`, and `deploy-agent` (done outside this repo; not automated here).
2. Copy each agent's secret from Jenkins and pass it as `JENKINS_SECRET` at container runtime (use a secret manager/env injection in real setups; never commit it).
3. Ensure the agent container is attached to `jenkins-net` so it can resolve the controller as `http://jenkins:8080`.
4. Set `JENKINS_WEB_SOCKET=true` so the agent uses WebSocket (no inbound TCP agent port required).
5. Start the container with the appropriate image and env vars (examples above).

## Notes

- No `docker run` commands are executed by this repository; examples are for documentation only.
- No Jenkins Controller configuration is changed by this repository.
- No Docker Compose stack is defined here (images only).
