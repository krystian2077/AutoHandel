# ADR-018: PESEL encryption and blind index

Status: accepted (12.12.2026)

## Context

`Customer.Pesel` is `varbinary(256)` in `db/001_schema.sql`, which says the value is stored encrypted, but the
code had no key, algorithm or search strategy. PESEL is a national identifier: a leaked database must not reveal
it. At the same time the dealer searches customers by PESEL, which is impossible on randomised ciphertext.

## Decision

- Port `IPersonalDataProtector` in Application; implementation in Infrastructure.
- Encryption: AES-256-GCM (`System.Security.Cryptography.AesGcm`), random 96-bit nonce per value, stored as
  `v1 | nonce | ciphertext | tag`. The version prefix allows key or algorithm rotation later.
- Key: 256-bit random key in `%LocalAppData%\AutoHandel\keys\`, protected with Windows DPAPI (`ProtectedData`).
  The key is never in the repository, the database or the logs.
- Search: blind index `Customer.PeselHash varbinary(32)` = HMAC-SHA256 with a separate key, added by
  `db/102_customer_pesel_hash.sql` with an index. Lookup compares hashes, never decrypts the table.
- Encryption happens explicitly in the customer handlers, not in an EF value converter, so the data flow is
  visible and easy to explain.
- UI shows a masked PESEL (`*******1234`); revealing it is an explicit action.

## Consequences

- **Pro:** a copy of the database alone reveals no PESEL
- **Pro:** exact search by PESEL stays fast (indexed hash)
- **Con:** no partial search (`LIKE`) on PESEL
- **Con:** losing the key file means losing the PESEL values; backup of the key is documented in the admin guide
- **Con:** DPAPI ties the key to a Windows user or machine; moving the app to another computer needs an export step
