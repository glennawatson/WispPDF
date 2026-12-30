// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using HyperPresentation.Core.Rendering;
using HyperPresentation.Rendering.Cpu;
using WispPdf.ViewModels.Rendering;
using WispPdf.ViewModels.Services;

namespace WispPdf.Desktop.Tests;

/// <summary>A render head over the software backend, for drawing views without a window.</summary>
/// <param name="backend">The backend pages are rendered into.</param>
[DebuggerDisplay("CpuRenderHead")]
internal sealed class CpuRenderHead(CpuRenderBackend backend) : IRenderHead
{
    /// <inheritdoc/>
    public string NoticesFolder => AppContext.BaseDirectory;

    /// <inheritdoc/>
    public IRenderSurfaceFactory Surfaces => backend.Surfaces;

    /// <inheritdoc/>
    public DecodedImage? LoadImage(string path) => null;
}
