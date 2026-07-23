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

var cards = CardSet.AbsoluteGrid(
    [.. fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(20))),
    .. scards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(20)))
    ],
    cellWidth: 90f.ToPoints(Unit.Millimetre),
    cellHeight: 90f.ToPoints(Unit.Millimetre),
    contentWidth: PageSizes.A4.Width - 40
);

var cardCollection = new CardCollection(
    cardSets: [cards],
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