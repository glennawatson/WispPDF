// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IPageContentEditor through the owning document.</summary>
internal sealed class WispPdfPageContentEditorService : IPageContentEditor
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfPageContentEditorService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfPageContentEditorService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<PageObjectInfo[]> ReadObjects(int pageIndex) =>
        Signal.FromAsync(token => WispPdfDocumentPageContentEditing.ReadObjectsAsync(_owner, pageIndex, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> Move(int pageIndex, int objectIndex, float deltaX, float deltaY) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.MoveAsync(_owner, pageIndex, objectIndex, new(deltaX, deltaY), token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> Transform(int pageIndex, int objectIndex, System.Numerics.Matrix3x2 transformation) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.TransformAsync(_owner, pageIndex, objectIndex, transformation, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> TransformMany(int pageIndex, PageObjectChange[] changes) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.TransformManyAsync(_owner, pageIndex, changes, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> DeleteMany(int pageIndex, int[] objectIndexes) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.DeleteManyAsync(_owner, pageIndex, objectIndexes, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> Copy(int pageIndex, int objectIndex, int targetPageIndex, WispPdf.Core.Geometry.PagePoint offset) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.CopyAsync(_owner, pageIndex, objectIndex, targetPageIndex, offset, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> BringToFront(int pageIndex, int objectIndex) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.BringToFrontAsync(_owner, pageIndex, objectIndex, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> BringForward(int pageIndex, int objectIndex) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.StepAsync(_owner, pageIndex, objectIndex, false, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> SendBackward(int pageIndex, int objectIndex) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.StepAsync(_owner, pageIndex, objectIndex, true, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> SendToBack(int pageIndex, int objectIndex) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.SendToBackAsync(_owner, pageIndex, objectIndex, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> SetColorsMany(int pageIndex, int[] objectIndexes, PageObjectColors colors) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.SetColorsManyAsync(_owner, pageIndex, objectIndexes, colors, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> ReplacePicture(int pageIndex, int objectIndex, ReadOnlyMemory<byte> file) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.ReplacePictureAsync(_owner, pageIndex, objectIndex, file, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> CropPicture(int pageIndex, int objectIndex, PageMargins shares) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.CropPictureAsync(_owner, pageIndex, objectIndex, shares, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<PageObjectFile> ExtractPicture(int pageIndex, int objectIndex) =>
        Signal.FromAsync(token => WispPdfDocumentPageContentEditing.ExtractPictureAsync(_owner, pageIndex, objectIndex, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> SetLookMany(int pageIndex, int[] objectIndexes, PageObjectLook look) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.SetLookManyAsync(_owner, pageIndex, objectIndexes, look, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> SetColors(int pageIndex, int objectIndex, PageObjectColors colors) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.SetColorsAsync(_owner, pageIndex, objectIndex, colors, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<PageObjectStyle> ReadStyle(int pageIndex, int objectIndex) =>
        Signal.FromAsync(token => WispPdfDocumentPageContentEditing.ReadStyleAsync(_owner, pageIndex, objectIndex, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> Add(int pageIndex, PageObjectDraft draft) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentAdding.AddAsync(_owner, pageIndex, in draft, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> AddPicture(int pageIndex, WispPdf.Core.Geometry.PageRect area, ReadOnlyMemory<byte> file) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentAdding.AddPictureAsync(_owner, pageIndex, area, file, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> Delete(int pageIndex, int objectIndex) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.DeleteAsync(_owner, pageIndex, objectIndex, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> ReplaceText(int pageIndex, int objectIndex, string text) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.ReplaceTextAsync(_owner, pageIndex, objectIndex, text, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> ReflowParagraph(int pageIndex, int[] objectIndexes, string text) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.ReflowParagraphAsync(_owner, pageIndex, objectIndexes, text, token).ConfigureAwait(false);
            return RxVoid.Default;
        });

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<RxVoid> RestyleText(int pageIndex, int objectIndex, PageTextStyle style) =>
        Signal.FromAsync(async token =>
        {
            await WispPdfDocumentPageContentEditing.RestyleTextAsync(_owner, pageIndex, objectIndex, style, token).ConfigureAwait(false);
            return RxVoid.Default;
        });
}
