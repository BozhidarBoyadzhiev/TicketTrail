using System.IO;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using TicketTrail.Services.Documents.Models;

namespace TicketTrail.Services.Documents.Helpers;

public class PDFFileManager
{
    private readonly string uploadDirectory;

    public PDFFileManager(string uploadDirectory)
    {
        this.uploadDirectory = uploadDirectory;
    }

    public async Task<string> SavePdfFile(byte[] pdfBytes, string fileName)
    {
        string directoryPath = Path.Combine(this.uploadDirectory);
        Directory.CreateDirectory(directoryPath);
        string fullPath = Path.Combine(directoryPath, fileName);
        await File.WriteAllBytesAsync(fullPath, pdfBytes);
        return fullPath;
    }

    public async Task<PDFModel> CreatePdfModel(Document document, string fileName)
    {
        byte[] pdfData;

        using (var stream = new MemoryStream())
        {
            document.GeneratePdf(stream);
            pdfData = stream.ToArray();
        }

        return new PDFModel
        {
            FileName = fileName,
            File = pdfData,
        };
    }
}