// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides ILayerSource through the owning document.</summary>
internal sealed class WispPdfLayerSourceService : ILayerSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfLayerSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfLayerSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public DocumentLayerListMode ListMode
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => WispPdfDocumentLayers.GetListMode(_owner);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentLayer[] GetLayers() => WispPdfDocumentLayers.GetLayers(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentLayerNode[] GetLayerTree() => WispPdfDocumentLayers.GetLayerTree(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyCollection<int> GetLayerIdsOnPage(int pageIndex) => WispPdfDocumentLayers.GetLayerIdsOnPage(_owner, pageIndex);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public List<DocumentLayerConfiguration> GetConfigurations() => WispPdfDocumentLayers.GetConfigurations(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetLayerVisible(int id, bool visible) => WispPdfDocumentLayers.SetLayerVisible(
            _owner,
            id,
            visible);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SelectConfiguration(int index) => WispPdfDocumentLayers.SelectConfiguration(_owner, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ResetLayers() => WispPdfDocumentLayers.ResetLayers(_owner);
}
