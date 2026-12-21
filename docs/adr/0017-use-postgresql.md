# Use PostgreSQL as the Database

**Status:** Implemented

**Date:** 2026-11-29

## Context

Data for the project has to be stored somewhere, and the relational model is the go-to solution for simple projects.

## Decision

While [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server) (or MS SQL) is commonly used with .NET, the
full version is not free. [PostgreSQL](https://www.postgresql.org) though is free and open-source, and I have ample
experience with it.

## Consequences

The Entity Framework conventions should be changed, but otherwise, no changes should be needed since the database is so
simple.

## Alterntives

The simplest alternative is to keep using MS SQL Server, but I've decided that I don't want to learn using it since I
don't think it will be very useful for me.

EdgeDB – later renamed to Gel – has been discontinued, so it's great that I didn't ultimately select it.
