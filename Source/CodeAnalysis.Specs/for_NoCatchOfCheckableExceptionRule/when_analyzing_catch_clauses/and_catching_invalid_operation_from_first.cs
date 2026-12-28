// Copyright (c) Cratis. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Cratis.Architecture.CodeAnalysis.Specs.for_NoCatchOfCheckableExceptionRule.when_analyzing_catch_clauses;

public class and_catching_invalid_operation_from_first : given.a_nocatchofcheckableexceptionrule
{
    async Task Because() =>
        _diagnostics = await analyze(
            """
using System;
using System.Linq;

class Sample
{
    int Run(int[] values)
    {
        try
        {
            return values.First();
        }
        catch (InvalidOperationException)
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
