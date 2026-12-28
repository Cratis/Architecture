// Copyright (c) Cratis. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Cratis.Architecture.CodeAnalysis.Specs.for_NoThrowCaughtInSameMethodRule.when_analyzing_throw_statements;

public class and_throw_leaves_the_method : given.a_nothrowcaughtinsamemethodrule
{
    async Task Because() =>
        _diagnostics = await analyze(
            """
using System;

class MyException : Exception { }

class Sample
{
    int Parse(string text)
    {
        if (text.Length == 0)
        {
            throw new MyException();
        }

        try
        {
            return text.Length;
        }
        catch (MyException)
        {
            return 0;
        }
    }
}
""");

    [Fact]
    void should_not_report_diagnostic() =>
        _diagnostics.Any(_ => _.Id == "CRARCH0027").ShouldBeFalse();
}
