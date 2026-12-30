// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using HyperPresentation.Core.Rendering;
using HyperPresentation.Windowing.Windows;
using WispPdf.Core;
using WispPdf.Engine;
using WispPdf.ViewModels.Rendering;
using WispPdf.ViewModels.Services;

namespace WispPdf.Desktop;

/// <summary>The render head of the native viewer: tiles come from the window's render backend.</summary>
/// <param name="window">The window the viewer draws into.</param>
[DebuggerDisplay("WindowRenderHead: {window.Backend.Kind}")]
public sealed class WindowRenderHead(IPlatformWindow window) : IRenderHead
{
    /// <inheritdoc/>
    public string NoticesFolder => AppDataFolder.Folder;

    /// <inheritdoc/>
    public IRenderSurfaceFactory Surfaces => window.Backend.Surfaces;

    /// <inheritdoc/>
    public DecodedImage? LoadImage(string path) =>
        string.IsNullOrEmpty(path) || WispPdfPictureFiles.Read(path, CancellationToken.None) is not { } picture
            ? null
            : new(Path.GetFileName(path), picture.Pixels, picture.Width, picture.Height);
}
