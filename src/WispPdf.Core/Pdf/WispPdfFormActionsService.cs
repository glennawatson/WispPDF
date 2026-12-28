// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;
using WispPdf.Core.Forms;

namespace WispPdf.Engine;

/// <summary>Provides IFormActions through the owning document.</summary>
internal sealed class WispPdfFormActionsService : IFormActions
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfFormActionsService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfFormActionsService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<FormActionResult> RunWidgetAction(int pageIndex, int index, IFormActionHost host) =>
        Signal.FromAsync(token => WispPdfDocumentFormActions.RunWidgetActionAsync(_owner, pageIndex, index, host, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasPageActions(int pageIndex) => WispPdfDocumentFormActions.HasPageActions(_owner, pageIndex);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<FormActionResult> RunPageOpened(int pageIndex, IFormActionHost host) =>
        Signal.FromAsync(token => WispPdfDocumentFormActions.RunPageOpenedAsync(_owner, pageIndex, host, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<FormActionResult> RunPageClosed(int pageIndex, IFormActionHost host) =>
        Signal.FromAsync(token => WispPdfDocumentFormActions.RunPageClosedAsync(_owner, pageIndex, host, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<FormActionResult> RunDocumentEvent(FormDocumentEvent documentEvent, IFormActionHost host) =>
        Signal.FromAsync(token => WispPdfDocumentFormActions.RunDocumentEventAsync(_owner, documentEvent, host, token).AsTask());
}
