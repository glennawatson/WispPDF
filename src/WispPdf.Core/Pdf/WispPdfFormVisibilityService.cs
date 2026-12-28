// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using HyperPdfLibrary.Document;
using HyperPdfLibrary.Forms;
using WispPdf.Core.Documents;
using WispPdf.Core.Forms;

namespace WispPdf.Engine;

/// <summary>Provides IFormVisibility through the owning document, with the library's hide action.</summary>
/// <param name="owner">The owning document.</param>
internal sealed class WispPdfFormVisibilityService(WispPdfDocument owner) : IFormVisibility
{
    /// <inheritdoc/>
    public IDocument Document => owner;

    /// <inheritdoc/>
    public bool SetHidden(string fieldName, bool hidden)
    {
        ArgumentNullException.ThrowIfNull(fieldName);
        lock (owner.EditGate)
        {
            return !owner.IsDisposed && PdfFormActions.SetHidden(PdfDocumentForms.GetForm(owner.Document), new([fieldName], hidden)) > 0;
        }
    }
}
