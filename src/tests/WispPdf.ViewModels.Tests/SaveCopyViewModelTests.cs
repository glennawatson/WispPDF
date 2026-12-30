// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Primitives;

namespace WispPdf.ViewModels.Tests;

/// <summary>Verifies the format, output and status of the Save Copy window.</summary>
public sealed class SaveCopyViewModelTests
{
    /// <summary>The document that must stay intact.</summary>
    private const string SourceName = "report.pdf";

    /// <summary>The name chosen by the user.</summary>
    private const string DestinationName = "chosen.pdf";

    /// <summary>The progress at which a copy is complete.</summary>
    private const double Complete = 100;

    /// <summary>Bounds the wait for a writer to start or respond to cancellation.</summary>
    private static readonly TimeSpan WriterTimeout = TimeSpan.FromSeconds(30);

    /// <summary>Each format suggests its own name and reports the file the user actually chose.</summary>
    /// <param name="format">The format selected in the window.</param>
    /// <param name="suggested">The file name offered to the user.</param>
    /// <param name="summary">A detail specific to the selected writer.</param>
    /// <param name="token">Cancels the test.</param>
    /// <returns>The test run.</returns>
    [Test]
    [Arguments(SaveCopyFormat.Standard, "report (copy).pdf", "standard PDF copy")]
    [Arguments(SaveCopyFormat.Optimized, "report (optimised).pdf", "Saved 50%")]
    [Arguments(SaveCopyFormat.Archive, "report (PDF-A).pdf", "PDF/A-2b")]
    [Arguments(SaveCopyFormat.Pdf20, "report (PDF 2.0).pdf", "PDF 2.0 file")]
    [Arguments(SaveCopyFormat.Flattened, "report (flattened).pdf", "The form was removed")]
    public async Task SavesOnlyTheSelectedFormat(SaveCopyFormat format, string suggested, string summary, CancellationToken token)
    {
        using var test = new TestServices();
        var source = test.CreateDocument(SourceName, 1);
        var original = await File.ReadAllBytesAsync(source, token);
        var destination = Path.Combine(test.Directory, DestinationName);
        var writers = new Writers();
        using var window = writers.Open(source);
        window.SelectedFormat = window.Formats.Single(choice => choice.Format == format);
        string? offered = null;
        using var picker = window.SaveInteraction.RegisterHandler(context =>
        {
            offered = context.Input;
            context.SetOutput(destination);
        });

        _ = await window.SaveCommand.Execute().ToTask(token);

        using (Assert.Multiple())
        {
            await Assert.That(offered).IsEqualTo(suggested);
            await Assert.That(window.FileName).IsEqualTo(SourceName);
            await Assert.That(window.IsStandardFormat).IsEqualTo(format == SaveCopyFormat.Standard);
            await Assert.That(window.IsOptimizeFormat).IsEqualTo(format == SaveCopyFormat.Optimized);
            await Assert.That(window.IsArchiveFormat).IsEqualTo(format == SaveCopyFormat.Archive);
            await Assert.That(window.IsPdf20Format).IsEqualTo(format == SaveCopyFormat.Pdf20);
            await Assert.That(window.IsFlattenFormat).IsEqualTo(format == SaveCopyFormat.Flattened);
            await Assert.That(writers.Optimizer.Calls).IsEqualTo(window.IsOptimizeFormat ? 1 : 0);
            await Assert.That(writers.Archive.Calls).IsEqualTo(window.IsArchiveFormat ? 1 : 0);
            await Assert.That(writers.Pdf20.Calls).IsEqualTo(window.IsPdf20Format ? 1 : 0);
            await Assert.That(writers.Flatten.Calls).IsEqualTo(window.IsFlattenFormat ? 1 : 0);
            await Assert.That((await File.ReadAllBytesAsync(source, token)).AsSpan().SequenceEqual(original)).IsTrue();
            await Assert.That(new FileInfo(destination).Length).IsGreaterThan(0);
            await Assert.That(window.SavedPath).IsEqualTo(destination);
            await Assert.That(window.ResultText).Contains(DestinationName);
            await Assert.That(window.ResultText).Contains(summary);
            await Assert.That(window.ProgressPercent).IsEqualTo(Complete);
            await Assert.That(window.StatusText).IsEqualTo("Done. The copy is saved.");
            await Assert.That(window.Error).IsNull();
            await Assert.That(window.IsRunning).IsFalse();
            await Assert.That(window.IsBusy).IsFalse();
        }

        var result = window.ResultText;
        var selected = window.SelectedFormat;
        window.SelectedFormat = window.Formats.First(choice => choice.Format != format);
        await Assert.That(window.SavedPath).IsNull();
        await Assert.That(window.ResultText).IsEmpty();
        window.SelectedFormat = selected;
        LocalisationRefresh.Refresh(window);
        await Assert.That(window.ResultText).IsEqualTo(result);
        await Assert.That(window.SavedPath).IsEqualTo(destination);

        if (format == SaveCopyFormat.Standard)
        {
            await Assert.That((await File.ReadAllBytesAsync(destination, token)).AsSpan().SequenceEqual(original)).IsTrue();
        }
    }

