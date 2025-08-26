using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

class StaticSurveyForm
{
    static void Main()
    {
       
        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Survey.pdf");


        Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
        doc.Open();

       
        Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);   
        Paragraph title = new Paragraph("Survey Form", titleFont);
        title.Alignment = Element.ALIGN_CENTER;
        doc.Add(title);
        doc.Add(new Paragraph("\n"));

        doc.Add(new Paragraph("1. Which features do you use? (Tick the boxes)"));
        doc.Add(new Paragraph("[ ] Search"));
        doc.Add(new Paragraph("[ ] Reports"));
        doc.Add(new Paragraph("[ ] Dashboard"));
        doc.Add(new Paragraph("[ ] Notifications\n"));

        doc.Add(new Paragraph("2. Rate our service (1 = Poor, 5 = Excellent)"));
        doc.Add(new Paragraph(" [ ] 1   [ ] 2   [ ] 3   [ ] 4   [ ] 5\n"));
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                
        doc.Add(new Paragraph("3. Your Feedback:"));
        doc.Add(new Paragraph("____________________________________________"));
        doc.Add(new Paragraph("____________________________________________"));
        doc.Add(new Paragraph("____________________________________________"));
        doc.Add(new Paragraph("\n"));

       
        doc.Close();

        Console.WriteLine("StaticSurvey.pdf created!");
    }
}
