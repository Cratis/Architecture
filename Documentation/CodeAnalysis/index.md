---
description: "Cratis Architecture code analysis lists the Roslyn analyzer goals, CRARCH rule severities and diagnostic links for resolving C# convention violations."
---

# Code Analysis

Cratis Architecture ships Roslyn analyzers that enforce architectural and coding conventions across Cratis codebases.

## Goals

When a CRARCH diagnostic appears in your editor or build output, use its ID to find the matching rule. Compare the diagnostic message with what the rule checks, then follow its resolution guidance to decide what to change.

## Rules Overview

Use the [rule reference](Rules/index.md) to look up a known diagnostic ID and open its rule page. To browse the conventions first, scan the titles, severities and descriptions in the summary below.

| Rule ID | Title | Severity | Description |
|---|---|---|---|
| [CRARCH0001](Rules/crarch0001-exception-type-naming.md) | Exception type naming | Warning | Exception types must use domain terminology and avoid the generic Exception suffix |
| [CRARCH0002](Rules/crarch0002-no-built-in-exception-types.md) | No built-in exception types | Warning | Throwing framework exceptions hides domain intent |
| [CRARCH0003](Rules/crarch0003-no-postfixes-on-class-names.md) | No postfixes on class names | Warning | Class names must describe domain concepts, not technical roles |
| [CRARCH0004](Rules/crarch0004-no-features-in-namespace.md) | No Features in namespace | Warning | Namespace paths should stay domain-oriented and avoid framework-driven structure names |
| [CRARCH0005](Rules/crarch0005-no-regions.md) | No regions | Warning | Region directives usually indicate files that need better separation of responsibilities |
| [CRARCH0006](Rules/crarch0006-logging-via-loggermessage.md) | Logging via LoggerMessage | Warning | Structured, source-generated logging ensures consistency and better performance |
| [CRARCH0007](Rules/crarch0007-no-iserviceprovider-injection.md) | No IServiceProvider injection | Warning | Service locator patterns hide dependencies and make code harder to reason about |
| [CRARCH0008](Rules/crarch0008-use-is-null-checks.md) | Use is null checks | Warning | Pattern matching null checks are the preferred and consistent style |
| [CRARCH0009](Rules/crarch0009-use-string-interpolation.md) | Use string interpolation | Warning | Interpolated strings are clearer and easier to maintain |
| [CRARCH0010](Rules/crarch0010-constructor-fan-out.md) | Constructor fan-out | Warning | Too many dependencies indicate excessive responsibility in one type |
| [CRARCH0011](Rules/crarch0011-file-length-threshold.md) | File length threshold | Warning | Very large files are difficult to understand and maintain |
| [CRARCH0012](Rules/crarch0012-async-void-forbidden.md) | async void forbidden | Error | async void methods hide failures and cannot be awaited in regular flows |
| [CRARCH0013](Rules/crarch0013-no-blocking-on-async.md) | No blocking on async | Warning | Blocking asynchronous calls can cause deadlocks and reliability issues |
| [CRARCH0014](Rules/crarch0014-no-test-types-in-production.md) | No test types in production | Error | Production assemblies must remain independent of test-only infrastructure |
| [CRARCH0015](Rules/crarch0015-static-class-naming-convention.md) | Static class naming convention | Warning | Static utility types follow strict naming conventions to improve discoverability |
| [CRARCH0016](Rules/crarch0016-unused-interfaces.md) | Unused interfaces | Warning | Speculative interfaces without implementations add unnecessary abstraction |
| [CRARCH0017](Rules/crarch0017-namespace-must-align-with-folder-path.md) | Namespace must align with folder path | Warning | Namespace and folder alignment improves navigability and consistency |
| [CRARCH0018](Rules/crarch0018-avoid-concrete-type-injection.md) | Avoid concrete type injection | Warning | Constructor dependencies should favor abstractions for loose coupling |
| [CRARCH0019](Rules/crarch0019-avoid-async-postfix-on-method-names.md) | Avoid Async postfix on method names | Warning | Method names should avoid unnecessary suffixes unless sync/async pairs exist |
| [CRARCH0020](Rules/crarch0020-handle-asynchronous-calls.md) | Handle asynchronous calls | Warning | Fire-and-forget calls can hide failures and produce nondeterministic behavior |
| [CRARCH0021](Rules/crarch0021-serializable-attribute-not-allowed.md) | Serializable attribute not allowed | Warning | Legacy serialization attributes are not part of modern Cratis architecture guidance |
| [CRARCH0022](Rules/crarch0022-private-modifier-not-allowed.md) | Private modifier not allowed | Warning | Private is implicit in C#, so explicit modifiers add noise |
| [CRARCH0023](Rules/crarch0023-use-typed-logger-category.md) | Use typed logger category | Warning | Typed logger categories align log events with the producing type |
| [CRARCH0024](Rules/crarch0024-loggermessage-container-conventions.md) | LoggerMessage container conventions | Warning | LoggerMessage methods must live in convention-based containers for consistency |
| [CRARCH0025](Rules/crarch0025-use-cratis-fundamentals-traces.md) | Use Cratis Fundamentals traces | Warning | Tracing should flow through Cratis Fundamentals abstractions for consistency |
| [CRARCH0026](Rules/crarch0026-use-cratis-fundamentals-metrics.md) | Use Cratis Fundamentals metrics | Warning | Metrics should use Cratis Fundamentals abstractions instead of raw instrument creation |
| [CRARCH0027](Rules/crarch0027-exceptions-must-not-drive-program-flow.md) | Exceptions must not drive program flow | Warning | A throw that a catch in the same method handles |
| [CRARCH0028](Rules/crarch0028-do-not-catch-an-exception-a-check-would-answer.md) | Do not catch an exception a check would answer | Warning | Catching FormatException, KeyNotFoundException, NullReferenceException and similar instead of checking first |
