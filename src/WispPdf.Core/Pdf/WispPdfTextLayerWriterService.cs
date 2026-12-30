// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Ocr;

namespace WispPdf.Engine;

/// <summary>Provides ITextLayerWriter through the owning document.</summary>
internal sealed class WispPdfTextLayerWriterService : ITextLayerWriter
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfTextLayerWriterService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfTextLayerWriterService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddTextLayer(int pageIndex, ReadOnlySpan<OcrWord> words) => WispPdfDocumentTextLayers.AddTextLayer(
            _owner,
            pageIndex,
            words);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public long GetPageToken(int pageIndex) => WispPdfDocumentTextLayers.GetPageToken(_owner, pageIndex);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddTextLayerToPage(long pageToken, ReadOnlySpan<OcrWord> words) => WispPdfDocumentTextLayers.AddTextLayerToPage(_owner, pageToken, words);
}
