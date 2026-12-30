// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Attachments;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IAttachmentSource through the owning document.</summary>
internal sealed class WispPdfAttachmentSourceService : IAttachmentSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfAttachmentSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfAttachmentSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentAttachment[] GetAttachments() => WispPdfDocumentAttachments.GetAttachments(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PortfolioSummary? GetPortfolioSummary() => WispPdfDocumentAttachments.GetPortfolioSummary(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SaveAttachment(int index, Stream destination) => WispPdfDocumentAttachments.SaveAttachment(
            _owner,
            index,
            destination);
}
