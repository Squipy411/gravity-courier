#!/usr/bin/env bash
set -euo pipefail

UNITY="${UNITY:-/Applications/Unity/Hub/Editor/6000.3.14f1/Unity.app/Contents/MacOS/Unity}"
PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
export UPM_CACHE_ROOT="${UPM_CACHE_ROOT:-/private/tmp/unity-upm-cache}"
export UPM_NPM_CACHE_PATH="${UPM_NPM_CACHE_PATH:-/private/tmp/unity-upm-cache/npm}"
export UPM_GIT_CACHE_PATH="${UPM_GIT_CACHE_PATH:-/private/tmp/unity-upm-git-cache}"
mkdir -p "$UPM_CACHE_ROOT" "$UPM_NPM_CACHE_PATH" "$UPM_GIT_CACHE_PATH"

"$UNITY" -quit -batchmode -nographics \
  -projectPath "$PROJECT_DIR" \
  -executeMethod GravityCourier.EditorTools.WebGLBuild.Build
