#!/bin/sh

path_sln=$1

docker run --rm -v $(pwd):/source-code -w /source-code/$path_sln mcr.microsoft.com/dotnet/sdk:7.0 dotnet test
