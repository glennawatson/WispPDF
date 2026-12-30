// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WispPdf.Core.Annotations;
using WispPdf.Core.Archiving;
using WispPdf.Core.Attachments;
using WispPdf.Core.Documents;
using WispPdf.Core.Exporting;
using WispPdf.Core.Flattening;
using WispPdf.Core.Forms;
using WispPdf.Core.Ocr;
using WispPdf.Core.Optimizing;
using WispPdf.Core.Printing;
using WispPdf.Core.Protection;
using WispPdf.Core.Reading;
using WispPdf.Core.Redaction;
using WispPdf.Core.Rendering;
using WispPdf.Core.Signatures;
using WispPdf.Core.Signatures.Signing;
using WispPdf.Core.Text;
namespace WispPdf.Engine;

/// <summary>Resolves supported services without reflection, activation or stored tables.</summary>
internal static class WispPdfFeatureRegistry
{
    /// <summary>The number of feature slots a document holds.</summary>
    private const int SlotCount = (int)FeatureSlot.DocumentComparer + 1;

    /// <summary>Gets a stable service while leaving feature resources lazy.</summary>
    /// <param name="owner">The owning document.</param>
    /// <param name="featureType">The feature interface type.</param>
    /// <returns>The feature, or null when unsupported.</returns>
    internal static IDocumentFeature? Get(WispPdfDocument owner, Type featureType)
    {
        lock (owner.EditGate)
        {
            ObjectDisposedException.ThrowIf(owner.IsDisposed, owner);
            return GetOpen(owner, featureType);
        }
    }

    /// <summary>Resolves a feature with the owner gate held.</summary>
    /// <param name="owner">The owning document.</param>
    /// <param name="featureType">The feature interface type.</param>
    /// <returns>The feature, or null when unsupported.</returns>
    private static IDocumentFeature? GetOpen(WispPdfDocument owner, Type featureType)
    {
        var slot = WispPdfFeatureRegistry.SlotOf(featureType);
        if (slot == FeatureSlot.None)
        {
            return null;
        }

        var slots = owner.FeatureSlots ??= new IDocumentFeature?[SlotCount];
        var feature = slots[(int)slot] ??= WispPdfFeatureRegistry.Create(owner, slot);
        return feature;
    }

    /// <summary>Finds the slot of a feature interface.</summary>
    /// <param name="featureType">The feature interface type.</param>
    /// <returns>The slot, or <see cref="FeatureSlot.None"/>.</returns>
    private static FeatureSlot SlotOf(Type featureType)
    {
        var slot = WispPdfFeatureRegistry.DocumentSlotOf(featureType);
        if (slot == FeatureSlot.None)
        {
            slot = WispPdfFeatureRegistry.EditingSlotOf(featureType);
        }

        return slot == FeatureSlot.None ? WispPdfFeatureRegistry.FormSlotOf(featureType) : slot;
    }

    /// <summary>Finds the slot of a document service interface.</summary>
    /// <param name="featureType">The feature interface type.</param>
    /// <returns>The slot, or <see cref="FeatureSlot.None"/>.</returns>
    private static FeatureSlot DocumentSlotOf(Type featureType) => featureType switch
    {
        _ when featureType == typeof(IAttachmentSource) => FeatureSlot.Attachments,
        _ when featureType == typeof(ISignatureSource) => FeatureSlot.Signatures,
        _ when featureType == typeof(IContentCheck) => FeatureSlot.ContentCheck,
        _ when featureType == typeof(ILayerSource) => FeatureSlot.Layers,
        _ when featureType == typeof(IDocumentOptimizer) => FeatureSlot.Optimizer,
        _ when featureType == typeof(IDocumentRedactor) => FeatureSlot.Redactor,
        _ when featureType == typeof(ITaggedStructureSource) => FeatureSlot.TaggedStructure,
        _ when featureType == typeof(IArchiveCopyWriter) => FeatureSlot.ArchiveCopyWriter,
        _ when featureType == typeof(IPdf20CopyWriter) => FeatureSlot.Pdf20CopyWriter,
        _ when featureType == typeof(ISeparationSource) => FeatureSlot.Separations,
        _ when featureType == typeof(ITextLayoutSource) => FeatureSlot.TextLayout,
        _ when featureType == typeof(IDocumentRequirements) => FeatureSlot.Requirements,
        _ when featureType == typeof(IDocumentProtector) => FeatureSlot.Protector,
        _ when featureType == typeof(IFlattenCopyWriter) => FeatureSlot.FlattenCopyWriter,
        _ when featureType == typeof(IDocumentSigner) => FeatureSlot.Signer,
        _ when featureType == typeof(IRenderSharpness) => FeatureSlot.RenderSharpness,
        _ when featureType == typeof(IIdleRenderMemory) => FeatureSlot.IdleRenderMemory,
        _ when featureType == typeof(IDocumentPartSource) => FeatureSlot.PartSource,
        _ when featureType == typeof(IPageSemanticSource) => FeatureSlot.PageSemantics,
        _ when featureType == typeof(IFormVisibility) => FeatureSlot.FormVisibility,
        _ when featureType == typeof(IDocumentMediaSource) => FeatureSlot.MediaSource,
        _ when featureType == typeof(IPageFileExporter) => FeatureSlot.PageFileExporter,
        _ when featureType == typeof(IPageContentEditor) => FeatureSlot.PageContentEditor,
        _ when featureType == typeof(IPageDecorator) => FeatureSlot.PageDecorator,
        _ when featureType == typeof(IDocumentSanitizer) => FeatureSlot.DocumentSanitizer,
        _ when featureType == typeof(IDocumentTextExporter) => FeatureSlot.DocumentTextExporter,
        _ when featureType == typeof(IDocumentCopyWriter) => FeatureSlot.DocumentCopyWriter,
        _ when featureType == typeof(IDocumentComparer) => FeatureSlot.DocumentComparer,
        _ => FeatureSlot.None,
    };

