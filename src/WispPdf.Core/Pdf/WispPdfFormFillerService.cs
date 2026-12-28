// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Documents;
using WispPdf.Core.Forms;

namespace WispPdf.Engine;

/// <summary>Provides IFormFiller through the owning document.</summary>
internal sealed class WispPdfFormFillerService : IFormFiller
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfFormFillerService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfFormFillerService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public bool HasForm { get => WispPdfDocumentFormFilling.GetHasForm(_owner); }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GetFields(int pageIndex, List<FormField> output) => WispPdfDocumentFormFilling.GetFields(
            _owner,
            pageIndex,
            output);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetText(int pageIndex, int index, string text) => WispPdfDocumentFormFilling.SetText(
            _owner,
            pageIndex,
            index,
            text);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SetChecked(int pageIndex, int index, bool isChecked) => WispPdfDocumentFormFilling.SetChecked(
            _owner,
            pageIndex,
            index,
            isChecked);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool SelectOption(int pageIndex, int index, int option) => WispPdfDocumentFormFilling.SelectOption(
            _owner,
            pageIndex,
            index,
            option);
}
