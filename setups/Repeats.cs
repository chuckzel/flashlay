#:project ../src/Flashlay.Core
#:package QuestPDF@2025.7.4
#:property JsonSerializerIsReflectionEnabledByDefault=true

using Flashlay.Core;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;


List<Func<Flashcard>> fcards = [
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\elf.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\gingerbread.png"),
    () => Flashcard.FromSvgFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\bell.svg"),
    () => Flashcard.FromSvgFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\christmas-tree.svg"),
    () => Flashcard.FromSvgFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\candle.svg"),
];

int repeats = 16;

var cards = CardSet.AbsoluteGrid([
        .. fcards.SelectMany(c => Enumerable.Repeat(c().WithCustomCellStyle(s => s.Padding(4)), repeats))
    ],
    cellWidth: 20f.ToPoints(Unit.Millimetre),
    cellHeight: 30f.ToPoints(Unit.Millimetre),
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
pdf.GeneratePdf(@"t:\My Drive\teaching\kindergarten\flashcards-repeats.pdf");
pdf.ShowInCompanion();