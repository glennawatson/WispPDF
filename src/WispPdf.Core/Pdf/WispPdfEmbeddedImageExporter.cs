// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using HyperPdfLibrary.Export;
using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Extracts embedded picture files through the library.</summary>
/// <param name="owner">The owning document.</param>
[DebuggerDisplay("WispPdfEmbeddedImageExporter: {Document.FilePath}")]
internal sealed class WispPdfEmbeddedImageExporter(WispPdfDocument owner) : IEmbeddedImageExporter
{
    /// <inheritdoc/>
    public IDocument Document => owner;

    /// <inheritdoc/>
    public async Task<int> ExportAsync(int minimumPixels, Func<string, ReadOnlyMemory<byte>, CancellationToken, Task> write, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(write);
        ObjectDisposedException.ThrowIf(owner.IsDisposed, owner);
        var written = 0;
        await foreach (var image in PdfImageExtraction.GetImagesAsync(owner.Document, minimumPixels, cancellationToken).ConfigureAwait(false))
        {
            await write(image.Name, image.Data, cancellationToken).ConfigureAwait(false);
            written++;
        }

        return written;
    }
}
