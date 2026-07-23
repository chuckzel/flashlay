#:project ../src/Flashlay.Core
#:package QuestPDF@2025.7.4
#:property JsonSerializerIsReflectionEnabledByDefault=true

using System.Text.RegularExpressions;
using Flashlay.Core;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

var flstring = @"t:\My Drive\teaching\kindergarten\flashcard pictures\reindeer.png t:\My Drive\teaching\kindergarten\flashcard pictures\walrus.png t:\My Drive\teaching\kindergarten\flashcard pictures\arctic-fox.png";
var paths = Regex.Split(flstring, @" (?=[a-zA-Z]\:\\)");

List<Func<Flashcard>> fcards = [
    .. paths.Select(p => (Func<Flashcard>)(() => Flashcard.FromRasterFile(p))),
];

var flashCards = CardSet.AbsoluteGrid(
    [.. fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(20)))],
    cellWidth: PageSizes.A4.Width,
    cellHeight: PageSizes.A4.Height / 2 - 20,
    contentWidth: PageSizes.A4.Width 
);

var cardCollection = new CardCollection(
    cardSets: [flashCards],
    pageSetup: page =>
    {
        page.Size(PageSizes.A4);
        page.MarginVertical(20);
    }
);

var pdfGenerator = new FlashcardPdfGenerator();
var pdf = pdfGenerator.GeneratePdf(cardCollection);
pdf.GeneratePdf(@"t:\My Drive\teaching\kindergarten\flashcards.pdf");
pdf.ShowInCompanion();