// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;
using WispPdf.Core.Redaction;

namespace WispPdf.Engine;

/// <summary>Provides IDocumentRedactor through the owning document.</summary>
internal sealed class WispPdfDocumentRedactorService : IDocumentRedactor
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfDocumentRedactorService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfDocumentRedactorService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RedactionReport> Apply(Stream destination, RedactionSettings settings) =>
        Signal.FromAsync(token => ApplyAsync(destination, settings, token));

    /// <summary>Runs Apply against the library.</summary>
    /// <param name="destination">The destination.</param>
    /// <param name="settings">The settings.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>The library's task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Task<RedactionReport> ApplyAsync(Stream destination, RedactionSettings settings, CancellationToken cancellationToken) => WispPdfDocumentRedaction.ApplyAsync(
            _owner,
            destination,
            settings,
            cancellationToken);
}
