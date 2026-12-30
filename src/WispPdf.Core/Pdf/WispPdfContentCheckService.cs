// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IContentCheck through the owning document.</summary>
internal sealed class WispPdfContentCheckService : IContentCheck
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfContentCheckService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfContentCheckService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UnsupportedContent CheckDocument() => WispPdfDocumentContentInspection.CheckDocument(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UnsupportedContent CheckPage(int pageIndex) => WispPdfDocumentContentInspection.CheckPage(
            _owner,
            pageIndex);
}
