// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using WispPdf.ViewModels.Services;
using WispPdf.ViewModels.Viewing;

namespace WispPdf.Desktop.Views;

/// <summary>Makes the signature state once the tab shown holds a signed document, and opens the pop-ups over the pages.</summary>
[DebuggerDisplay("DocumentTabView: {Content.Header}")]
public sealed partial class DocumentTabView
{
    /// <summary>Watches the tab for what needs more than a binding: its signatures and the pop-ups over its pages.</summary>
    /// <param name="viewModel">The tab.</param>
    /// <param name="bindings">The view's bindings.</param>
    private partial void OnBound(DocumentTabViewModel viewModel, MultipleDisposable bindings)
    {
        bindings.Add(viewModel.WhenChanged(static tab => tab.SignatureCount).SubscribeSafe(count => SignatureLists.MakeSignatures(viewModel, count), ErrorTrace.Write));
        bindings.Add(PageTabPopups.Follow(viewModel, Pages));
    }
}
