// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides ISeparationSource through the owning document.</summary>
internal sealed class WispPdfSeparationSourceService : ISeparationSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfSeparationSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfSeparationSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<DocumentSeparations> ReadSeparations() =>
        Signal.FromAsync(token => WispPdfSeparations.GetSeparationsAsync(_owner, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentSeparations GetSeparations() => WispPdfSeparations.GetSeparations(_owner);
}
