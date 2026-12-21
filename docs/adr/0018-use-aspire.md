# Use Aspire for Orchestration and Deployment

**Status:** Implemented

**Date:** 2025-11-29

## Context

The server and the database should be deployable. The deployment should preferably be written as code.

## Decision

Use [Aspire](https://aspire.dev) for orchestration and deployment. It is developed by the .NET team, so it integrates
cleanly with an ASP.NET Core server.

## Consequences

The local development and debugging becomes a little more cumbersome because this is such a simple project that Aspire
is not really needed. I'm using it just to learn how to use it.

## Alterntives

The deployment can be set up by directly copying the files to a server. It can be set up using infrastructure-as-code,
e.g., with Terraform or Pulumi. These are great choices, but I just wanted to try Aspire out.
