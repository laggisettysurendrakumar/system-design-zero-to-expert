# Deploy an ASP.NET Core API to Kubernetes

If a container stops unexpectedly, manually starting it is possible, but you don't want a person watching every process. With a Deployment you say how many copies you want. Kubernetes keeps comparing that desired count with what is running. A Service selects pods by label and exposes one stable name, even while the pods themselves are replaced.

## 1. Run the exercise in its own cluster

Install Docker, kind, a compatible kubectl, Bash and Python 3. Run from the repository root:

```bash
bash hands-on-labs/csharp/21-kubernetes-deployment/check-local.sh
```

Expect four PASS lines in order: `v1`, `v1` after a pod is replaced, `v2` after rollout, and `v1` after rollback. First run can take several minutes for images. GitHub Actions uses the kind and kubectl preinstalled in its Ubuntu 24.04 runner image and prints their versions. This script creates and deletes its own kind cluster and uses a temporary kubeconfig with explicit context. It does not target an existing cluster. It uses no cloud account, internet-facing load balancer, or real data.

## 2. Build and load the image

The Dockerfile compiles the C# project in the SDK stage and runs the result as a non-root process in the runtime stage. `kind load docker-image` makes the tag available inside the cluster node. `imagePullPolicy: Never` tells kubelet to use that preloaded image and fail visibly if it is missing. This is a local-lab choice, not a production image distribution strategy.

## 3. Wire pods to a stable name

The Deployment and Service both refer to `app: quotes`. The app listens on 8080; the Service's port 80 points to that named port. EndpointSlices describe the backing endpoints. For actual application output the test forwards a local loopback port to one pod using the Service as a selector. It checks EndpointSlices separately; port-forward is not an end-to-end load balancing or virtual IP test.

## 4. Tell alive and ready apart

`/livez` answers while the process can handle HTTP. `/readyz` begins returning 200 after a short synthetic warm-up. Pods normally need to be ready before the Service treats them as usable. A liveness failure can restart a container; a readiness failure should usually just take it out of traffic. Don't make liveness hinge on a dependency the process cannot fix by restarting.

## 5. Replace, roll forward, and roll back

The verifier waits for both asynchronous views to agree: two non-terminating pods of the expected revision must be Ready, and the Service's EndpointSlices must contain exactly those ready names. It then verifies an actual quote from one selected pod. It deletes one pod and checks that its name is no longer an endpoint and that two ready pods are again available. Next `kubectl set env` updates the pod template to v2, which creates a new ReplicaSet using the same application image. The app reports that new label; `rollout undo` restores v1. This tests eventual recovery and configuration rollout, not uninterrupted requests or binary rollback. The script opens a new port-forward after each step because an old forward is tied to a terminating pod.

**Practice:** Change `replicas` to 3 and update the verifier's expected count before rerunning. How many endpoints should disappear when you delete one pod? One may briefly be unavailable; the eventual count should return to three as the Deployment reconciles.

## What a production setup would add

Use a private image registry and immutable versions, TLS, network policies, realistic resource budgets, real startup instrumentation, and multiple nodes. Two replicas on one kind node don't protect against node failure. See the official guides to [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/), [probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/) and [kind](https://kind.sigs.k8s.io/docs/user/quick-start/).
