// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Writes the current PDF as a separate processed copy.</summary>
/// <param name="owner">The document to copy.</param>
[DebuggerDisplay("WispPdfDocumentCopyWriter")]
internal sealed class WispPdfDocumentCopyWriter(WispPdfDocument owner) : IDocumentCopyWriter
{
    /// <inheritdoc/>
    public IDocument Document => owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ValueTask<bool> WriteCopyAsync(Stream destination, CancellationToken token) =>
        WispPdfDocumentAnnotationEditing.SaveAsync(owner, destination, null, token);
}
