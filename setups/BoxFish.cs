#:project ../src/Flashlay.Core
#:package QuestPDF@2025.7.4
#:property JsonSerializerIsReflectionEnabledByDefault=true

using System.Text.RegularExpressions;
using Flashlay.Core;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

var flstring = @"t:\My Drive\teaching\kindergarten\flashcard pictures\polar-bear.jpg t:\My Drive\teaching\kindergarten\flashcard pictures\seal.png t:\My Drive\teaching\kindergarten\flashcard pictures\fish.jpg t:\My Drive\teaching\kindergarten\flashcard pictures\penguin.jpg";
var paths = Regex.Split(flstring, @" (?=[a-zA-Z]\:\\)");

List<Func<Flashcard>> fcards = [
    .. paths.Select(p => (Func<Flashcard>)(() => Flashcard.FromRasterFile(p))),
];

var boxCards = CardSet.AbsoluteGrid(
    [.. fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(4)))],
    cellWidth: 40f.ToPoints(Unit.Millimetre),
    cellHeight: 40f.ToPoints(Unit.Millimetre),
    contentWidth: PageSizes.A4.Width - 40
);

var fishCards = CardSet.AbsoluteGrid([
        .. fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(8))),
    ],
    cellWidth: 60f.ToPoints(Unit.Millimetre),
    cellHeight: 60f.ToPoints(Unit.Millimetre),
    contentWidth: PageSizes.A4.Width - 40
);

var cardCollection = new CardCollection(
    cardSets: [fishCards, boxCards],
    pageSetup: page =>
    {
        page.Size(PageSizes.A4);
        page.MarginVertical(20);
    }
);

var pdfGenerator = new FlashcardPdfGenerator();
var pdf = pdfGenerator.GeneratePdf(cardCollection);
pdf.GeneratePdf(@"t:\My Drive\teaching\kindergarten\boxfishcards.pdf");
pdf.ShowInCompanion();