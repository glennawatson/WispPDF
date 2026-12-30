// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Archiving;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IArchiveCopyWriter through the owning document.</summary>
internal sealed class WispPdfArchiveCopyWriterService : IArchiveCopyWriter
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfArchiveCopyWriterService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfArchiveCopyWriterService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<ArchiveCopyResult> WriteArchiveCopy(Stream destination, ArchiveLevel level) =>
        Signal.FromAsync(token => WispPdfDocumentArchiveCopy.WriteAsync(_owner, destination, level, token));
}
