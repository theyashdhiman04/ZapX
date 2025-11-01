# ZapX Deployment Scripts

# Build and push Docker images
# Update tags as needed - ensure k8s yaml files match these tags

docker build -t theyashdhiman04/zapx-api:0.0.1 -f .\zapx-api\Dockerfile .
docker push theyashdhiman04/zapx-api:0.0.1

docker build -t theyashdhiman04/zapx-worker:0.0.1 -f .\zapx-worker\Dockerfile .
docker push theyashdhiman04/zapx-worker:0.0.1

# Apply Kubernetes configuration
# Requires kubectl to be connected to local or remote cluster

kubectl apply -f .\zapx-api\k8s-docker-desktop-message-queue.yml

# Debug and monitoring commands

kubectl get all -n=zapx

kubectl describe service/zapx-api-service -n=zapx
kubectl describe pod/zapx-worker-<pod-id> -n=zapx
kubectl logs pod/rabbitmq-<pod-id> -n=zapx
kubectl logs pod/zapx-api-<pod-id> -n=zapx
kubectl logs pod/zapx-worker-<pod-id> -n=zapx

# Clean up deployment

kubectl delete -f .\zapx-api\k8s-docker-desktop-message-queue.yml
