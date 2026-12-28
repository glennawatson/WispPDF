// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IDocumentPartSource through the owning document.</summary>
internal sealed class WispPdfDocumentPartSourceService : IDocumentPartSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfDocumentPartSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfDocumentPartSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public List<DocumentPart> GetParts() => WispPdfDocumentParts.GetParts(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public List<ArticleThread> GetThreads() => WispPdfDocumentParts.GetThreads(_owner);
}
