// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using HyperCodecs;
using HyperCodecs.Platform.Audio;
using HyperCodecs.Platform.Video;
using WispPdf.Core.Platform;
using WispPdf.Platform.Linux.DBus;
using WispPdf.Platform.Linux.Kde;
using WispPdf.Platform.Linux.Recent;

namespace WispPdf.Platform.Linux;

/// <summary>
/// KDE Plasma: colours and font from <c>kdeglobals</c>, Dolphin through <c>org.freedesktop.FileManager1</c>, the shared
/// <c>recently-used.xbel</c>, printing through the XDG portal and a single window claimed on the session bus. The
/// freedesktop parts work on other Linux desktops too.
/// </summary>
[DebuggerDisplay("KdePlatform: {Name}")]
public sealed class KdePlatform : IDesktopPlatform
{
    /// <inheritdoc/>
    public string Name => "KDE Plasma";

    /// <inheritdoc/>
    public IDesktopThemeSource? ThemeSource { get; } = new KdeThemeSource();

    /// <inheritdoc/>
    public IFileManagerLauncher FileManager { get; } = new DBusFileManagerLauncher();

    /// <inheritdoc/>
    public IRecentDocumentStore RecentDocuments { get; } = new XbelRecentDocumentStore();

    /// <inheritdoc/>
    public IPrintService Printer { get; } = new LinuxPrintService();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IStreamingAudioOutput CreateStreamingAudioOutput() => PlatformAudioOutputs.Create() ?? NullStreamingAudioOutput.Instance;

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VideoDecoder? CreateVideoDecoder(MediaTrack track) => PlatformVideoDecoders.Create(track);
}
