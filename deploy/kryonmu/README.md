# KryonMU deployment

The compose files of the KryonMU stacks: development and production are
deployed by Coolify as "Docker Compose" resources from this repository, and the
local one runs on a dev machine. They are specific to this fork; the
upstream deployment variants are in the sibling folders.

| File | Coolify resource | OpenMU | Proxy + WASM client |
| --- | --- | --- | --- |
| [docker-compose.dev.yml](docker-compose.dev.yml) | `open-mu:dev` (development) | built from this repository on every push to `main` | GHCR image, pinned with `PROXY_TAG`; optionally the client published from the Claude container (`WEB_PUBLIC_DIR`) |
| [docker-compose.local.yml](docker-compose.local.yml) | none: `docker compose -f deploy/kryonmu/docker-compose.local.yml up -d --build` | built from this repository | built from a sibling checkout of open-mu-browser-proxy (`PROXY_SRC`) |
| [docker-compose.prod.yml](docker-compose.prod.yml) | `kryon-mu-server-stack:main` (production) | GHCR image `open-mu:${OPENMU_TAG:-latest}` | GHCR image `openmu-browser-proxy:${PROXY_TAG:-latest}` |

Each file's header lists the Coolify settings and the environment variables it
needs. Points that are easy to get wrong:

* Coolify runs `docker compose --project-directory <repository root>`, so
  relative paths in the dev and prod files are resolved from the repository
  root. The local file is run by hand without that option, so its relative paths
  are resolved from this folder.
* Production must keep the watch path `deploy/kryonmu/docker-compose.prod.yml`:
  with automatic deployment on, any other push to `main` would redeploy it.
* Production keeps its data as long as it stays the same Coolify resource and
  the volume names stay the same. Don't recreate the resource to change these
  settings.
* The proxy image (and the WASM client in it) is built in
  [pedrogmz/open-mu-browser-proxy](https://github.com/pedrogmz/open-mu-browser-proxy)
  with `scripts/publish-image.ps1`.
