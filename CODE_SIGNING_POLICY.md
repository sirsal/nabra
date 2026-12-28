# Code signing policy

Free code signing for Nabra is provided by [SignPath.io](https://signpath.io),
with a certificate issued by the [SignPath Foundation](https://signpath.org).

## Project

Nabra (نبرة) is a free, open-source voice and audio studio for Windows.

## Privileged roles and users

- Only the project maintainer can approve a release and request signing.
- Every maintainer uses multi-factor authentication for both GitHub and SignPath.

## Build and signing

- Official binaries are built from source by GitHub Actions in this repository.
- The build is fully automated, so a released binary comes directly from the
  checked-in source.
- Signing is requested only for artifacts produced by the official CI build;
  local builds are never signed.
