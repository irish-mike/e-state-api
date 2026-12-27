# Authentication and account lookup

## Sign-in

1. The browser navigates to `GET /api/auth/login`. The API challenges the login scheme selected by `Authentication:Provider`.
2. In Development, the local handler supplies the `sub`, `email`, `given_name` and `family_name` claims configured in `Authentication:Development`. With `OpenIdConnect`, the browser visits the configured identity provider and returns through `/api/auth/callback`. The OpenID Connect handler validates the identity.
3. With `OpenIdConnect`, the API creates an e-state account if the identity has none. See [account creation](#account-creation).
4. ASP.NET Core issues a protected authentication cookie. With `OpenIdConnect`, it redirects the browser to `/auth/complete/` with the [result](#account-creation). The local handler redirects to `/`.
5. On subsequent requests, ASP.NET Core reads the cookie and restores the claims in `HttpContext.User`.

`GET /api/auth/signup` follows the same flow and adds `prompt=create`, which opens the provider's create-account page. The local handler ignores the prompt.

See the [local provider setup](../README.md#authentication-provider) for switching providers.

The API builds callback URLs from `X-Forwarded-Host` and `X-Forwarded-Proto` when a loopback proxy sends them, such as the frontend's development proxy. Sign-in and sign-out then return the browser to the frontend's origin. Register each origin's `/api/auth/callback` and `/api/auth/signout-callback` URLs with the identity provider.

## Sign-in page branding

[`tools/entra/e-state-entra.css`](../tools/entra/e-state-entra.css) styles the sign-in pages hosted by Microsoft Entra External ID. Edit it here, then upload it in the Entra admin center under **Company branding** > **Layout** > **Custom CSS**. Entra does not read it from the repository, so upload it to each tenant after a change. Keep its colours, radii and focus styles in line with `src/styles` in the web app.

Use the selectors in the [Entra CSS reference](https://learn.microsoft.com/en-us/entra/fundamentals/reference-company-branding-css-template) where possible. `.ext-banner-logo`, `.ext-button-field-container` and `.ext-header-description` come from the page markup and are not in that reference, so check the logo and buttons if Microsoft changes the page.

## Sign-out

The browser submits a form to `POST /api/auth/logout` from the frontend's own origin. Requests without `Sec-Fetch-Site: same-origin` receive `403`. The API clears the session cookie and signs out of the login provider. With `OpenIdConnect`, the browser visits the provider's sign-out page and returns through `/api/auth/signout-callback`. Both providers then redirect the browser to `/`.

The API sends the `login_hint` claim to Entra as `logout_hint`. Without it, Entra asks which account to sign out of. Add `login_hint` as an optional ID token claim in the app registration.

## Account creation

When a user returns from the identity provider, `AuthHandler.SetUpAccount` looks up the `sub` claim. If no account exists, it creates one from the `sub`, `email`, `given_name` and `family_name` claims. If the account cannot be created, the API logs the reason and does not sign the user in. Errors returned by the identity provider are handled the same way.

Entra sets the display name of new users to `unknown`, so the API replaces it with their first and last name through Microsoft Graph. If this fails, the API logs it and still signs the user in.

Every sign-in requests the delegated Microsoft Graph permission `User.ReadWrite`. Grant it with admin consent in each tenant.

The API then redirects the browser to `/auth/complete/` with a `result` of `created`, `existing` or `failed`. The frontend decides which page to show.

The local handler does not create accounts, so `Authentication:Development:IdentityId` must match a seeded user.

## Account deletion

`DELETE /api/user/me` permanently deletes the user, their buyer profile and their address, then deletes the matching Entra user through Microsoft Graph. It returns `204`, including when the account is already gone. The session cookie stays until the frontend submits the sign-out form.

If the Entra user cannot be deleted, the API logs the Entra object ID and still returns `204`. Delete that user in the Entra admin center.

The API calls Graph as itself, using the configured client ID and secret. This needs the `User.ReadWrite.All` application permission with admin consent, and an Azure subscription linked to the external tenant. Local development sessions have no Entra user, so the API skips this step.

## Account lookup

Use the authenticated principal's `sub` claim to call `IUserReader.FindByIdentity`. Every signed-in session has a `sub`, because both login providers require one. The lookup matches the exact, case-sensitive value in `users.identity_id` and excludes soft-deleted users. Use the internal `users.id` for ownership and relationships.

The unique index on `identity_id` assumes one trusted subject namespace per database. OpenID Connect scopes subjects to the issuer, and Entra can issue a different subject for each client ID. Keep development identities local and review account mappings before switching issuers or app registrations. See [OpenID Connect subject identifiers](https://openid.net/specs/openid-connect-core-1_0.html#ClaimStability).

## Current-user contract

The frontend calls `GET /api/user/me` after the redirect and when refreshing the profile. The responses are:

| Session and account | Response | Frontend action |
| --- | --- | --- |
| Anonymous | `200` with JSON `null` | Show sign-in |
| Authenticated, active user found | `200` with the e-state profile | Show the signed-in experience |
| Authenticated, no active user found | `200` with JSON `null` | Show sign-in |

Profile reads never create accounts. Each operation that requires an e-state account must enforce that requirement on the server independently of whether the frontend called `/me`.
