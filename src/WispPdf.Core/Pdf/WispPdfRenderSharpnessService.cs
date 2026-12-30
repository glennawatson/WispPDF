// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WispPdf.Core.Documents;
using WispPdf.Core.Rendering;

namespace WispPdf.Engine;

/// <summary>Provides IRenderSharpness through the owning document.</summary>
internal sealed class WispPdfRenderSharpnessService : IRenderSharpness
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfRenderSharpnessService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfRenderSharpnessService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public RenderSharpness Sharpness { get => WispPdfDocumentRenderSharpness.GetSharpness(_owner); set => WispPdfDocumentRenderSharpness.SetSharpness(_owner, value); }
}
