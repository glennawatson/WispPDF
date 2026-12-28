// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Annotations;
using WispPdf.Core.Documents;
using WispPdf.Core.Geometry;
using WispPdf.Core.Text;

namespace WispPdf.Engine;

/// <summary>Provides ITextBoxEditor through the owning document.</summary>
internal sealed class WispPdfTextBoxEditorService : ITextBoxEditor
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfTextBoxEditorService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfTextBoxEditorService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddTextBox(int pageIndex, PagePoint location, float wrapWidth, string text, TextFormat format) => WispPdfDocumentTextBoxes.AddTextBox(
            _owner,
            pageIndex,
            location,
            wrapWidth,
            text,
            format);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TextBoxContent? GetTextBox(int pageIndex, int index) => WispPdfDocumentTextBoxes.GetTextBox(
            _owner,
            pageIndex,
            index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float GetFirstBaseline(string text, TextFormat format) => WispPdfDocumentTextBoxes.GetFirstBaseline(
            _owner,
            text,
            format);
}
