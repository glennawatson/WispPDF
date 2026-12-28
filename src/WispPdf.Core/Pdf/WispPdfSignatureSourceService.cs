// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Signatures;

namespace WispPdf.Engine;

/// <summary>Provides ISignatureSource through the owning document.</summary>
internal sealed class WispPdfSignatureSourceService : ISignatureSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfSignatureSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfSignatureSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public int SignatureCount { get => WispPdfDocumentSignatures.GetSignatureCount(_owner); }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public RawSignature[] GetSignatures() => WispPdfDocumentSignatures.GetSignatures(_owner);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DocumentSignature[] ValidateSignatures(CancellationToken cancellationToken) =>
        WispPdfDocumentSignatures.Validate(_owner, cancellationToken);
}
