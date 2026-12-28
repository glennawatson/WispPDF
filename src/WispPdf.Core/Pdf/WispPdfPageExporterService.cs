// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Printing;

namespace WispPdf.Engine;

/// <summary>Provides IPageExporter through the owning document.</summary>
internal sealed class WispPdfPageExporterService : IPageExporter
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfPageExporterService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfPageExporterService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ExportPages(ReadOnlySpan<int> pages, in SheetLayout layout, Stream destination) => WispPdfDocumentPageExport.ExportPages(
            _owner,
            pages,
            in layout,
            destination);
}
