// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WispPdf.Core.Text.Fonts;
using WispPdf.Platform.Tests;

namespace WispPdf.Platform.Linux.Tests;

/// <summary>Reads the fonts installed on Linux, which a minimal install may not have.</summary>
[InheritsTests]
public sealed class SystemFontTests : SystemFontTestsBase
{
    /// <inheritdoc/>
    protected override FontCatalog Require(FontCatalog installed) =>
        installed.Faces.Length > 0 ? installed : throw new TUnit.Core.Exceptions.SkipTestException("No embeddable fonts are installed.");
}
