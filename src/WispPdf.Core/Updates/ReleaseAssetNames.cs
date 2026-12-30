// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

namespace WispPdf.Core.Updates;

/// <summary>Names the release file a copy of the viewer updates from, as <c>.github/workflows/release.yml</c> names them.</summary>
public static class ReleaseAssetNames
{
    /// <summary>Names the file a copy updates from.</summary>
    /// <param name="target">The copy.</param>
    /// <param name="version">The release's version, as its tag spells it.</param>
    /// <returns>The file's name, or <see langword="null"/> when the route downloads nothing or no release file suits the processor.</returns>
    public static string? For(UpdateTarget target, string version)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentException.ThrowIfNullOrEmpty(version);
        if (target.Route is UpdateRoute.DownloadPage or UpdateRoute.PackageManager)
        {
            return null;
        }

        var x64 = target.Architecture == Architecture.X64;
        if (!x64 && target.Architecture != Architecture.Arm64)
        {
            return null;
        }

        var linux = x64 ? "x86_64" : "aarch64";
        var windows = x64 ? "win-x64" : "win-arm64";
        return target.Kind switch
        {
            InstallKind.AppImage => $"WispPDF-{version}-{linux}.AppImage",
            InstallKind.DebianPackage => $"wisppdf_{version}_{(x64 ? "amd64" : "arm64")}.deb",
            InstallKind.RpmPackage => $"wisppdf-{version}-1.{linux}.rpm",
            InstallKind.WindowsInstaller => $"wisppdf-{version}-{windows}.msi",
            InstallKind.WindowsPackage => $"wisppdf-{version}-{windows}.msix",

            // Only Apple silicon has a macOS release.
            InstallKind.MacAppBundle when !x64 => target.Route == UpdateRoute.ReplaceInPlace ? $"wisppdf-{version}-osx-arm64.app.zip" : $"wisppdf-{version}-osx-arm64.dmg",
            _ => null,
        };
    }
}
