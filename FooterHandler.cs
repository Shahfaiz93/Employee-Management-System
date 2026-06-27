using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;

using iText.Layout.Element;
using iText.Layout.Properties;

namespace CRUD
{
    public class FooterHandler : IEventHandler
    {
        public void HandleEvent(Event currentEvent)
        {
            PdfDocumentEvent docEvent = (PdfDocumentEvent)currentEvent;

            PdfDocument pdf = docEvent.GetDocument();
            PdfPage page = docEvent.GetPage();

            Rectangle pageSize = page.GetPageSize();

            PdfCanvas pdfCanvas = new PdfCanvas(
                page.NewContentStreamAfter(),
                page.GetResources(),
                pdf);

            Canvas canvas = new Canvas(pdfCanvas, pageSize);

            // Footer Table
            Table footer = new Table(1);
            footer.SetWidth(pageSize.GetWidth() - 60);

            footer.AddCell(
    new Cell()
        .Add(
            new Paragraph(
                $"Generated On : {DateTime.Now:dd-MMM-yyyy HH:mm}"
            )
            .SetFontSize(8)
            .SetTextAlignment(TextAlignment.CENTER)
        )
        .SetBackgroundColor(ColorConstants.LIGHT_GRAY)
        .SetBorder(new iText.Layout.Borders.SolidBorder(ColorConstants.GRAY, 1))
        .SetPaddingTop(3)
        .SetPaddingBottom(3)
        .SetPaddingLeft(5)
        .SetPaddingRight(5)
);
            footer.SetFixedPosition(
                30,
                15,
                pageSize.GetWidth() - 60
            );

            canvas.Add(footer);

            canvas.Close();
        }
    }
}