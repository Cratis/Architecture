// Copyright (c) Cratis. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Cratis.Architecture.CodeAnalysis.Rules;

/// <summary>
/// Rule that forbids catching an exception that a check or a <c>Try...</c> method would have answered.
/// </summary>
public static class NoCatchOfCheckableExceptionRule
{
    /// <summary>
    /// The diagnostic rule identifier.
    /// </summary>
    public const string Id = "CRARCH0028";

    static readonly ImmutableHashSet<string> _checkable =
    [
        "System.FormatException",
        "System.OverflowException",
        "System.Collections.Generic.KeyNotFoundException",
        "System.InvalidCastException",
        "System.NullReferenceException",
        "System.IndexOutOfRangeException",
        "System.ArgumentException",
    ];

    static readonly ImmutableHashSet<string> _throwingQueries =
    [
        "First",
        "Last",
        "Single",
        "ElementAt",
        "Min",
        "Max",
        "Aggregate",
    ];

    /// <summary>
    /// The diagnostic descriptor for this rule.
    /// </summary>
    public static readonly DiagnosticDescriptor Descriptor =
        DiagnosticRuleFactory.Create(
            Id,
            "Do not catch an exception a check would answer",
            "Catching '{0}' chooses a path with an exception; ask first with a check or a Try method",
            "Exceptions that a null check, a bounds check, TryParse, TryGetValue, a pattern match or a First-or-default query can answer are not a way to choose a path. Ask the question first.");

    /// <summary>
    /// Analyzes a catch clause and reports a diagnostic when it catches an exception that a check would have answered.
    /// </summary>
    /// <param name="context">The <see cref="SyntaxNodeAnalysisContext"/> for the current analysis.</param>
    public static void Analyze(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not CatchClauseSyntax { Declaration.Type: { } typeSyntax } catchClause)
        {
            return;
        }

        if (context.SemanticModel.GetTypeInfo(typeSyntax, context.CancellationToken).Type is not INamedTypeSymbol caught)
        {
            return;
        }

        if (IsCheckable(caught) || (IsInvalidOperation(caught) && catchClause.Parent is TryStatementSyntax tryStatement && ThrowsFromQuery(context, tryStatement)))
        {
            context.ReportDiagnostic(Diagnostic.Create(Descriptor, typeSyntax.GetLocation(), caught.Name));
        }
    }

    static bool IsCheckable(INamedTypeSymbol caught)
    {
        for (var current = caught; current is not null; current = current.BaseType)
        {
            if (_checkable.Contains(current.ToDisplayString()))
            {
                return true;
            }
        }

        return false;
    }

    static bool IsInvalidOperation(INamedTypeSymbol caught) => caught.ToDisplayString() == "System.InvalidOperationException";

    static bool ThrowsFromQuery(SyntaxNodeAnalysisContext context, TryStatementSyntax tryStatement)
    {
        foreach (var invocation in tryStatement.Block.DescendantNodes().OfType<InvocationExpressionSyntax>())
        {
            if (context.SemanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol is IMethodSymbol method &&
                _throwingQueries.Contains(method.Name) &&
                method.ContainingType?.ToDisplayString() is "System.Linq.Enumerable" or "System.Linq.Queryable")
            {
                return true;
            }
        }

        return false;
    }
}