    /// <summary>Finds the slot of an editing service interface.</summary>
    /// <param name="featureType">The feature interface type.</param>
    /// <returns>The slot, or <see cref="FeatureSlot.None"/>.</returns>
    private static FeatureSlot EditingSlotOf(Type featureType) => featureType switch
    {
        _ when featureType == typeof(IPageManagementSource) => FeatureSlot.PageManagement,
        _ when featureType == typeof(IAnnotationEditor) => FeatureSlot.AnnotationEditor,
        _ when featureType == typeof(ITextBoxEditor) => FeatureSlot.TextBoxEditor,
        _ when featureType == typeof(IImageSignatureEditor) => FeatureSlot.ImageSignatureEditor,
        _ when featureType == typeof(ITextLayerWriter) => FeatureSlot.TextLayerWriter,
        _ when featureType == typeof(IPageExporter) => FeatureSlot.PageExporter,
        _ when featureType == typeof(ITagEditor) => FeatureSlot.TagEditor,
        _ => FeatureSlot.None,
    };

    /// <summary>Finds the slot of a form service interface.</summary>
    /// <param name="featureType">The feature interface type.</param>
    /// <returns>The slot, or <see cref="FeatureSlot.None"/>.</returns>
    private static FeatureSlot FormSlotOf(Type featureType) => featureType switch
    {
        _ when featureType == typeof(IFormOrder) => FeatureSlot.FormOrder,
        _ when featureType == typeof(IFormActions) => FeatureSlot.FormActions,
        _ when featureType == typeof(IFormHighlight) => FeatureSlot.FormHighlight,
        _ when featureType == typeof(IFormFiller) => FeatureSlot.FormFiller,
        _ when featureType == typeof(IFormDesigner) => FeatureSlot.FormDesigner,
        _ when featureType == typeof(ICommentDataExchange) => FeatureSlot.CommentDataExchange,
        _ when featureType == typeof(IFormDataExporter) => FeatureSlot.FormDataExporter,
        _ when featureType == typeof(IFormDataImporter) => FeatureSlot.FormDataImporter,
        _ when featureType == typeof(IPageInkPreview) => FeatureSlot.PageInkPreview,
        _ when featureType == typeof(IEmbeddedImageExporter) => FeatureSlot.EmbeddedImageExporter,
        _ => FeatureSlot.None,
    };

