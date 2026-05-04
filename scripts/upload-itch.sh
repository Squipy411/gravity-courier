#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
BUILD_DIR="$PROJECT_DIR/Builds/WebGL/GravityCourier"
BUTLER="${BUTLER:-butler}"

if ! command -v "$BUTLER" >/dev/null 2>&1; then
  BUNDLED="/Users/levismith/Library/Application Support/itch/broth/butler/versions/15.26.1/butler"
  if [[ -x "$BUNDLED" ]]; then
    BUTLER="$BUNDLED"
  fi
fi

test -f "$BUILD_DIR/index.html"
test -d "$BUILD_DIR/Build"
test -d "$BUILD_DIR/TemplateData"

"$BUTLER" push "$BUILD_DIR" squipy411/gravity-courier:html5 --userversion 1.0.0
