#!/bin/sh

path_sln=$1

dotnet restore $path_sln
dotnet build $path_sln