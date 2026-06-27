using System;
using System.IO;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Kernel.Geom;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace CRUD
{
    public class HeaderHandler : IEventHandler
    {
        private readonly string _webRootPath;

        public HeaderHandler(string webRootPath)
        {
            _webRootPath = webRootPath;
        }

        public void HandleEvent(Event currentEvent)
        {
            PdfDocumentEvent docEvent = (PdfDocumentEvent)currentEvent;

            PdfDocument pdf = docEvent.GetDocument();
            PdfPage page = docEvent.GetPage();

            Rectangle pageSize = page.GetPageSize();

            PdfCanvas pdfCanvas = new PdfCanvas(
                page.NewContentStreamBefore(),
                page.GetResources(),
                pdf);

            Canvas canvas = new Canvas(pdfCanvas, pageSize);

            Table header = new Table(new float[] { 2, 6, 2 });
            header.SetWidth(pageSize.GetWidth() - 40);

            //================ LOGO =================//
string logoPath = System.IO.Path.Combine(
    _webRootPath,
    "images",
    "logo.png"
);

            if (File.Exists(logoPath))
            {
                ImageData imageData =
                    ImageDataFactory.Create(logoPath);

                Image logo = new Image(imageData);

                logo.SetWidth(70);
                logo.SetHeight(70);

                header.AddCell(
                    new Cell()
                    .Add(logo)
                    .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                    .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                );
            }
            else
            {
                header.AddCell(
                    new Cell()
                    .Add(new Paragraph(""))
                    .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
                );
            }

            //================ COMPANY DETAILS =================//

            Cell center = new Cell();

            center.Add(
                new Paragraph("EMPLOYEE MANAGEMENT SYSTEM")
                .SetFontSize(20)
                .SetFontColor(ColorConstants.BLUE)
                .SetTextAlignment(TextAlignment.CENTER)
            );

            center.Add(
                new Paragraph("HR & Attendance Management Solution")
                .SetFontSize(11)
                .SetTextAlignment(TextAlignment.CENTER)
            );

            center.Add(
                new Paragraph("Address : Lucknow, Uttar Pradesh, India")
                .SetFontSize(9)
                .SetTextAlignment(TextAlignment.CENTER)
            );

            center.Add(
                new Paragraph("Email : admin@ems.com")
                .SetFontSize(9)
                .SetTextAlignment(TextAlignment.CENTER)
            );

            center.Add(
                new Paragraph("Phone : +91 9876543210")
                .SetFontSize(9)
                .SetTextAlignment(TextAlignment.CENTER)
            );

            center.Add(
                new Paragraph("Website : www.ems.com")
                .SetFontSize(9)
                .SetTextAlignment(TextAlignment.CENTER)
            );

            center.SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            header.AddCell(center);

            //================ DATE =================//

            Cell right = new Cell();

            right.Add(
                new Paragraph(DateTime.Now.ToString("dd-MMM-yyyy"))
                .SetFontSize(11)
                .SetTextAlignment(TextAlignment.RIGHT)
            );

            right.SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            header.AddCell(right);

            //================ HEADER POSITION =================//

            header.SetFixedPosition(
                20,
                pageSize.GetTop() - 120,
                pageSize.GetWidth() - 40
            );

            canvas.Add(header);

            //================ BLUE LINE =================//

            Table line = new Table(1);

            line.SetWidth(pageSize.GetWidth() - 40);

            line.AddCell(
                new Cell()
                .SetHeight(3)
                .SetBackgroundColor(ColorConstants.BLUE)
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
            );

            line.SetFixedPosition(
                20,
                pageSize.GetTop() - 130,
                pageSize.GetWidth() - 40
            );

            canvas.Add(line);

            canvas.Close();
        }
    }
}