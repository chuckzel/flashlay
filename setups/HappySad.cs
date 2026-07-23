#:project ../src/Flashlay.Core
#:package QuestPDF@2025.7.4
#:property JsonSerializerIsReflectionEnabledByDefault=true

using Flashlay.Core;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

List<Func<Flashcard>> fcards = [
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\spider.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\snowflake.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\elf.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\gingerbread.png"),

    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\sad-boy.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\sad-girl.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\sad-dog.png"),
    () => Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\sad-cat.png"),
];

var flashCards = CardSet.AbsoluteGrid(
    [.. fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(20).PaddingRight(100)))],
    cellWidth: PageSizes.A4.Height / 2 - 20,
    cellHeight: PageSizes.A4.Width / 2 - 20,
    contentWidth: PageSizes.A4.Height - 40
);

int smileyRepeats = 27;
var smileys = CardSet.AbsoluteGrid(
    [
        .. Enumerable.Repeat(Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\happy.png"), smileyRepeats),
        .. Enumerable.Repeat(Flashcard.FromRasterFile(@"t:\My Drive\teaching\kindergarten\flashcard pictures\sad.png"), smileyRepeats)
    ],
    cellWidth: 30f.ToPoints(Unit.Millimetre),
    cellHeight: 30f.ToPoints(Unit.Millimetre),
    contentWidth: PageSizes.A4.Height - 40
);
    

var cardCollection = new CardCollection(
    cardSets: [flashCards, smileys],
    pageSetup: page =>
    {
        page.Size(PageSizes.A4.Landscape());
        page.MarginVertical(20);
    }
);

var pdfGenerator = new FlashcardPdfGenerator();
var pdf = pdfGenerator.GeneratePdf(cardCollection);
pdf.GeneratePdf(@"t:\My Drive\teaching\kindergarten\flashcards-happy-sad.pdf");
pdf.ShowInCompanion();