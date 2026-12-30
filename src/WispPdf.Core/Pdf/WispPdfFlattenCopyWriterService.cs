// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;
using WispPdf.Core.Flattening;

namespace WispPdf.Engine;

/// <summary>Provides IFlattenCopyWriter through the owning document.</summary>
internal sealed class WispPdfFlattenCopyWriterService : IFlattenCopyWriter
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfFlattenCopyWriterService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfFlattenCopyWriterService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<FlattenCopyResult> WriteFlattenedCopy(Stream destination, FlattenCopyOptions options) =>
        Signal.FromAsync(token => WispPdfDocumentFlattenCopy.WriteAsync(_owner, destination, options, token));
}
