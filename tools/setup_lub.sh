#!/usr/bin/env bash
set -euo pipefail

revision=390013e19962d267f20f5265074917da2be54cb6
directory=.cache/lub
mkdir -p .cache
if [[ ! -d "$directory/.git" ]]; then
    git clone https://github.com/neguse/lub.git "$directory"
fi
git -C "$directory" fetch origin "$revision"
git -C "$directory" checkout --detach "$revision"
git -C "$directory" submodule update --init --recursive
# tools/lub_tools.py builds lub's tcs when a build first uses it.
(cd "$directory" && bash web/scripts/fetch-slang-wasm.sh)
