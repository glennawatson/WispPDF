// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using HyperPdfLibrary.Objects;

namespace WispPdf.Engine;

/// <summary>Annotation names interned once per document for editing in WispPDF.</summary>
/// <param name="Subject">The <c>/Subj</c> key.</param>
/// <param name="Text">The key holding the text of a text box or callout written here.</param>
/// <param name="FontSize">The key holding the text size of a text box or callout written here.</param>
/// <param name="Format">The key holding a formatted text box's format record.</param>
/// <param name="Removed">The key marking an annotation removed but kept; its value is the flags to restore.</param>
/// <param name="Anchor">The key holding a callout's text corner.</param>
/// <param name="PendingReply">The key under which a reply names its comment until saving.</param>
/// <param name="Callout">The <c>/FreeTextCallout</c> intent.</param>
/// <param name="TypeWriter">The <c>/FreeTextTypeWriter</c> intent.</param>
/// <param name="PolygonCloud">The <c>/PolygonCloud</c> intent.</param>
[DebuggerDisplay("AnnotationNames")]
internal sealed record AnnotationNames(
    PdfName Subject,
    PdfName Text,
    PdfName FontSize,
    PdfName Format,
    PdfName Removed,
    PdfName Anchor,
    PdfName PendingReply,
    PdfName Callout,
    PdfName TypeWriter,
    PdfName PolygonCloud)
{
    /// <summary>Interns the names in a document's name table.</summary>
    /// <param name="names">The name table.</param>
    /// <returns>The names.</returns>
    internal static AnnotationNames Create(PdfNameTable names) => new(
        names.Intern("Subj"u8),
        names.Intern("WispPDFText"u8),
        names.Intern("WispPDFFontSize"u8),
        names.Intern("WispPDFFormat"u8),
        names.Intern("WispPDFRemoved"u8),
        names.Intern("WispPDFAnchor"u8),
        names.Intern("WispPDFInReplyTo"u8),
        names.Intern("FreeTextCallout"u8),
        names.Intern("FreeTextTypeWriter"u8),
        names.Intern("PolygonCloud"u8));
}
