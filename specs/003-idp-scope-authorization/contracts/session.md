# Contract: Frontend Session

Supersedes `002-frontend-crud-foundation/contracts/session.md` in full. The role-selection
sign-in screen and its per-role token environment variables cease to exist.

## 1. Client registration

SkillMatrix is a **public** OAuth2 client in Gatekeeper. No secret, ever.

| Setting | Value |
|---|---|
| `authority` | The Gatekeeper issuer |
| `client_id` | SkillMatrix's registered client identifier |
| `redirect_uri` | The application's `/callback` route, per environment |
| `post_logout_redirect_uri` | The application root, per environment |
| `response_type` | `code` |
| `scope` | `openid profile email roles offline_access` plus the eleven capability scopes (FR-006) |
| PKCE | required, `S256` |
| `automaticSilentRenew` | on |
| token store | `sessionStorage` (FR-008) |

The granted set is the intersection of the caller's scopes with those SkillMatrix publishes,
so requesting all eleven yields only those the caller actually holds.

## 2. Flow

```text
signed out ──► /connect/authorize (PKCE) ──► Gatekeeper login
                                                   │
                     ┌─────────────────────────────┘
                     ▼
              /callback ──► /connect/token ──► session established ──► original route
                                                   │
                                          silent renew before expiry
                                                   │
                                        renew fails ──► signed out
```

- **Deep links survive sign-in.** The requested route is preserved and restored afterwards
  (FR-010).
- **Renewal is proactive**, before expiry — not reactive to a 401. A 60-minute access token
  and a 14-day refresh token then cover a full shift uninterrupted (SC-006).
- **Sign-out ends both sessions** — local state cleared and Gatekeeper's session ended
  (FR-009). Clearing only the local one leaves the user silently signed back in on the next
  attempt.

## 3. Session shape

Derived from the token and from `GET /api/v2/me`. The frontend targets **v2**; v1 remains
served for any other consumer (see [identity.md §4](identity.md#4-the-caller-profile-endpoint)).

| Field | Source | Null when |
|---|---|---|
| `userId` | `sub` | never |
| `displayName` | `name` | never |
| `email` | `email` | never |
| `tenantId` | `/me` | global administrator with none selected |
| `employeeId` | `/me` | **no association exists** |
| `department` | `/me` | **no association exists** |
| `capabilities` | `/me` | never (may be empty) |
| `isGlobalAdministrator` | `/me` | never |

`role` is gone. It was the scaffold's organizing idea and has no successor — capabilities are
the unit of permission, and the token's `role` claim is not consulted (FR-016).

## 4. Requests

| Header | When |
|---|---|
| `Authorization: Bearer <access token>` | every request |
| `X-Tenant-ID` | only when a global administrator has selected a tenant |

A 401 triggers one renewal attempt and one retry; a second failure signs the user out.

## 5. Guards

| Guard | Behaviour |
|---|---|
| `RequireSession` | No session → begin sign-in, preserving the target route |
| `RequireCapabilities` | Session lacks the capability → redirect home, identically to the route not existing |
| `Can` | Renders children only with the capability — **omits, never disables** (FR-021) |

**Omit rather than disable.** A disabled control advertises a capability the user does not
have and invites a support request. Absence is the honest presentation.

Guards are a usability layer, never a security boundary. The API refuses independently, and a
guard bug is a cosmetic defect rather than a disclosure.

## 6. Screens

| Screen | When | Content |
|---|---|---|
| Callback | Returning from Gatekeeper | Progress indicator; not a route a user navigates to |
| No capabilities | Authenticated, zero capabilities | Explains that the account has no SkillMatrix access and to contact an administrator — never an empty shell (FR-022) |
| No employee record | `self.read` held, `employeeId` null | Explains that no personnel record is associated — an explanation, not an error (FR-044) |
| Provider unreachable | Sign-in cannot start | Says the identity provider is unavailable, rather than failing silently |

All four build from existing design tokens, add no new token, and resolve every string through
`page.*` keys present in both `en-US` and `es-MX`.

## 7. Tenant selector

Shown only to a global administrator. Lists tenants from Gatekeeper's Management API (FR-038)
and allows clearing the selection for cross-tenant reads.

**Placement**: the sidebar drawer footer, beside the existing account block. Never at the top
of the viewport — Principle XI forbids a top bar of any kind, and a tenant switcher is exactly
the control that tends to become one.
