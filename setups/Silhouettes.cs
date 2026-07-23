#:project ../src/Flashlay.Core
#:package QuestPDF@2025.7.4
#:property JsonSerializerIsReflectionEnabledByDefault=true

using Flashlay.Core;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

List<Func<Flashcard>> fcards = [
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\boots.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\coat.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\gloves.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\hat.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\scarf.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\snowman.png"),
];

List<Func<Flashcard>> scards = [
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\boots-s.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\coat-s.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\gloves-s.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\hat-s.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\scarf-s.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\snowman-s.png"),
];

var silhouettes = CardSet.AbsoluteGrid(
    [.. scards.SelectMany(c => new[] {
        c().WithCustomCellStyle(c => c.Padding(8)),
        c().WithCustomCellStyle(c => c.Padding(20, Unit.Millimetre))
    })],
    cellWidth: 80f.ToPoints(Unit.Millimetre),
    cellHeight: 70f.ToPoints(Unit.Millimetre),
    contentWidth: PageSizes.A4.Width - 40
);

var objects = CardSet.AbsoluteGrid(
    [.. fcards.SelectMany(c => new[] {
        c().WithCustomCellStyle(c => c.Padding(8)),
        c().WithCustomCellStyle(c => c.Padding(20, Unit.Millimetre))
    })],
    cellWidth: 80f.ToPoints(Unit.Millimetre),
    cellHeight: 70f.ToPoints(Unit.Millimetre),
    contentWidth: PageSizes.A4.Width - 40
);

var cardCollection = new CardCollection(
    cardSets: [silhouettes, objects],
    pageSetup: page =>
    {
        page.Size(PageSizes.A4);
        page.MarginVertical(20);
    }
);

var pdfGenerator = new FlashcardPdfGenerator();
var pdf = pdfGenerator.GeneratePdf(cardCollection);
pdf.GeneratePdf(@"t:\My Drive\teaching\kindergarten\silhouettes.pdf");
pdf.ShowInCompanion();