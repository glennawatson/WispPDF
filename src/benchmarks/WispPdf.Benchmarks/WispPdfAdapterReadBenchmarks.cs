// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using WispPdf.Core.Documents;
using WispPdf.Core.Geometry;
using WispPdf.Engine;
using WispPdf.TestAssets;

namespace WispPdf.Benchmarks;

/// <summary>Measures warmed adapter rendering, text and links before and after page-reader protection.</summary>
public class WispPdfAdapterReadBenchmarks
{
    /// <summary>The pages in the existing document benchmark fixture.</summary>
    private const int Pages = 50;

    /// <summary>The warmed page.</summary>
    private const int PageIndex = Pages - 1;

    /// <summary>The rendered tile edge.</summary>
    private const int Edge = 256;

    /// <summary>The bytes in a BGRA pixel.</summary>
    private const int PixelBytes = 4;

    /// <summary>The reusable caller pixel buffer.</summary>
    private readonly byte[] _pixels = new byte[Edge * Edge * PixelBytes];

    /// <summary>The adapter opened from the same generated fixture as the document benchmarks.</summary>
    private WispPdfDocument? _document;

    /// <summary>Opens the fixture and warms the measured paths.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _document = new(BenchmarkDrawing.Open(TestPdf.Create(Pages), null, BenchmarkDrawing.CreateServices()), "adapter-read-benchmark.pdf");
        _ = WarmRead();
        _ = WarmRenderAndRead();
    }

    /// <summary>Closes the adapter.</summary>
    [GlobalCleanup]
    public void Cleanup() => _document?.Dispose();

    /// <summary>Reads the cached character and link counts through the adapter.</summary>
    /// <returns>The combined count.</returns>
    [Benchmark]
    public int WarmRead() => WispPdfText.GetCharacterCount(_document!, PageIndex) + WispPdfNavigation.GetLinks(_document!, PageIndex).Length;

    /// <summary>Renders a cached tile and reads its cached character and link counts.</summary>
    /// <returns>The combined count and render result.</returns>
    [Benchmark]
    public int WarmRenderAndRead()
    {
        var document = _document!;
        var info = new PageRenderInfo(PageIndex, 1, PageRotation.None, 0, 0, RenderFlags.Annotations);
        var rendered = WispPdfRendering.Render(document, info, new(_pixels, Edge, Edge, Edge * PixelBytes));
        return (rendered ? 1 : 0) + WispPdfText.GetCharacterCount(document, PageIndex) + WispPdfNavigation.GetLinks(document, PageIndex).Length;
    }
}
