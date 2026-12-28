// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Forms;
namespace WispPdf.Engine;

/// <summary>Implements DocumentFormHighlight over the document's owned state.</summary>
internal static class WispPdfDocumentFormHighlight
{
    /// <summary>Gets Highlight.</summary>
    /// <param name="self">The owning document.</param>
    /// <returns>The current value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FormHighlight GetHighlight(WispPdfDocument self) => WispPdfFormRuntime.Unpack(Volatile.Read(ref self.Highlight));

    /// <summary>Sets Highlight.</summary>
    /// <param name="self">The owning document.</param>
    /// <param name="value">The value to use.</param>
    internal static void SetHighlight(WispPdfDocument self, FormHighlight value)
    {
        // Renders hold the page read lock while they make or use the renderer, so with the write lock no renderer can be
        // made with the old tint and published after the reset below.
        if (self.IsDisposed)
        {
            return;
        }

        Volatile.Write(ref self.Highlight, WispPdfFormRuntime.Pack(value));

        // The renderer holds the tint it was made with, so the next page drawn uses a new one.
        WispPdfRendering.ResetRenderer(self);
    }
}
