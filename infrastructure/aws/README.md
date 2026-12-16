# AWS ECS Express Mode lab

This lab deploys the same `CloudServicesLab` API using a Docker image stored
in Amazon ECR and Amazon ECS Express Mode.

## 0. Configure a billing alert first

Before creating AWS resources:

1. Open **Billing and Cost Management** in the AWS Console.
2. Go to **Budgets** and create a cost budget.
3. Use a small threshold such as `$1` or `$5`.
4. Add an email notification.
5. Add alerts at 50%, 80%, and 100%.

ECS Express Mode can create Fargate tasks, networking, load balancing, and
CloudWatch logs. Delete the service and its supporting resources after the
exercise.

## 1. Prerequisites

- Docker Desktop running.
- AWS CLI installed.
- An AWS account with permissions for ECR and App Runner.
- A selected region, such as `us-east-1`.

Configure the CLI:

```powershell
aws configure
aws sts get-caller-identity
```

Set variables:

```powershell
$region = "us-east-1"
$repository = "cloudserviceslab"
$accountId = (aws sts get-caller-identity --query Account --output text)
$ecr = "$accountId.dkr.ecr.$region.amazonaws.com"
$image = "$ecr/$repository`:latest"
```

## 2. Build and test locally

From the repository root:

```powershell
docker build -t cloudserviceslab .
docker run --rm -p 8080:8080 cloudserviceslab
```

In another terminal:

```powershell
Invoke-RestMethod http://localhost:8080/health
```

## 3. Push the image to ECR

```powershell
aws ecr create-repository `
  --repository-name $repository `
  --region $region

aws ecr get-login-password --region $region |
  docker login --username AWS --password-stdin $ecr

docker tag cloudserviceslab:latest $image
docker push $image
```

## 4. Create ECS Express Mode service

The first ECS Express Mode service is easiest to create from the AWS Console:

1. Open **Amazon ECS** in the `us-east-2` region.
2. Open **Express Mode** and select **Create**.
3. Use the private ECR image and the `latest` tag.
4. Choose `x86_64`.
5. Create the task execution and infrastructure roles.
6. Use the `default` cluster or create a lab-specific cluster.
7. Set the container port to `8080`.
8. Set the health check path to `/health`.
9. Leave the container command empty so the Dockerfile entrypoint runs.
10. Configure `0.25 vCPU`, `0.5 GB`, and one minimum/maximum task.
11. Keep the default networking for this short exercise.

ECS Express Mode will provide a public endpoint. Test:

```text
https://<ecs-express-url>/health
```

## 5. Clean up immediately after the exercise

Delete the ECS Express Mode service from the console and verify the related
ECS/Fargate, load balancer, networking, and CloudWatch resources are removed.

```powershell
aws ecs list-services `
  --cluster default `
  --region $region
```

Delete the ECR repository:

```powershell
aws ecr delete-repository `
  --repository-name $repository `
  --region $region `
  --force
```

Finally, check **Billing** and the budget notification.
