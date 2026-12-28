// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using HyperPdfLibrary.Document;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Takes hidden information out of a document.</summary>
internal sealed class WispPdfDocumentSanitizerService : IDocumentSanitizer
{
    /// <summary>The document.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfDocumentSanitizerService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfDocumentSanitizerService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public SanitizeSummary Sanitize(SanitizeChoices choices)
    {
        ArgumentNullException.ThrowIfNull(choices);
        lock (_owner.EditGate)
        {
            ObjectDisposedException.ThrowIf(_owner.IsDisposed, _owner);
            var report = PdfDocumentSanitizer.Sanitize(_owner.Document, new(choices.Metadata, choices.Scripts, choices.Attachments, choices.Comments));
            WispPdfNavigation.PagesEdited(_owner);
            return new(report.Scripts, report.Attachments, report.Comments, report.MetadataCleared);
        }
    }
}
