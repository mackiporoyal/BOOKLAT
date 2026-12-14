#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BOOKLAT.Database;
using BOOKLAT.Models;
using Microsoft.EntityFrameworkCore;

namespace BOOKLAT.Core.Browse
{
    public enum CatalogScope
    {
        All = 0,
        Books = 1,
        Theses = 2
    }

    public sealed record BrowseBookItemDto(
        string Isbn,
        string Title,
        string Author,
        string SectionName,
        string CategoryName,
        int AvailableCopies,
        int TotalCopies,
        int Pages = 0,
        string Publisher = "",
        int YearPublished = 0,
        int ReturnPendingCopies = 0,
        int BorrowedCopies = 0,
        int BorrowRequestPendingCopies = 0)
    {
        public bool IsAvailable => AvailableCopies > 0;
    }

    public sealed record BrowseThesisItemDto(
        int Id,
        string Title,
        string Abstract,
        string FileLink,
        string QrCodeValue,
        bool IsBorrowable = false);

    public sealed record BrowseCatalogSnapshot(
        IReadOnlyList<BrowseBookItemDto> Books,
        IReadOnlyList<BrowseThesisItemDto> Theses);

    public sealed class BrowseCatalogService
    {
        private readonly Func<BooklatDbContext> _contextFactory;

        public BrowseCatalogService()
            : this(() => new BooklatDbContext())
        {
        }

        public BrowseCatalogService(Func<BooklatDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<BrowseCatalogSnapshot> GetCatalogAsync(CancellationToken ct = default)
        {
            await using BooklatDbContext db = _contextFactory();

            var rawBooks = await db.BookMasters
                .AsNoTracking()
                .Where(b => b.IsActive && b.DeletedByStaffId == null)
                .Select(b => new
                {
                    b.Isbn,
                    b.Title,
                    b.Author,
                    b.Pages,
                    b.Publisher,
                    b.YearPublished,
                    CategoryName = b.Category != null ? b.Category.CategoryName : "General",
                    Copies = b.Copies.Select(c => new
                    {
                        c.Status,
                        SectionName = c.Section != null ? c.Section.SectionName : "Circulation"
                    }).ToList()
                })
                .OrderBy(b => b.Title)
                .ToListAsync(ct);

            var books = new List<BrowseBookItemDto>(rawBooks.Count);
            foreach (var b in rawBooks)
            {
                string sectionName = b.Copies.Select(c => c.SectionName).FirstOrDefault() ?? "Circulation";
                int totalCopies = b.Copies.Count;
                int availableCopies = b.Copies.Count(c =>
                    string.Equals(c.Status, BookCopyStatuses.Available, StringComparison.OrdinalIgnoreCase));
                int returnPendingCopies = b.Copies.Count(c =>
                    string.Equals(c.Status, BookCopyStatuses.ReturnPending, StringComparison.OrdinalIgnoreCase));
                int borrowedCopies = b.Copies.Count(c =>
                    string.Equals(c.Status, BookCopyStatuses.Borrowed, StringComparison.OrdinalIgnoreCase));
                int borrowRequestPendingCopies = b.Copies.Count(c =>
                    string.Equals(c.Status, BookCopyStatuses.BorrowRequestPending, StringComparison.OrdinalIgnoreCase));

                books.Add(new BrowseBookItemDto(
                    b.Isbn,
                    b.Title,
                    b.Author,
                    sectionName,
                    b.CategoryName,
                    availableCopies,
                    totalCopies,
                    b.Pages,
                    b.Publisher,
                    b.YearPublished,
                    returnPendingCopies,
                    borrowedCopies,
                    borrowRequestPendingCopies));
            }

            var rawTheses = await db.Theses
                .AsNoTracking()
                .Where(t => t.IsActive && t.DeletedByStaffId == null)
                .OrderByDescending(t => t.Id)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Abstract,
                    t.FileLink
                })
                .ToListAsync(ct);

            var theses = rawTheses
                .Select(t => new BrowseThesisItemDto(
                    t.Id,
                    t.Title,
                    t.Abstract,
                    t.FileLink,
                    $"BOOKLAT-THESIS-{t.Id:D4}",
                    false))
                .ToList();

            return new BrowseCatalogSnapshot(books, theses);
        }
    }
}