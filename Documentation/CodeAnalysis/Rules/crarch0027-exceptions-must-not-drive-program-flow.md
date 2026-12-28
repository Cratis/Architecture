---
description: "CRARCH0027 a `throw` that a `catch` in the same method handles."
---

# CRARCH0027 Exceptions must not drive program flow

- **Category:** Architecture
- **Default severity:** Warning
- **Diagnostic ID:** `CRARCH0027`

## What it checks

A `throw` that a `catch` in the same method handles. The exception is a goto: it chooses a path that a branch or a result could choose.

## Diagnostic message

`This throw is caught by a catch in the same method; use a return value or a branch to choose the path`

## How to resolve

Replace the throw with a branch or a returned result. Exceptions that leave the method to report a failure the caller must handle are fine. [CRARCH0002](crarch0002-no-built-in-exception-types.md) covers which exception types to throw.
