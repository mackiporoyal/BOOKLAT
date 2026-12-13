using System;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Cores;

public interface IScannerService
{
    string decodeBarcodeOrQr(string rawInput);
    BookCopy? lookupByAccession(string accessionNumber);
    BookMaster? lookupByIsbn(string isbn);
}

public sealed class ScannerService : IScannerService
{
    private readonly BooklatDbContext _context;

    public ScannerService(BooklatDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public string decodeBarcodeOrQr(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return string.Empty;

        char[] buffer = new char[rawInput.Length];
        int count = 0;
        for (int i = 0; i < rawInput.Length; i++)
        {
            char c = char.ToUpperInvariant(rawInput[i]);
            if (char.IsLetterOrDigit(c) || c == '-')
            {
                buffer[count++] = c;
            }
        }

        return new string(buffer, 0, count);
    }

    public BookCopy? lookupByAccession(string accessionNumber)
    {
        string code = decodeBarcodeOrQr(accessionNumber);
        BookCopy[] copies = _context.BookCopies.AsNoTracking().ToArray();

        for (int i = 0; i < copies.Length; i++)
        {
            if (string.Equals(copies[i].AccessionNumber, code, StringComparison.OrdinalIgnoreCase))
            {
                return copies[i];
            }
        }

        return null;
    }

    public BookMaster? lookupByIsbn(string isbn)
    {
        string code = decodeBarcodeOrQr(isbn).Replace("-", string.Empty);
        BookMaster[] masters = _context.BookMasters.AsNoTracking().ToArray();

        for (int i = 0; i < masters.Length; i++)
        {
            string masterIsbn = (masters[i].Isbn ?? string.Empty).Replace("-", string.Empty);
            if (string.Equals(masterIsbn, code, StringComparison.OrdinalIgnoreCase))
            {
                return masters[i];
            }
        }

        return null;
    }

    public async Task PrintScannerOutputAsync(string sampleCode)
    {
        Console.WriteLine("=== SCANNER SERVICE ===");
        _ = await _context.BookCopies.AsNoTracking().ToArrayAsync();
        _ = await _context.BookMasters.AsNoTracking().ToArrayAsync();

        string decoded = decodeBarcodeOrQr(sampleCode);
        Console.WriteLine($"Raw Input: '{sampleCode}' -> Decoded: '{decoded}'");

        BookCopy? copy = lookupByAccession(decoded);
        Console.WriteLine($"Accession Lookup: {(copy != null ? $"{copy.AccessionNumber} ({copy.Status})" : "Not found")}");

        BookMaster? master = lookupByIsbn(decoded);
        Console.WriteLine($"ISBN Lookup: {(master != null ? $"{master.Title} ({master.Isbn})" : "Not found")}");
    }
}