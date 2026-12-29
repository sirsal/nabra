# Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

## Project

Nabra (نبرة) is a free, open-source voice and audio studio for Windows.

## Privacy

Nabra does not collect, transmit or store any personal data. Your voice, your
settings and your audio never leave your computer — there is no account, no
sign-in and no telemetry. Nabra goes online only to look for a new version of itself
and download it, and you can switch the check off in Settings.

## Team roles

Nabra is maintained by a single developer, who holds every role:

- **Authors** — write the source code and the build scripts.
- **Reviewers** — any change not made by a committer is reviewed before it is merged.
- **Approvers** — every signing request is approved manually by the maintainer before a release.

## Build and signing

- Official binaries are built from source by GitHub Actions in this repository.
- The build is fully automated, so a released binary comes directly from the checked-in source.
- Signing is requested only for artifacts produced by the official CI build; local builds are never signed.
- Every release is approved manually before it is signed.
