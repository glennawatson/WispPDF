// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using HyperPdfLibrary.Export;
using WispPdf.Core.Documents;
using WispPdf.Core.Text;

namespace WispPdf.Engine;

/// <summary>Writes the text of every page through the library's text export.</summary>
/// <param name="owner">The owning document.</param>
internal sealed class WispPdfDocumentTextExporterService(WispPdfDocument owner) : IDocumentTextExporter
{
    /// <inheritdoc/>
    public IDocument Document => owner;

    /// <inheritdoc/>
    public Task WriteAsync(TextWriter output, DocumentTextFormat format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(output);
        ObjectDisposedException.ThrowIf(owner.IsDisposed, owner);
        return format switch
        {
            DocumentTextFormat.Html => PdfTextExport.WriteHtmlAsync(owner.Document, output, cancellationToken),
            DocumentTextFormat.Markdown => PdfTextExport.WriteMarkdownAsync(owner.Document, output, cancellationToken),
            _ => PlainTextExport.WritePlainAsync(owner.Document, output, cancellationToken),
        };
    }
}
