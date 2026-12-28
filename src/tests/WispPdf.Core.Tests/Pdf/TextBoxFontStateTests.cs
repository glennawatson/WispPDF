// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WispPdf.Core.Text.Fonts;
using WispPdf.TestAssets;

namespace WispPdf.Engine.Tests;

/// <summary>Checks annotation font caches follow the viewer engine's lifetime.</summary>
public sealed class TextBoxFontStateTests
{
    /// <summary>The built-in face used by this test.</summary>
    private const string Helvetica = "Helvetica";

    /// <summary>The family of the faces made up for the miss tests.</summary>
    private const string TestFamily = "Family";

    /// <summary>One engine shares its font cache while separate engines keep independent caches.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task FontStateFollowsEngineInstance()
    {
        var bytes = TestPdf.Create(1);
        var shared = new WispPdfEngine();
        using var first = new WispPdfTestDocument(bytes, shared);
        using var second = new WispPdfTestDocument(bytes, shared);
        using var separate = new WispPdfTestDocument(bytes, new WispPdfEngine());

        await Assert.That(ReferenceEquals(first.Editor.FontState, second.Editor.FontState)).IsTrue();
        await Assert.That(ReferenceEquals(first.Editor.FontState, separate.Editor.FontState)).IsFalse();

        var sharedShaper = StandardTextShaper.For(first.Editor.FontState, Helvetica, false, false);
        var reusedShaper = StandardTextShaper.For(second.Editor.FontState, Helvetica, false, false);
        var separateShaper = StandardTextShaper.For(separate.Editor.FontState, Helvetica, false, false);
        await Assert.That(ReferenceEquals(sharedShaper, reusedShaper)).IsTrue();
        await Assert.That(ReferenceEquals(sharedShaper, separateShaper)).IsFalse();
    }

    /// <summary>A face found to lack a character is not read again for text with that character, but is for other text.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task FaceThatLacksACharacterIsNotReadAgain()
    {
        var state = new TextBoxFontState(new(static () => FontCatalog.Empty));
        var face = new FontFace(TestFamily, "Regular", "missing.ttf", 0);
        var other = new FontFace(TestFamily, "Bold", "other.ttf", 0);

        state.NoteLacks(face, '͸');

        await Assert.That(state.KnownToLack(face, "abc͸")).IsTrue();
        await Assert.That(state.KnownToLack(face, "abc")).IsFalse();
        await Assert.That(state.KnownToLack(other, "abc͸")).IsFalse();
    }

    /// <summary>A face whose file cannot be used is skipped for every text.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task UnreadableFaceIsSkippedForAnyText()
    {
        var state = new TextBoxFontState(new(static () => FontCatalog.Empty));
        var face = new FontFace(TestFamily, "Regular", "missing.ttf", 0);

        state.NoteUnreadable(face);

        await Assert.That(state.KnownToLack(face, "abc")).IsTrue();
        await Assert.That(state.KnownToLack(face, string.Empty)).IsTrue();
    }

    /// <summary>An engine uses the host's registered catalog for its documents.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task FontCatalogFollowsEngineRegistration()
    {
        var catalog = new Lazy<FontCatalog>(static () => FontCatalog.Empty);
        using var document = new WispPdfTestDocument(TestPdf.Create(1), WispPdfEngine.WithFontCatalog(catalog));

        await Assert.That(WispPdfAnnotationReading.GetFontCatalog(document.Editor)).IsSameReferenceAs(FontCatalog.Empty);
    }
}