    /// <summary>No format may replace the open file. Dismissing the next picker clears the warning.</summary>
    /// <param name="token">Cancels the test.</param>
    /// <returns>The test run.</returns>
    [Test]
    public async Task RefusesTheSourceAndHonoursPickerCancellation(CancellationToken token)
    {
        using var test = new TestServices();
        var source = test.CreateDocument(SourceName, 1);
        var original = await File.ReadAllBytesAsync(source, token);
        var writers = new Writers();
        using var window = writers.Open(source);
        string? path = null;
        using var picker = window.SaveInteraction.RegisterHandler(context => context.SetOutput(path));
        foreach (var choice in window.Formats)
        {
            window.SelectedFormat = choice;
            path = source;
            _ = await window.SaveCommand.Execute().ToTask(token);
            await Assert.That(window.Error).Contains("replace the file you have open");

            path = null;
            _ = await window.SaveCommand.Execute().ToTask(token);
            await Assert.That(window.Error).IsNull();
            await Assert.That(window.SavedPath).IsNull();
            await Assert.That(window.ResultText).IsEmpty();
        }

        await Assert.That(writers.Optimizer.Calls + writers.Archive.Calls + writers.Pdf20.Calls + writers.Flatten.Calls).IsEqualTo(0);
        await Assert.That((await File.ReadAllBytesAsync(source, token)).AsSpan().SequenceEqual(original)).IsTrue();
    }

    /// <summary>A format that cannot represent the document explains why and preserves the previous file.</summary>
    /// <param name="format">The requested conversion.</param>
    /// <param name="token">Cancels the test.</param>
    /// <returns>The test run.</returns>
    [Test]
    [Arguments(SaveCopyFormat.Archive)]
    [Arguments(SaveCopyFormat.Pdf20)]
    [Arguments(SaveCopyFormat.Flattened)]
    public async Task RefusedConversionKeepsExistingFile(SaveCopyFormat format, CancellationToken token)
    {
        const string reason = "A font is missing.";
        using var test = new TestServices();
        var destination = test.CreateDocument(DestinationName, 1);
        var previous = await File.ReadAllBytesAsync(destination, token);
        var writers = new Writers { Archive = new() { Problems = [new(reason, "6.2.3")] }, Pdf20 = new() { Problems = [new(reason, "9.6")] }, Flatten = new() { Problems = [new(reason, "12.5")] } };
        using var window = writers.Open(test.CreateDocument(SourceName, 1));
        window.SelectedFormat = window.Formats.Single(choice => choice.Format == format);
        using var picker = window.SaveInteraction.RegisterHandler(context => context.SetOutput(destination));

        _ = await window.SaveCommand.Execute().ToTask(token);

        using (Assert.Multiple())
        {
            await Assert.That(window.ResultText).Contains(reason);
            await Assert.That(window.SavedPath).IsNull();
            await Assert.That(window.Error).IsNull();
            await Assert.That(window.ProgressPercent).IsEqualTo(0);
            await Assert.That((await File.ReadAllBytesAsync(destination, token)).AsSpan().SequenceEqual(previous)).IsTrue();
            _ = await Assert.That(Directory.EnumerateFiles(test.Directory, $"{DestinationName}*")).HasSingleItem();
        }
    }

