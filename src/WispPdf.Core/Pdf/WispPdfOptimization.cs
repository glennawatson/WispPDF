// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using HyperPdfLibrary.Document;
namespace WispPdf.Engine;

/// <summary>Implements Optimization over the document's owned state.</summary>
internal static class WispPdfOptimization
{
    /// <summary>Copies the open document with its unsaved edits while no edit or save runs, so the optimiser works without holding the edit gate.</summary>
    /// <param name="self">The owning document.</param>
    /// <returns>The snapshot, which the caller disposes. It borrows the open document's security handler and file, so disposing it leaves the document readable.</returns>
    /// <exception cref="ObjectDisposedException">The document was closed.</exception>
    internal static PdfDocument TakeSnapshot(WispPdfDocument self)
    {
        lock (self.EditGate)
        {
            return WispPdfAnnotationOptimization.OpenSnapshot(WispPdfAnnotationStateAccess.GetAnnotations(self)) ?? throw new ObjectDisposedException(self.GetType().FullName);
        }
    }
}
