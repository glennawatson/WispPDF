// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using HyperPdfLibrary.Document;
using HyperPdfLibrary.Graphics.Colors;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Finds the page's ink names and opens a preview for that page.</summary>
/// <param name="owner">The open PDF.</param>
[DebuggerDisplay("WispPdfPageInkPreview")]
internal sealed class WispPdfPageInkPreview(WispPdfDocument owner) : IPageInkPreview
{
    /// <inheritdoc/>
    public IDocument Document => owner;

    /// <inheritdoc/>
    public async Task<string[]> ReadInksAsync(int page, CancellationToken cancellationToken)
    {
        var painted = await PdfDocumentColorants.GetPageColorantsAsync(owner.Document, page, cancellationToken).ConfigureAwait(false);
        List<string> inks = [PdfProcessColorants.Cyan, PdfProcessColorants.Magenta, PdfProcessColorants.Yellow, PdfProcessColorants.Black];
        foreach (var ink in painted)
        {
            if (ink.Kind == PdfColorantKind.Spot)
            {
                inks.Add(ink.Name);
            }
        }

        return [.. inks];
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IPageInkPreviewSession Open(int page, string[] inks) => new WispPdfPageInkPreviewSession(owner.Document, page, owner.GetPageSize(page), inks);
}
