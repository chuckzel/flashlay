#:project ../src/Flashlay.Core
#:package QuestPDF@2025.7.4
#:property JsonSerializerIsReflectionEnabledByDefault=true

using System.Text.RegularExpressions;
using Flashlay.Core;
using QuestPDF.Companion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

var flstring = @"t:\My Drive\teaching\kindergarten\August\Antartica\pictures\snowball.png t:\My Drive\teaching\kindergarten\August\Antartica\pictures\iceberg.png t:\My Drive\teaching\kindergarten\August\Antartica\pictures\igloo.png t:\My Drive\teaching\kindergarten\August\Antartica\pictures\penguin.jpg t:\My Drive\teaching\kindergarten\August\Antartica\pictures\seal.jpg";
List<Func<IEnumerable<Func<Flashcard>>, CardSet>> setups = [
    //A5CardSet(),
    //OddCardSet(90f, 90f, 6f),
    //OddCardSet(60f, 60f, 28f), //egg animals
    //OddCardSet(40f, 40f, 4f, 4),
    //OddCardSet(60f, 60f, 6f, 1, false), //cube?
    //OddCardSet(20f, 20f, 2f, 5),
    //OddCardSet(20f, 20f, 1f, 2),
    //OddCardSet(70f, 70f, 7f), //4x2 pics on 1 page
    OddCardSet(80f, 80f, 7f), //3x2 pics on 1 page
    //OddCardSet(90f, 90f, 6f), //2x2 pics on 1 page
    ];
bool addSilhouettes = true;
int blankSeparation = 1;


var paths = Regex.Split(flstring, @" (?=[a-zA-Z]\:\\)");

var silhouettePaths = paths.Select(p => Path.Combine(
    Path.GetDirectoryName(p)!,
    Path.GetFileNameWithoutExtension(p) + "-s.png"
)).ToList();

var blankImagePath = "C:\\Users\\chuckzel\\work\\flashlay\\blank-image-1x1.png";

if (addSilhouettes) paths = [.. paths, .. Enumerable.Repeat(blankImagePath, blankSeparation), .. silhouettePaths];

List<Func<Flashcard>> fcards = [
    .. paths.Select(p => (Func<Flashcard>)(() => Flashcard.FromRasterFile(p))),
];

var sets = setups.Select(setup => setup(fcards)).ToList();

var cardCollection = new CardCollection(
    cardSets: sets,
    pageSetup: page =>
    {
        page.Size(PageSizes.A4);
        page.MarginVertical(20);
    }
);

var pdfGenerator = new FlashcardPdfGenerator();
var pdf = pdfGenerator.GeneratePdf(cardCollection);
pdf.GeneratePdf(@"t:\My Drive\teaching\kindergarten\varcards.pdf");
pdf.ShowInCompanion();

Func<IEnumerable<Func<Flashcard>>, CardSet> OddCardSet(float w, float h, float padding, int count = 1, bool collate = true)
{
    return fcards => CardSet.AbsoluteGrid(
        collate ?
            [.. fcards.SelectMany(fc => Enumerable.Repeat(
                fc().WithCustomCellStyle(c => c.Padding(padding)),
                count))]
            : [.. Enumerable.Repeat(fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(padding))), count).SelectMany(x => x)],
        cellWidth: w.ToPoints(Unit.Millimetre),
        cellHeight: h.ToPoints(Unit.Millimetre),
        contentWidth: PageSizes.A4.Width - 40
    );
}

Func<IEnumerable<Func<Flashcard>>, CardSet> A5CardSet() =>
    fcards => CardSet.AbsoluteGrid(
        [.. fcards.Select(fc => fc().WithCustomCellStyle(c => c.Padding(20)))],
        cellWidth: PageSizes.A4.Width,
        cellHeight: PageSizes.A4.Height / 2 - 20,
        contentWidth: PageSizes.A4.Width
    );