// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Reading;

namespace WispPdf.Engine;

/// <summary>Provides ITaggedStructureSource through the owning document.</summary>
internal sealed class WispPdfTaggedStructureSourceService : ITaggedStructureSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfTaggedStructureSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfTaggedStructureSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool GetTaggedBlocks(int pageIndex, List<TaggedBlock> output) => WispPdfDocumentTaggedStructure.GetTaggedBlocks(
            _owner,
            pageIndex,
            output);
}
