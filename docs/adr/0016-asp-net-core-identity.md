# Use ASP.NET Core Identity for Authentication and Authorization

**Status:** Implemented

**Date:** 2025-07-23

## Context

Users should be authenticated and their access to the system should be authorized.

## Decision

Use [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity) as the
framework for authentication and authorization. It is the default choice for many ASP.NET Core applications.

The `DbContext` implementation for Cineaste will use custom entity types so that they can be customized if needed. The
database tables should not have the `AspNetCore` prefix to make them more in line with other tables.

## Consequences

Having ASP.NET Core Identity as the auth framework makes it easy to set up auth though some work will be required if 2FA
or passkeys are needed in the future.

## Alterntives

Full hand-rolled auth is not an option, it is never an option.

Another option is to use [Keycloak](https://www.keycloak.org), and I have a lot of experience with it, but it is
Java-based and I want to stay in the .NET world for this project.

Yet another option is to use [IdentityServer](https://duendesoftware.com/products/identityserver), but it's not free to
use.

The last option I've considered is [OpenIddict](https://openiddict.com), but I've ultimately decided not to use a
separate OAuth/OIDC server for auth, and instead embed auth into the back-end directly.
