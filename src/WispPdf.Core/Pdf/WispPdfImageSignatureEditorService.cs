// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Annotations;
using WispPdf.Core.Documents;
using WispPdf.Core.Geometry;

namespace WispPdf.Engine;

/// <summary>Provides IImageSignatureEditor through the owning document.</summary>
internal sealed class WispPdfImageSignatureEditorService : IImageSignatureEditor
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfImageSignatureEditorService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfImageSignatureEditorService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddImageSignature(int pageIndex, PageRect bounds, ReadOnlySpan<byte> pixels, int width, int height) => WispPdfDocumentImageSignatures.AddImageSignature(
            _owner,
            pageIndex,
            bounds,
            pixels,
            width,
            height);
}
