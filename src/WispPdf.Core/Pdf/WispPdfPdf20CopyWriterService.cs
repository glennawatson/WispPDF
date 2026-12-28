// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Archiving;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IPdf20CopyWriter through the owning document.</summary>
internal sealed class WispPdfPdf20CopyWriterService : IPdf20CopyWriter
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfPdf20CopyWriterService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfPdf20CopyWriterService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<Pdf20CopyResult> WritePdf20Copy(Stream destination) =>
        Signal.FromAsync(token => WispPdfDocumentPdf20Copy.WriteAsync(_owner, destination, default, token));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<Pdf20CopyResult> WritePdf20Copy(Stream destination, Pdf20CopyOptions options) =>
        Signal.FromAsync(token => WispPdfDocumentPdf20Copy.WriteAsync(_owner, destination, options, token));
}
