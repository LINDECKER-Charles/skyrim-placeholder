# Contributing

Please include the collection, the exact item and your mod version in a [bug report](https://github.com/LINDECKER-Charles/skyrim-placeholder/issues/new/choose).
Report vulnerabilities privately as described in [SECURITY.md](../SECURITY.md).

## Where a change belongs

- Fix gameplay in the corresponding standalone project. Release it there, update one pin here and rebuild.
- Keep the shared menu and the record mapping here. Never reuse IDs, edit vanilla records or distribute a SkyUI stub.
- Commit the lock and any changes to the menu source, compiled menu and checksums. The release includes the full build.
- Follow the [build and test instructions](../docs/build.md). Test affected collections in Skyrim before describing gameplay as tested.

## Pull requests and releases

Use a short branch from `main` and French Conventional Commits. Use `feat(plugin)`, `fix(scripts)`, `build(dist)`,
`docs(images)`, `docs(video)` or the scope matching your change. Open a pull request with the checks you ran.

Set the version in `Build.Version`, update the [changelog](CHANGELOG.md), merge and package from the merged commit.
Attach the ZIP and SHA256SUMS.txt to the matching GitHub tag.
