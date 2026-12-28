// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IDocumentMediaSource through the owning document.</summary>
/// <param name="owner">The owning document.</param>
internal sealed class WispPdfDocumentMediaSourceService(WispPdfDocument owner) : IDocumentMediaSource
{
    /// <inheritdoc/>
    public IDocument Document => owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentMedia[] GetMedia() => WispPdfDocumentMediaItems.GetMedia(owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SaveMedia(int index, Stream destination) => WispPdfDocumentMediaItems.SaveMedia(owner, index, destination);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentModelPreview? RenderModelPreview(int index, int width, int height, CancellationToken cancellationToken) =>
        WispPdfDocumentMediaItems.RenderModelPreview(owner, index, width, height, cancellationToken);
}
