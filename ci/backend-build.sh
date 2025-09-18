#!/bin/sh

path_sln=$1

docker build -t $(echo $IMAGE_REGISTRY)/$(echo $BE_IMAGE_NAME):$(git rev-parse --short HEAD) $path_sln
doctl auth init $DIGITALOCEAN_ACCESS_TOKEN
doctl registry login --expiry-seconds 600
if [ ! -z "$(doctl registry repository list | grep "$(echo $BE_IMAGE_NAME)")" ]; then
  doctl registry repository delete-manifest $(echo $BE_IMAGE_NAME) $(doctl registry repository list-tags $(echo $BE_IMAGE_NAME) | grep -o "sha.*") --force
else
  echo "No repository"
fi
docker push $(echo $IMAGE_REGISTRY)/$(echo $BE_IMAGE_NAME):$(git rev-parse --short HEAD)
