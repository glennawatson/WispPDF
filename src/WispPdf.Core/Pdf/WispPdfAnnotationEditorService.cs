// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Signals;
using WispPdf.Core.Annotations;
using WispPdf.Core.Documents;
using WispPdf.Core.Geometry;

namespace WispPdf.Engine;

/// <summary>Provides IAnnotationEditor through the owning document.</summary>
internal sealed class WispPdfAnnotationEditorService : IAnnotationEditor
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfAnnotationEditorService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfAnnotationEditorService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public bool HasUnsavedChanges { get => WispPdfDocumentAnnotationEditing.GetHasUnsavedChanges(_owner); }

    /// <inheritdoc/>
    public string Author { get => WispPdfDocumentAnnotationEditing.GetAuthor(_owner); set => WispPdfDocumentAnnotationEditing.SetAuthor(_owner, value); }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GetAnnotations(int pageIndex, List<PageAnnotation> output) => WispPdfDocumentAnnotationEditing.GetAnnotations(
            _owner,
            pageIndex,
            output);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddMarkup(int pageIndex, AnnotationKind kind, ReadOnlySpan<PageRect> lines, uint color, string contents) => WispPdfDocumentAnnotationEditing.AddMarkup(
            _owner,
            pageIndex,
            kind,
            lines,
            color,
            contents);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddInk(int pageIndex, ReadOnlySpan<PagePoint> points, ReadOnlySpan<int> strokeLengths, uint color, float width, AnnotationKind kind) => WispPdfDocumentAnnotationEditing.AddInk(
            _owner,
            pageIndex,
            points,
            strokeLengths,
            color,
            width,
            kind);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddNote(int pageIndex, PagePoint location, string contents, uint color) => WispPdfDocumentAnnotationEditing.AddNote(
            _owner,
            pageIndex,
            location,
            contents,
            color);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddLink(int pageIndex, PageRect area, string target) => WispPdfDocumentAnnotationEditing.AddLink(_owner, pageIndex, area, target);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddCaret(int pageIndex, PagePoint location, uint color) => WispPdfDocumentAnnotationEditing.AddCaret(_owner, pageIndex, location, color);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddText(int pageIndex, PagePoint location, string text, float fontSize, uint color, AnnotationKind kind) => WispPdfDocumentAnnotationEditing.AddText(
            _owner,
            pageIndex,
            location,
            text,
            fontSize,
            color,
            kind);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddShape(int pageIndex, AnnotationKind kind, PagePoint start, PagePoint end, uint color, float width) => WispPdfDocumentAnnotationEditing.AddShape(
            _owner,
            pageIndex,
            kind,
            start,
            end,
            color,
            width);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddStamp(int pageIndex, PagePoint location, string label, uint color) => WispPdfDocumentAnnotationEditing.AddStamp(
            _owner,
            pageIndex,
            location,
            label,
            color);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddImageStamp(int pageIndex, PageRect bounds, ReadOnlySpan<byte> pixels, int width, int height) => WispPdfDocumentAnnotationEditing.AddImageStamp(
            _owner,
            pageIndex,
            bounds,
            pixels,
            width,
            height);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddPolygon(int pageIndex, AnnotationKind kind, ReadOnlySpan<PagePoint> vertices, uint color, float width) => WispPdfDocumentAnnotationEditing.AddPolygon(
            _owner,
            pageIndex,
            kind,
            vertices,
            color,
            width);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddCallout(int pageIndex, PagePoint target, PagePoint location, string text, float fontSize, uint color) => WispPdfDocumentAnnotationEditing.AddCallout(
            _owner,
            pageIndex,
            target,
            location,
            text,
            fontSize,
            color);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GetReplies(int pageIndex, int index, List<AnnotationReply> output) => WispPdfDocumentAnnotationEditing.GetReplies(
            _owner,
            pageIndex,
            index,
            output);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int AddReply(int pageIndex, int index, string contents, ReviewState state) => WispPdfDocumentAnnotationEditing.AddReply(
            _owner,
            pageIndex,
            index,
            contents,
            state);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetColor(int pageIndex, int index, uint color) => WispPdfDocumentAnnotationEditing.SetColor(
            _owner,
            pageIndex,
            index,
            color);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetContents(int pageIndex, int index, string contents) => WispPdfDocumentAnnotationEditing.SetContents(
            _owner,
            pageIndex,
            index,
            contents);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetBounds(int pageIndex, int index, PageRect bounds) => WispPdfDocumentAnnotationEditing.SetBounds(
            _owner,
            pageIndex,
            index,
            bounds);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetLineWidth(int pageIndex, int index, float width) => WispPdfDocumentAnnotationEditing.SetLineWidth(
            _owner,
            pageIndex,
            index,
            width);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetFontSize(int pageIndex, int index, float fontSize) => WispPdfDocumentAnnotationEditing.SetFontSize(
            _owner,
            pageIndex,
            index,
            fontSize);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetRemoved(int pageIndex, int index, bool removed) => WispPdfDocumentAnnotationEditing.SetRemoved(
            _owner,
            pageIndex,
            index,
            removed);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Remove(int pageIndex, int index) => WispPdfDocumentAnnotationEditing.Remove(
            _owner,
            pageIndex,
            index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Save(Stream destination) => WispPdfDocumentAnnotationEditing.Save(_owner, destination, null);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Save(Stream destination, DocumentSaveReport report) => WispPdfDocumentAnnotationEditing.Save(_owner, destination, report);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<bool> SaveToStream(Stream destination) =>
        Signal.FromAsync(token => WispPdfDocumentAnnotationEditing.SaveAsync(_owner, destination, null, token).AsTask());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<bool> SaveToStream(Stream destination, DocumentSaveReport report) =>
        Signal.FromAsync(token => WispPdfDocumentAnnotationEditing.SaveAsync(_owner, destination, report, token).AsTask());
}
