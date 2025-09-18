#!/bin/bash

chmod a+x ./artifacts/drone-ssh

./artifacts/drone-ssh \
  -H ${SERVER_IP_ADDRESS} \
  -i ./artifacts/deploy_rsa \
  -p 22 \
  -u ${SERVER_USER} \
  -s "docker login -u ${DIGITALOCEAN_ACCESS_TOKEN} -p ${DIGITALOCEAN_ACCESS_TOKEN} registry.digitalocean.com && \
docker stop $(echo ${BE_IMAGE_NAME}) || true && \
docker rm $(echo ${BE_IMAGE_NAME}) || true && \
docker run -d --restart always -p 7112:80 -p 7113:443 --name $(echo ${BE_IMAGE_NAME}) $(echo ${IMAGE_REGISTRY})/$(echo ${BE_IMAGE_NAME}):$(git rev-parse --short HEAD)"
