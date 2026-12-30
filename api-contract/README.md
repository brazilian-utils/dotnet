# API contract cases

Vendored from [brazilian-utils/docs](https://github.com/brazilian-utils/docs): the
shared test vectors every brazilian-utils implementation runs. **Do not edit** — change the contract
there; this copy is refreshed by a bot PR, or by hand:

    npx tsx <docs>/src/cli.ts export-cases --lib brazilian-utils-dotnet --path .

- `cases/<domain>.json`: contract functions with their cases (`cases.schema.json`).
- `cases/index.json`: the comparison rules the harness implements.
- `cases/equality.json`: self-test for the harness's comparison function.
- `skip.json`: cases this lib does not pass yet, with the reason (generated from the docs
  baseline and known failures). Fix the lib, and the next refresh drops the entry.

The harness in this repository maps contract function ids to this lib's functions and runs every
case with the lib's own test command. Keep this directory out of the lib's formatter and linters
(it is vendored). Harness spec: https://github.com/brazilian-utils/docs/blob/main/docs/harness.md
