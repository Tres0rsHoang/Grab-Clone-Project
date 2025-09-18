#!/bin/bash
set -e

# This script for CircleCI run but i use TravisCI
# so i just modifie the exit command in last if

# This script makes CircleCI exit a current job if
# the paths passed as an argument haven't changed.
# This is eg used for preventing building native
# builds unless frontend/native or frontend/shared
# have changed.
#
# Example usage:
# ./exit-if-path-not-changed.sh path/to/dir1 path/to/dir2
#
# For reference:
# https://gist.github.com/naesheim/18d0c0a58ee61f4674353a2f4cf71475
# https://discuss.circleci.com/t/ability-to-return-successfully-from-a-job-before-completing-all-the-next-steps/12969/4

# 1. Get all the arguments of the script
# https://unix.stackexchange.com/a/197794
PATHS_TO_SEARCH="$*"

# 2. Make sure the paths to search are not empty
if [ -z "$PATHS_TO_SEARCH" ]; then
  echo "Please provide the paths to search for."
  echo "Example usage:"
  echo "./exit-if-path-not-changed.sh path/to/dir1 path/to/dir2"
  exit 1
fi

LATEST_COMMIT=$TRAVIS_PULL_REQUEST_SHA

if [ $LATEST_COMMIT -e "" ]; then
  LATEST_COMMIT=$(git rev-parse HEAD)
fi

echo "Lastest commit: $LATEST_COMMIT"

# 4. Get the latest commit in the searched paths
LATEST_COMMIT_IN_PATH=$(git log -1 --format=format:%H --full-diff $PATHS_TO_SEARCH)

echo "Lastest commit in path: $LATEST_COMMIT_IN_PATH"

if [ $LATEST_COMMIT != $LATEST_COMMIT_IN_PATH ]; then
  echo "Exiting this TravisCI job because code in the following paths have not changed: $PATHS_TO_SEARCH"

  # this indicates to the parent script that the build can be terminated
  exit 137
fi

echo "There were changes in $PATHS_TO_SEARCH"
exit 0
