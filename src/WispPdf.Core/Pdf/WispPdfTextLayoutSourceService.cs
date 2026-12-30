// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Reading;

namespace WispPdf.Engine;

/// <summary>Provides ITextLayoutSource through the owning document.</summary>
internal sealed class WispPdfTextLayoutSourceService : ITextLayoutSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfTextLayoutSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfTextLayoutSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GetCharacters(int pageIndex, List<PageCharacter> output) => WispPdfDocumentCharacterLayout.GetCharacters(
            _owner,
            pageIndex,
            output);
}
