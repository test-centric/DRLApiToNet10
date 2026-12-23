# Accepted Deviations from Original Code (558a2d7)

This document records intentional improvements over the original code that should NOT be reverted.

| Component | Original Behavior (558a2d7) | Current Behavior | Reason for Change |
|-----------|----------------------------|------------------|-------------------|
| **EmailMessageBuilder** | SendEmail: split `,` or `;` separately<br>SendEmailAsync: split only `;` | Unified: split both `,` and `;` in all methods | Consistency and reduced duplication |
| **StringHelper.Base64Decode** | Null/empty → `FormatException` | Null/empty → `null` | Safer error handling |
| **StringHelper.CheckEscape** | Null → return `null` | Null → return `string.Empty` | Consistent with other helpers |
| **StringHelper.ConvertToTitleCase** | Null/empty → `NullReferenceException` | Null/empty → `string.Empty` | Safer error handling |
| **SessionManager** | Singleton pattern (`Instance` property) | Instance-based with DI support | Testability and DI compatibility |
| **IStringHelper.ConvertToTitleCase** | Single parameter `(string)` | Added optional culture parameter `(string, CultureInfo?)` | Culture-aware string operations |
| **IAppSettings.GetValue** | Catch-all `catch {}` | Catch specific `ConfigurationErrorsException` | Better error diagnostics |
| **IFileService.GetTemplate** | `File.ReadAllText(path!)` null-forgiving | Explicit null/empty check → `string.Empty` | Avoid hidden NullReferenceException |

## Frozen Behaviors (DO NOT "Fix")

These behaviors match the original code and should be preserved:

- `GetSafeText()` returns input unchanged (encoding was commented out)
- `GetCurrentCstTime()` returns UTC (CST conversion was commented out)
- `BrandStyle { Brand = 1, Style = 1 }` (duplicate values)
- `ToDRLDateTime()` throws on invalid input (ParseExact behavior)
- All enum typos: `TerritotyManager`, `SalesAministrator`, `Sqllite`
- Lowercase `exception` property name
- All JSON wire names (snake_case: `grant_type`, `client_id`, `client_secret`, `username`, `password`, `platform`)
- `GetSugarTimeDiff()` missing key → -4, invalid value → -4

## Build Contract

- `Common.csproj` must NOT contain any `<ProjectReference>` to other projects.
- Target framework: `net10.0` only (no multi-targeting).
- `Nullable=enable`, `TreatWarningsAsErrors=true` — build must have zero warnings and zero errors.
- Public API signatures, namespaces, enum values, and JSON wire names are frozen.
