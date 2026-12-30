// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;
using WispPdf.Core.Signatures.Signing;

namespace WispPdf.Engine;

/// <summary>Provides IDocumentSigner through the owning document.</summary>
internal sealed class WispPdfSignerService : IDocumentSigner
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfSignerService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfSignerService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public SigningPreview Preview(in SigningRequest request) => WispPdfDocumentSigning.Preview(_owner, request);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<SigningOutcome> Sign(X509Certificate2 certificate, SigningRequest request, ISignatureTimestamper? timestamper) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.SignAsync(_owner, certificate, request, timestamper, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<SigningOutcome> Sign(ISignatureProvider provider, SigningRequest request, ISignatureTimestamper? timestamper) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.SignAsync(_owner, provider, request, timestamper, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<IPendingSignature> Prepare(SignerIdentity identity, SigningRequest request, ISignatureTimestamper? timestamper) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.PrepareAsync(_owner, identity, request, timestamper, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<SigningOutcome> Complete(IPendingSignature pending, ReadOnlyMemory<byte> signature) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.CompleteAsync(pending, signature, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<SigningOutcome> CompleteWithContainer(IPendingSignature pending, ReadOnlyMemory<byte> container) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.CompleteWithContainerAsync(pending, container, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<SigningOutcome> AddValidationData(ISignatureRevocationSource source, bool includeVri) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.AddValidationDataAsync(_owner, source, includeVri, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<SigningOutcome> AddDocumentTimestamp(ISignatureTimestamper timestamper, SigningDigest digest) =>
        Signal.FromAsync(token => WispPdfDocumentSigning.AddDocumentTimestampAsync(_owner, timestamper, digest, token).AsTask());
}