    /// <summary>Creates one lightweight service borrowing the document's resources.</summary>
    /// <param name="owner">The owning document.</param>
    /// <param name="slot">The service's slot.</param>
    /// <returns>The service.</returns>
    private static IDocumentFeature Create(WispPdfDocument owner, FeatureSlot slot) => slot switch
    {
        FeatureSlot.Requirements => new WispPdfRequirementsService(owner),
        FeatureSlot.Protector => new WispPdfDocumentProtectorService(owner),
        FeatureSlot.FormDesigner => new WispPdfFormDesignerService(owner),
        FeatureSlot.FlattenCopyWriter => new WispPdfFlattenCopyWriterService(owner),
        FeatureSlot.Signer => new WispPdfSignerService(owner),
        FeatureSlot.TagEditor => new WispPdfTagEditorService(owner),
        FeatureSlot.RenderSharpness => new WispPdfRenderSharpnessService(owner),
        FeatureSlot.IdleRenderMemory => new WispPdfIdleRenderMemoryService(owner),
        FeatureSlot.PartSource => new WispPdfDocumentPartSourceService(owner),
        FeatureSlot.PageSemantics => new WispPdfPageSemanticSourceService(owner),
        FeatureSlot.FormVisibility => new WispPdfFormVisibilityService(owner),
        FeatureSlot.MediaSource => new WispPdfDocumentMediaSourceService(owner),
        FeatureSlot.PageFileExporter => new WispPdfPageFileExporterService(owner),
        FeatureSlot.PageContentEditor => new WispPdfPageContentEditorService(owner),
        FeatureSlot.PageDecorator => new WispPdfPageDecoratorService(owner),
        FeatureSlot.DocumentSanitizer => new WispPdfDocumentSanitizerService(owner),
        FeatureSlot.CommentDataExchange => new WispPdfCommentDataExchange(owner),
        FeatureSlot.FormDataExporter => new WispPdfFormDataExporterService(owner),
        FeatureSlot.DocumentTextExporter => new WispPdfDocumentTextExporterService(owner),
        FeatureSlot.DocumentCopyWriter => new WispPdfDocumentCopyWriter(owner),
        FeatureSlot.DocumentComparer => new WispPdfDocumentComparerService(owner),
        FeatureSlot.FormDataImporter => new WispPdfFormDataImporter(owner),
        FeatureSlot.PageInkPreview => new WispPdfPageInkPreview(owner),
        FeatureSlot.EmbeddedImageExporter => new WispPdfEmbeddedImageExporter(owner),
        <=FeatureSlot.TextLayout => WispPdfFeatureRegistry.CreateDocumentService(owner, slot),
        <= FeatureSlot.PageExporter => WispPdfFeatureRegistry.CreateEditingService(owner, slot),
        _ => WispPdfFeatureRegistry.CreateFormService(owner, slot),
    };

    /// <summary>Creates a document service.</summary>
    /// <param name="owner">The owning document.</param>
    /// <param name="slot">The service's slot.</param>
    /// <returns>The service.</returns>
    private static IDocumentFeature CreateDocumentService(WispPdfDocument owner, FeatureSlot slot) => slot switch
    {
        FeatureSlot.Attachments => new WispPdfAttachmentSourceService(owner),
        FeatureSlot.Signatures => new WispPdfSignatureSourceService(owner),
        FeatureSlot.ContentCheck => new WispPdfContentCheckService(owner),
        FeatureSlot.Layers => new WispPdfLayerSourceService(owner),
        FeatureSlot.Optimizer => new WispPdfDocumentOptimizerService(owner),
        FeatureSlot.Redactor => new WispPdfDocumentRedactorService(owner),
        FeatureSlot.TaggedStructure => new WispPdfTaggedStructureSourceService(owner),
        FeatureSlot.ArchiveCopyWriter => new WispPdfArchiveCopyWriterService(owner),
        FeatureSlot.Pdf20CopyWriter => new WispPdfPdf20CopyWriterService(owner),
        FeatureSlot.FlattenCopyWriter => new WispPdfFlattenCopyWriterService(owner),
        FeatureSlot.Separations => new WispPdfSeparationSourceService(owner),
        _ => new WispPdfTextLayoutSourceService(owner),
    };

    /// <summary>Creates an editing service.</summary>
    /// <param name="owner">The owning document.</param>
    /// <param name="slot">The service's slot.</param>
    /// <returns>The service.</returns>
    private static IDocumentFeature CreateEditingService(WispPdfDocument owner, FeatureSlot slot) => slot switch
    {
        FeatureSlot.PageManagement => new WispPdfPageManagementSourceService(owner),
        FeatureSlot.AnnotationEditor => new WispPdfAnnotationEditorService(owner),
        FeatureSlot.TextBoxEditor => new WispPdfTextBoxEditorService(owner),
        FeatureSlot.ImageSignatureEditor => new WispPdfImageSignatureEditorService(owner),
        FeatureSlot.TextLayerWriter => new WispPdfTextLayerWriterService(owner),
        _ => new WispPdfPageExporterService(owner),
    };

    /// <summary>Creates a form service.</summary>
    /// <param name="owner">The owning document.</param>
    /// <param name="slot">The service's slot.</param>
    /// <returns>The service.</returns>
    private static IDocumentFeature CreateFormService(WispPdfDocument owner, FeatureSlot slot) => slot switch
    {
        FeatureSlot.FormOrder => new WispPdfFormOrderService(owner),
        FeatureSlot.FormActions => new WispPdfFormActionsService(owner),
        FeatureSlot.FormHighlight => new WispPdfFormHighlightService(owner),
        _ => new WispPdfFormFillerService(owner),
    };
}
