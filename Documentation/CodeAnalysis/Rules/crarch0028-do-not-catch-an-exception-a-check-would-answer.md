---
description: "CRARCH0028 a `catch` of `formatexception`, `overflowexception`, `keynotfoundexception`, `invalidcastexception`, `nullreferenceexception`, `indexoutofrangeexception`, `argumentexception` (and its subtypes), or `invalidoperationexception` when the `try` block calls `first`, `single`, `last`, `elementat`, `min`, `max` or `aggregate`."
---

# CRARCH0028 Do not catch an exception a check would answer

- **Category:** Architecture
- **Default severity:** Warning
- **Diagnostic ID:** `CRARCH0028`

## What it checks

A `catch` of `FormatException`, `OverflowException`, `KeyNotFoundException`, `InvalidCastException`, `NullReferenceException`, `IndexOutOfRangeException`, `ArgumentException` (and its subtypes), or `InvalidOperationException` when the `try` block calls `First`, `Single`, `Last`, `ElementAt`, `Min`, `Max` or `Aggregate`.

## Diagnostic message

`Catching '{0}' chooses a path with an exception; ask first with a check or a Try method`

## How to resolve

Ask the question first: `TryParse`, `TryGetValue`, a null or bounds check, a pattern match (`is`/`as`) or `FirstOrDefault`. Catching a broad `Exception` to log or report a failure is not affected.
