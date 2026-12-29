// <copyright file="CSharpFirelyCommonTests.cs" company="Microsoft Corporation">
//     Copyright (c) Microsoft Corporation. All rights reserved.
//     Licensed under the MIT License (MIT). See LICENSE in the repo root for license information.
// </copyright>

using Fhir.CodeGen.Lib.Language.Firely;
using Shouldly;

namespace Fhir.CodeGen.Lib.Tests;

public class CSharpFirelyCommonTests
{
    [Theory]
    [InlineData("entered-in-error", "EnteredInError")]
    [InlineData("4.0.1", "N4_0_1")]
    [InlineData("_ActClass", "ActClass")]
    [InlineData(">=", "GreaterOrEqual")]
    public void ConvertEnumValue_KeepsExistingNames(string code, string expected)
    {
        CSharpFirelyCommon.ConvertEnumValue(code).ShouldBe(expected);
    }

    [Theory]
    [InlineData("in  progress", "InProgress")]
    [InlineData("blood - venous", "BloodVenous")]
    [InlineData("-active", "Active")]
    [InlineData("-999", "N999")]
    [InlineData("active ", "Active")]
    [InlineData("1--2", "N12")]
    public void ConvertEnumValue_SkipsEmptySegments(string code, string expected)
    {
        CSharpFirelyCommon.ConvertEnumValue(code).ShouldBe(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("-")]
    [InlineData("_")]
    [InlineData(" - ")]
    public void ConvertEnumValue_WithoutSegments_ReturnsNone(string code)
    {
        CSharpFirelyCommon.ConvertEnumValue(code).ShouldBe("None");
    }
}
