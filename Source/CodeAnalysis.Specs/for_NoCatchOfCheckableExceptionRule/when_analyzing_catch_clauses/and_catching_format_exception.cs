// Copyright (c) Cratis. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Cratis.Architecture.CodeAnalysis.Specs.for_NoCatchOfCheckableExceptionRule.when_analyzing_catch_clauses;

public class and_catching_format_exception : given.a_nocatchofcheckableexceptionrule
{
    async Task Because() =>
        _diagnostics = await analyze(
            """
using System;

class Sample
{
    int Parse(string text)
    {
        try
        {
            return int.Parse(text);
        }
        catch (FormatException)
        {
            return 0;
        }
    }
}
""");

    [Fact]
    void should_report_diagnostic() =>
        _diagnostics.Any(_ => _.Id == "CRARCH0028").ShouldBeTrue();
}
