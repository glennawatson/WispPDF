// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Forms;
using WispPdf.Core.Rendering;
using WispPdf.Core.Text.Fonts;
using WispPdf.Engine;

namespace WispPdf.ViewModels.Services;

/// <summary>Opens documents with WispPDF and applies the current fillable field tint.</summary>
[DebuggerDisplay("HighlightedWispPdfEngine")]
internal sealed class HighlightedWispPdfEngine : IDocumentEngine
{
    /// <summary>The engine that opens every document.</summary>
    private readonly WispPdfEngine _engine;

    /// <summary>Reads the tint over fillable form fields that each document opens with.</summary>
    private readonly Func<FormHighlight> _highlight;

    /// <summary>Reads the page sharpness choices that each document opens with.</summary>
    private readonly Func<RenderSharpness> _sharpness;

    /// <summary>Initializes a new instance of the <see cref="HighlightedWispPdfEngine"/> class.</summary>
    /// <param name="highlight">Reads the tint over fillable form fields.</param>
    /// <param name="sharpness">Reads the page sharpness choices.</param>
    internal HighlightedWispPdfEngine(Func<FormHighlight> highlight, Func<RenderSharpness> sharpness)
        : this(
        highlight,
        sharpness,
        new WispPdfEngine())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="HighlightedWispPdfEngine"/> class with a shared font catalog.</summary>
    /// <param name="highlight">Reads the tint over fillable form fields.</param>
    /// <param name="sharpness">Reads the page sharpness choices.</param>
    /// <param name="catalog">The installed fonts, scanned on first use.</param>
    internal HighlightedWispPdfEngine(Func<FormHighlight> highlight, Func<RenderSharpness> sharpness, Lazy<FontCatalog> catalog)
        : this(
        highlight,
        sharpness,
        WispPdfEngine.WithFontCatalog(catalog))
    {
    }

    /// <summary>Initializes a new instance of the <see cref="HighlightedWispPdfEngine"/> class around one engine.</summary>
    /// <param name="highlight">Reads the tint over fillable form fields.</param>
    /// <param name="sharpness">Reads the page sharpness choices.</param>
    /// <param name="engine">The document engine.</param>
    private HighlightedWispPdfEngine(Func<FormHighlight> highlight, Func<RenderSharpness> sharpness, WispPdfEngine engine)
    {
        ArgumentNullException.ThrowIfNull(highlight);
        ArgumentNullException.ThrowIfNull(sharpness);
        _engine = engine;
        _highlight = highlight;
        _sharpness = sharpness;
    }

    /// <inheritdoc/>
    public string Name => _engine.Name;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanOpen(string path) => _engine.CanOpen(path);

    /// <inheritdoc/>
    public IDocument Open(string path, string? password)
    {
        var document = _engine.Open(path, password);
        if (DocumentFeature<IFormHighlight>.Get(document) is { } tinted)
        {
            tinted.Highlight = _highlight();
        }

        if (DocumentFeature<IRenderSharpness>.Get(document) is { } sharp)
        {
            sharp.Sharpness = _sharpness();
        }

        return document;
    }
}
