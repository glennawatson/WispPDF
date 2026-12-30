// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;
using WispPdf.Core.Protection;

namespace WispPdf.Engine;

/// <summary>Provides IDocumentProtector through the owning document.</summary>
internal sealed class WispPdfDocumentProtectorService : IDocumentProtector
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfDocumentProtectorService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfDocumentProtectorService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ProtectionStatus GetStatus() => WispPdfDocumentProtection.GetStatus(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<ProtectionResult> Protect(ProtectionRequest request, Stream destination) =>
        Signal.FromAsync(token => WispPdfDocumentProtection.ProtectAsync(_owner, request, destination, token));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<ProtectionResult> RemoveProtection(string? ownerPassword, Stream destination) =>
        Signal.FromAsync(token => WispPdfDocumentProtection.RemoveAsync(_owner, ownerPassword, destination, token));
}
