// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WispPdf.Core.Platform;

namespace WispPdf.ViewModels.Services;

/// <summary>A file manager launcher for platforms without one.</summary>
public sealed class NullFileManagerLauncher : IFileManagerLauncher
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IObservable<bool> ShowItem(string filePath) => Signal.Return(false);
}
