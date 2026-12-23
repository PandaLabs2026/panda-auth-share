# panda-auth-share

**PandaAuth by PandaLabs** · [简体中文](README.zh-CN.md)

**Official page [pandalabs.cc](https://pandalabs.cc/products/panda-auth/)** · Chinese site [pandalabs.cn](https://pandalabs.cn/products/panda-auth/) · [PandaLabs product suite](https://pandalabs.cc/products/)

> The PandaAuth suite is currently in **Community Preview 0.2.0-preview.1** — deployed in production and open to early community users. The stable Community Release 1.0.0 has not shipped yet. Access is by invitation or request.

## Responsibility and boundaries

Cross-process contracts for PandaAuth. [PandaAuth.Shared](src/PandaAuth.Shared) contains user-state enums, endpoint constants and claim constants.

This repository contains no database entities, persistence implementation or SDK. The SDK lives in [panda-auth-sdk](https://github.com/PandaLabs2026/panda-auth-sdk). Server, SDK and Me reference Share by relative path; changes require consumer compatibility review.

## Protocol endpoints

The public endpoint contract is the set of constants in `PandaAuthEndpoints` (paths relative to the Issuer); consumers must not copy the literals:

| Constant | Path | Purpose |
| --- | --- | --- |
| `Authorization` | `/connect/authorize` | Authorization endpoint |
| `Token` | `/connect/token` | Token endpoint |
| `Userinfo` | `/connect/userinfo` | UserInfo endpoint |
| `Logout` | `/connect/logout` | End-session endpoint |
| `Introspection` | `/connect/introspect` | Token introspection endpoint |
| `Revocation` | `/connect/revoke` | Token revocation endpoint |
| `JsonWebKeySet` | `/.well-known/jwks` | Signing key set, the `jwks_uri` of the discovery document |
| `OpenIdConfiguration` | `/.well-known/openid-configuration` | OIDC discovery document |

These values were checked one by one against production discovery on 2026-09-16 (8/8). Constants matching paths is not evidence that the endpoints passed protocol tests.

## Current implementation and limitations

Shared constants and model definitions exist; they are not a complete client integration library. Cross-repository builds and compatibility combinations are not verified here; consult the consumer repositories.

## Build

Use the .NET SDK selected by [global.json](global.json) (10.0.405, exact stable SDK). This repository can be built without the private coordination repository. Commands below run from this repository root.

```bash
dotnet build PandaAuth.Shared.slnx
```

This is a library repository with no standalone service port or run command. Version public contract changes according to compatibility impact and update consumer documentation.

## Roadmap and governance

Product roadmap, release gates and community/commercial boundaries remain maintainer-governed until a formal public release. This README documents only the independently reproducible Share build boundary.

- [Security](SECURITY.md): selected private reporting channel, enablement unverified; no public vulnerability details.
- [Contributing](CONTRIBUTING.md): repository-specific checks and the shared contribution policy.
- [MIT License](LICENSE) for project-owned code/documentation, subject to [license scope](LICENSING.md); third-party terms remain applicable and brand images are excluded.

The additive self-profile proposal exports `PandaAuthProfileApi`, `ProfileScopes`, and private DTOs. PATCH preserves missing versus explicit null; the Server must also validate duplicate properties, values and authorization. These types do not enable an endpoint or grant a client scope. See the owning [API task #323](https://github.com/PandaLabs2026/panda-auth/issues/323).

## Cloud control-plane scope source

`CloudControlScopes` adds resource read/manage, safe summary read and read-only check scopes bound to the existing `fleet-api` audience. They are separate from the original `PandaAuthScopes.FleetAll` list. Client permission and Service object grants remain independent. See the [Auth owner contract](https://github.com/PandaLabs2026/panda-auth/blob/main/docs/contracts/cloud-control-identity.md) and [Meta #622](https://github.com/PandaLabs2026/meta/issues/622). This source addition leaves existing published packages unchanged.

## Current preview version and F2 host contract

Source candidate **0.2.0-preview.1** follows the organization premarket 0.x policy; old 1.x artifacts remain historical. Pin package consumption to `[0.2.0-preview.1]`. F2 generates pandacloud.cc canonical hosts and rejects the retired pandalabs.cn suffix. TenantContext requires the canonical host; PandaMade KnownIssuers excludes RetiredCloudIssuer. The version rebase does not restore retired inputs or expand issuer/redirect trust.

During the Pandy rename dual-accept window (Meta ADR-092) `TenantCanonicalHost.TryParse` also accepts the `-pandy` label as `TenantProduct.PandaAssistant`, next to `-asst`. `For` keeps emitting `-asst` until the activation batch, and `TenantContext` still requires that canonical host. `TenantCanonicalHost.AcceptedHosts` lists every host form parsing accepts for a tenant, product and zone, canonical form first; callers that compare or register callback hosts use it instead of a single `For` result. This source addition leaves existing published packages unchanged.

### Browser session directory (unreleased)

The additive `PandaAuthSessionApi` list and revoke-others contracts are restricted to the standalone account session client. Existing clients retain their check and revoke contracts. Selectors are scoped to a single login. They are neither session IDs nor credentials.

SSO directory v1 (source preview) adds optional `details` with first sign-in, last Auth validation and coarse system/browser categories. Older rows omit it. Selection and revocation are unchanged. No package release.
