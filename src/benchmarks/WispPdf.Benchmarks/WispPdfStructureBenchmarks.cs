// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using WispPdf.Core.Reading;
using WispPdf.Engine;
using WispPdf.TestAssets;

namespace WispPdf.Benchmarks;

/// <summary>
/// Measures the reading view's tagged blocks, including matching glyphs to the page's characters.
/// <see cref="ReadingOrderBenchmarks.ReadTags"/> measures the tagged blocks on the same document. Allocations come from
/// the EventPipe trace.
/// </summary>
public class WispPdfStructureBenchmarks
{
    /// <summary>The tagged blocks, reused.</summary>
    private readonly List<TaggedBlock> _blocks = [];

    /// <summary>The tagged document's file, for the adapter.</summary>
    private string _path = string.Empty;

    /// <summary>The tagged document opened through the adapter.</summary>
    private WispPdfDocument _adapter = null!;

    /// <summary>Opens the document and installs a font that gives glyphs their text.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _path = Path.Combine(Path.GetTempPath(), $"structure-benchmark-{Guid.NewGuid():N}.pdf");
        File.WriteAllBytes(_path, TestPdf.CreateTagged());
        _adapter = (WispPdfDocument)new WispPdfEngine(static dictionary => new StructureBenchmarkFont(dictionary)).Open(_path, null);
        _ = WispPdfTagged.GetTaggedBlocksNative(_adapter, 0, _blocks);
    }

    /// <summary>Closes the document.</summary>
    [GlobalCleanup]
    public void Cleanup()
    {
        _adapter.Dispose();
        File.Delete(_path);
    }

    /// <summary>Produces the reading view's tagged blocks natively, including matching glyphs to the page's characters.</summary>
    /// <returns>The block count.</returns>
    [Benchmark]
    public int NativeTaggedBlocks()
    {
        _blocks.Clear();
        _ = WispPdfTagged.GetTaggedBlocksNative(_adapter, 0, _blocks);
        return _blocks.Count;
    }
}
