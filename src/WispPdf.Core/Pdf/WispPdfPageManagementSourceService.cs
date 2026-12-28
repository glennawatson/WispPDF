// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WispPdf.Core.Documents;

namespace WispPdf.Engine;

/// <summary>Provides IPageManagementSource through the owning document.</summary>
internal sealed class WispPdfPageManagementSourceService : IPageManagementSource
{
    /// <summary>The document owning this feature's resources.</summary>
    private readonly WispPdfDocument _owner;

    /// <summary>Initializes a new instance of the <see cref="WispPdfPageManagementSourceService"/> class.</summary>
    /// <param name="owner">The owning document.</param>
    internal WispPdfPageManagementSourceService(WispPdfDocument owner) => _owner = owner;

    /// <inheritdoc/>
    public IDocument Document => _owner;

    /// <inheritdoc/>
    public IPageManager PageManager { get => WispPdfDocumentPageManagement.GetPageManager(_owner); }
}
