// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WispPdf.Core.Documents;
using WispPdf.Core.Forms;

namespace WispPdf.Engine;

/// <summary>Provides IFormHighlight through the owning document.</summary>
internal sealed class WispPdfFormHighlightService : IFormHighlight
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfFormHighlightService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfFormHighlightService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public FormHighlight Highlight { get => WispPdfDocumentFormHighlight.GetHighlight(_owner); set => WispPdfDocumentFormHighlight.SetHighlight(_owner, value); }
}
