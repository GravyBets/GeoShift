# GeoShift

GeoShift is a .NET 10 / Blazor geographic-data conversion project. The code currently published in this repository provides **KML 2.2 and KMZ analysis plus point-to-CSV conversion**. It is **not yet a released paid service**.

> **Source-of-truth warning:** This README describes the checked-in `master` branch, not unpushed features from any developer's local machine. Before an automated code-writing agent works on GeoShift, compare the GitHub commit with the local checkout and push/review intended changes first.

## What the checked-in code does

- Analyzes KML placemarks, points, lines, polygons, and folders.
- Accepts a KML or KMZ file through the Blazor conversion workspace. The upload interface enforces a 50 MiB selected-file limit.
- Exports **valid Point coordinates** to quoted CSV with latitude, longitude, altitude, name, description, folder path, and detected custom ExtendedData fields.
- Exports multiple points from a MultiGeometry placemark; retains nested folder paths.
- Reports skipped invalid points and excluded line/polygon geometries. **LineStrings and Polygons are not converted into CSV rows.**
- Escapes spreadsheet formula-like text in non-coordinate fields. Coordinates retain numeric values.
- Supports analysis of KMZ archives up to 50 MiB compressed, with bounded KML entry reads up to 200 MiB uncompressed. **KMZ-to-CSV currently requires an extracted KML of at most 20 MiB**, and direct KML conversion also has a separate XML character limit. A file that can be analyzed is not necessarily convertible yet.
- Shows a preview of up to ten exported point rows before download.

The repository currently does **not** contain the previously discussed interactive duplicate-review workflow, billing/subscriptions, sign-in, customer account storage, or a production support/metrics pipeline. Those may exist in unpublished local work, but they cannot be inferred from `master`.

## Build and test

Install the .NET 10 SDK, then run:

```shell
dotnet build GeoShift.Web/GeoShift.Web.csproj --configuration Release
dotnet test GeoShift.Tests/GeoShift.Tests.csproj --configuration Release
dotnet run --project GeoShift.Web/GeoShift.Web.csproj
```

The independent pull-request check is [GeoShift Archer CI](.github/workflows/archer-ci.yml), with the `GeoShift build and tests` job and `Build Web` / `Run core regression tests` steps. It runs for pull requests to `master` without deployment or write permissions.

A passing automated build establishes that these checks passed for a commit. It does **not** prove conversion fidelity against every customer's files, privacy compliance, revenue collection, or a safe production launch.

## Release readiness

See [docs/RELEASE_READINESS.md](docs/RELEASE_READINESS.md) for the precise feature, security, product, customer and operational acceptance gates before paid launch. This checklist is deliberately conservative and distinguishes **implemented**, **needs verification**, and **not implemented**.

## Archer development work

Archer may only read or write GeoShift after the owner explicitly registers `GravyBets/GeoShift`, configures scoped GitHub access and approved source roots, and authorizes a bounded task. Generated changes must be submitted on a separate branch as reviewable draft PRs, with independent CI. **Archer must not merge, deploy, change payment settings, or contact customers without separate owner approval.**

Before assigning work involving deduplication, verify that its actual UI/source files are present in this repository; the current `master` snapshot is converter-focused.
