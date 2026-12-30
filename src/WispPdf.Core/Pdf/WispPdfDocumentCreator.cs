// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Creation;

namespace WispPdf.Engine;

/// <summary>Creates new PDF documents with HyperPDFLibrary.</summary>
[DebuggerDisplay("WispPdfDocumentCreator")]
public sealed class WispPdfDocumentCreator : IDocumentCreator
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<DocumentCreationResult> Create(DocumentCreationRequest request, Stream destination) =>
        Signal.FromAsync(token => DocumentCreation.CreateAsync(request, destination, token).AsTask());
}
