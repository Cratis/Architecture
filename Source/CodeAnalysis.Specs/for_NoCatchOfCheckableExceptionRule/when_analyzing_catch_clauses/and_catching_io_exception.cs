// Copyright (c) Cratis. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

namespace Cratis.Architecture.CodeAnalysis.Specs.for_NoCatchOfCheckableExceptionRule.when_analyzing_catch_clauses;

public class and_catching_io_exception : given.a_nocatchofcheckableexceptionrule
{
    async Task Because() =>
        _diagnostics = await analyze(
            """
using System;
using System.IO;

class Sample
{
    void Run()
    {
        try
        {
            File.ReadAllText("x");
        }
        catch (IOException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }
}
""");

    [Fact]
    void should_not_report_diagnostic() =>
        _diagnostics.Any(_ => _.Id == "CRARCH0028").ShouldBeFalse();
}
