// Copyright (c) Cratis. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Cratis.Architecture.CodeAnalysis.Rules;

/// <summary>
/// Rule that forbids using an exception to choose a path inside one method: a <c>throw</c> that is caught by a <c>catch</c> in the same method.
/// </summary>
public static class NoThrowCaughtInSameMethodRule
{
    /// <summary>
    /// The diagnostic rule identifier.
    /// </summary>
    public const string Id = "CRARCH0027";

    /// <summary>
    /// The diagnostic descriptor for this rule.
    /// </summary>
    public static readonly DiagnosticDescriptor Descriptor =
        DiagnosticRuleFactory.Create(
            Id,
            "Exceptions must not drive program flow",
            "This throw is caught by a catch in the same method; use a return value or a branch to choose the path",
            "A throw that a catch in the same method handles is a goto. Choose the path with a branch or a result instead, and let exceptions report failures that cannot be handled where they happen.");

    /// <summary>
    /// Analyzes a throw statement or throw expression and reports a diagnostic when a catch in the same member handles it.
    /// </summary>
    /// <param name="context">The <see cref="SyntaxNodeAnalysisContext"/> for the current analysis.</param>
    public static void Analyze(SyntaxNodeAnalysisContext context)
    {
        SyntaxNode child = context.Node;
        for (var parent = child.Parent; parent is not null; child = parent, parent = parent.Parent)
        {
            if (parent is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax)
            {
                return;
            }

            if (parent is TryStatementSyntax tryStatement && ReferenceEquals(child, tryStatement.Block) && tryStatement.Catches.Count > 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(Descriptor, context.Node.GetLocation()));
                return;
            }
        }
    }
}
