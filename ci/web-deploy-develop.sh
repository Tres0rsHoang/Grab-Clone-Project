#!/bin/bash

scp -i ./artifacts/deploy_rsa -r ./build/* username@server_ip:/var/www/your_domain/html
