# GeoShift release-readiness checklist

**Baseline inspected:** GitHub `GravyBets/GeoShift` `master`, as of December 4, 2026. This is not a live production audit. Do not mark a gate passed solely because a model claims it passed.

## Definitions

- **Implemented in source:** evidenced by current checked-in files, not necessarily proven on the owner's PC.
- **Verified:** tested against the exact intended release commit, with a recorded result.
- **Pending:** requires code, manual owner setup or external verification.

Record the release commit SHA, timestamp, test results and named approver before changing a gate to verified.

## 1. Product correctness and file handling

- [x] Core KML 2.2 XML parser, folder/geometry analysis, KMZ archive reader, point-to-CSV conversion and custom ExtendedData extraction exist in source.
- [x] Converter tests cover ordinary points, coordinates, custom columns, nested folders and several malformed inputs.
- [ ] Compare **local development** and GitHub `master` before assigning Archer work. Do not overwrite unpublished duplicate-review changes.
- [ ] Verify the real customer data sets with independent spot checks, including whitespace, multi-geometry, unusual ExtendedData, special Unicode, mixed coordinate systems, and large archives.
- [ ] Publish an explicit import and export compatibility matrix. Current CSV export covers Point geometries only; paths and polygons are excluded.
- [ ] Align the user-facing file-size claims with the actual **conversion** limit: 50 MiB browser file selection, conservative 20 MiB extracted KMZ conversion and separate KML XML parser limit. Large files may analyze but fail conversion.
- [ ] Prove no silent loss of invalid/unsupported points. Show counts and reasons users can understand.
- [ ] Implement or sync the interactive duplicate-review experience if it exists locally. Test **confirm**, **skip**, **keep both**, **back/revisit**, and page refresh; preserve decisions before CSV export.
- [ ] Add deterministic test fixtures for duplicate records, duplicate serials, missing serials, and case/whitespace variations, without exposing real customer records.

## 2. Security, privacy and reliability

- [x] The checked-in XML reader prohibits DTDs and external XML resolution in the analyzer/converter.
- [x] KMZ extraction uses compressed-size and uncompressed-read guards.
- [ ] Review ZIP resource exhaustion, adversarial XML, malformed KML, concurrency, request cancellation and memory/cpu limits under an isolated load test.
- [ ] Define upload retention and deletion policy. Don't claim that all customer files are immediately deleted until the deployed hosting and any log/backup paths have been checked.
- [ ] Establish app authentication and authorization **before** storing per-customer private projects or files.
- [ ] Add production-safe error reporting without full geographic coordinates, source files, secrets or personal data in logs.
- [ ] Configure HTTPS-only deployment, secret storage, backups, monitoring, rate limiting and rollback.
- [ ] Perform a real staging restore drill and validate cleanup after failures.

## 3. Billing and customer experience

- [ ] Validate pricing and willingness to pay with real prospective customers; research hypotheses are not sales.
- [ ] Decide whether the offer is per-conversion, subscription, or both; model expected refunds, support, infrastructure costs and payment fees.
- [ ] Integrate an established payment processor using hosted payment fields/checkout. Do not store raw card details in GeoShift or Archer.
- [ ] Gate paid conversions with reliable entitlements, metering and clear limits.
- [ ] Test purchase, webhook replay, refund, cancellation, chargeback, renewal and failed-payment paths.
- [ ] Publish privacy policy, terms, data deletion procedure, contact and refund policy with owner/legal review.
- [ ] Test one actual end-to-end paid customer journey and reconcile the processor receipt against your internal event record before claiming revenue.

## 4. Business telemetry for Archer

No production revenue, subscriber, error or conversion telemetry connector is currently established in the checked-in GeoShift branch. Build a reviewed **read-only, authenticated** event adapter before asking Archer to give business-operating reports.

For each metric, require a source, timestamp, units and freshness status:

| Metric | Source of truth | Acceptance criterion |
|---|---|---|
| File conversions | Server-side validated conversion completion | Count successful/failed outcomes separately; no double counting after retries |
| Upload/data failures | Sanitized structured application errors | Errors include type/time, not raw contents or coordinates |
| Paying customers | Payment processor + entitlement store | Distinguish customers, subscriptions and failed payments |
| Collected revenue | Settled payment records | Separate gross collected, refunds, fees and taxes |
| Net contribution | Reconciled receipts and approved costs | Clearly label estimated expenses and unknown values |
| Uptime | Independent synthetic health checks | Fresh timestamp, sustained-failure rule and false-alarm review |
| Support backlog | Authorized helpdesk or inbox | Customer consent, access controls and safe reply policy |

Never report inferred financial numbers as confirmed transactions. Missing or stale sources should produce **unknown**, not `$0`.

## 5. Controlled Archer deployment

- [x] GitHub includes an independent `archer-ci.yml` workflow on pull requests to `master`.
- [ ] Configure narrowly scoped GitHub credentials and repository allowlists **on Archer's private host**; never commit tokens.
- [ ] Verify Archer can read the exact intended `master` commit and authorized source roots. Reconcile with unpushed local work first.
- [ ] Run the first bounded GeoShift coding assignment as a **draft PR**, then check the actual diff, exact-head CI and security implications.
- [ ] Complete multiple passing review/acceptance cycles before assigning broad autonomous refactors.
- [ ] Require manual owner approval for merges, deployments, customer contact, subscription settings and spending.
- [ ] Establish releases with immutable commit references, owner-reviewed health checks, off-host backup/restore and rollback tests.

## Go/no-go decision

**Current decision: NO-GO for paid public launch.** The repository contains a functioning converter core and automated tests, but billing, real-customer acceptance, monitoring, operational privacy controls and production deployment evidence have not been demonstrated.

The first safe next step is to **sync the owner's GeoShift local checkout with GitHub** and run the full tests. Then identify the actual duplicate-review files and start one small, independently verified Archer coding pilot.