    /// <summary>A failed write shows an error and removes any unfinished output.</summary>
    /// <param name="format">The requested format.</param>
    /// <param name="token">Cancels the test.</param>
    /// <returns>The test run.</returns>
    [Test]
    [Arguments(SaveCopyFormat.Standard)]
    [Arguments(SaveCopyFormat.Optimized)]
    [Arguments(SaveCopyFormat.Archive)]
    [Arguments(SaveCopyFormat.Pdf20)]
    [Arguments(SaveCopyFormat.Flattened)]
    public async Task WriteFailureLeavesNoCopy(SaveCopyFormat format, CancellationToken token)
    {
        using var test = new TestServices();
        var destination = Path.Combine(test.Directory, DestinationName);
        var writers = new Writers();
        var failure = new IOException("Disk full.");
        writers.Optimizer.Failure = failure;
        writers.Archive.Failure = failure;
        writers.Pdf20.Failure = failure;
        writers.Flatten.Failure = failure;

        // The standard copy reads the source directly, so a missing source exercises its I/O failure path.
        using var window = writers.Open(Path.Combine(test.Directory, SourceName));
        window.SelectedFormat = window.Formats.Single(choice => choice.Format == format);
        using var picker = window.SaveInteraction.RegisterHandler(context => context.SetOutput(destination));

        _ = await window.SaveCommand.Execute().ToTask(token);

        using (Assert.Multiple())
        {
            await Assert.That(window.StatusText).IsEqualTo("The copy was not saved.");
            await Assert.That(window.Error).Contains("Could not save the copy");
            await Assert.That(window.Error).Contains(format == SaveCopyFormat.Standard ? SourceName : failure.Message);
            await Assert.That(window.SavedPath).IsNull();
            await Assert.That(window.IsRunning).IsFalse();
            await Assert.That(window.IsBusy).IsFalse();
            await Assert.That(window.ProgressPercent).IsEqualTo(0);
            await Assert.That(Directory.EnumerateFiles(test.Directory, $"{DestinationName}*")).IsEmpty();
        }
    }

    /// <summary>The window can stop each running writer before it replaces the destination.</summary>
    /// <param name="format">The requested conversion.</param>
    /// <param name="token">Cancels the test.</param>
    /// <returns>The test run.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The format has no conversion writer.</exception>
    [Test]
    [Arguments(SaveCopyFormat.Optimized)]
    [Arguments(SaveCopyFormat.Archive)]
    [Arguments(SaveCopyFormat.Pdf20)]
    [Arguments(SaveCopyFormat.Flattened)]
    public async Task CancellingStopsTheSelectedWriter(SaveCopyFormat format, CancellationToken token)
    {
        using var test = new TestServices();
        var destination = Path.Combine(test.Directory, DestinationName);
        var writers = new Writers();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        writers.Optimizer.Gate = gate;
        writers.Archive.Gate = gate;
        writers.Pdf20.Gate = gate;
        writers.Flatten.Gate = gate;
        var started = format switch
        {
            SaveCopyFormat.Optimized => writers.Optimizer.Started,
            SaveCopyFormat.Archive => writers.Archive.Started,
            SaveCopyFormat.Pdf20 => writers.Pdf20.Started,
            SaveCopyFormat.Flattened => writers.Flatten.Started,
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
        using var window = writers.Open(test.CreateDocument(SourceName, 1));
        window.SelectedFormat = window.Formats.Single(choice => choice.Format == format);
        using var picker = window.SaveInteraction.RegisterHandler(context => context.SetOutput(destination));
        try
        {
            var save = window.SaveCommand.Execute().ToTask(token);
            await started.Task.WaitAsync(WriterTimeout, token);
            await Assert.That(window.IsRunning).IsTrue();
            await Assert.That(window.IsBusy).IsEqualTo(format != SaveCopyFormat.Optimized);
            _ = await window.CancelCommand.Execute().ToTask(token);
            _ = await save.WaitAsync(WriterTimeout, token);
        }
        finally
        {
            _ = gate.TrySetResult();
        }

        using (Assert.Multiple())
        {
            await Assert.That(window.IsRunning).IsFalse();
            await Assert.That(window.IsBusy).IsFalse();
            await Assert.That(window.StatusText).IsEqualTo("Cancelled. No file was saved.");
            await Assert.That(window.Error).IsNull();
            await Assert.That(window.SavedPath).IsNull();
            await Assert.That(Directory.EnumerateFiles(test.Directory, $"{DestinationName}*")).IsEmpty();
        }
    }

    /// <summary>The test writers let each format record exactly what the window asks it to do.</summary>
    private sealed record Writers
    {
        /// <summary>Gets the optimiser.</summary>
        internal FakeOptimizer Optimizer { get; } = new();

        /// <summary>Gets the PDF/A writer.</summary>
        internal FakeArchiveCopyWriter Archive { get; init; } = new();

        /// <summary>Gets the PDF 2.0 writer.</summary>
        internal FakePdf20CopyWriter Pdf20 { get; init; } = new();

        /// <summary>Gets the writer that flattens fields and annotations.</summary>
        internal FakeFlattenCopyWriter Flatten { get; init; } = new();

        /// <summary>Creates the window and its format settings for one file.</summary>
        /// <param name="path">The open file.</param>
        /// <returns>The window that owns the format settings.</returns>
        internal SaveCopyViewModel Open(string path) =>
            new(new(Optimizer, path, "en"), new(Archive, path), new(Pdf20, path), new(Flatten, path), path, null, null);
    }
}
