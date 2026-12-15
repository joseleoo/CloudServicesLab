# AWS App Runner lab

This lab deploys the same `CloudServicesLab` API to AWS App Runner using a
Docker image stored in Amazon ECR.

## 0. Configure a billing alert first

Before creating AWS resources:

1. Open **Billing and Cost Management** in the AWS Console.
2. Go to **Budgets** and create a cost budget.
3. Use a small threshold such as `$1` or `$5`.
4. Add an email notification.
5. Add alerts at 50%, 80%, and 100%.

App Runner does not have a guaranteed free tier. Delete the service after the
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

## 4. Create App Runner

The first App Runner service is easiest to create from the AWS Console:

1. Open **App Runner**.
2. Select **Create service**.
3. Source: **Container registry**.
4. Provider: **Amazon ECR**.
5. Select the `cloudserviceslab` image and `latest` tag.
6. Configure one instance with `0.25 vCPU` and `0.5 GB`.
7. Set the container port to `8080`.
8. Create the service.

App Runner will provide an HTTPS URL. Test:

```text
https://<app-runner-url>/health
```

## 5. Clean up immediately after the exercise

Delete the App Runner service from the console, or with:

```powershell
aws apprunner delete-service `
  --service-arn <service-arn> `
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
