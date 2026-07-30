using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Invoice;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Invoice
{
    public static class InvoiceData
    {
        public static async Task<List<DebtDTO>> GetPersonDebts(int personId)
        {
            using var context = new GymDbContext();

            var invoices = await context.Invoices
                .Where(i => i.PersonID == personId)
                .Select(i => new
                {
                    i.InvoiceID,
                    i.InvoiceDate,
                    NetAmount = i.TotalAmount - i.DiscountAmount
                })
                .ToListAsync();

            var invoiceIds = invoices.Select(i => i.InvoiceID).ToList();

            var paymentSums = await context.Payments
                .Where(p => invoiceIds.Contains(p.InvoiceID))
                .GroupBy(p => p.InvoiceID)
                .Select(g => new
                {
                    InvoiceID = g.Key,
                    TotalPaid = g.Sum(p => (decimal?)p.PaymentAmount) ?? 0
                })
                .ToListAsync();

            var paymentLookup = paymentSums.ToDictionary(p => p.InvoiceID, p => p.TotalPaid);

            return invoices
                .Select(i =>
                {
                    var paid = paymentLookup.GetValueOrDefault(i.InvoiceID, 0);
                    return new DebtDTO
                    {
                        InvoiceID = i.InvoiceID,
                        InvoiceDate = i.InvoiceDate,
                        NetAmount = i.NetAmount,
                        TotalPaid = paid,
                        RemainingBalance = i.NetAmount - paid
                    };
                })
                .Where(d => d.RemainingBalance > 0)
                .OrderByDescending(d => d.InvoiceDate)
                .ToList();
        }
        public static async Task<InvoiceDTO?> GetInvoiceById(int invoiceId)
        {
            using var context = new GymDbContext();

            var invoice = await context.Invoices
                .Where(i => i.InvoiceID == invoiceId)
                .Select(i => new InvoiceDTO(
                    i.InvoiceID,
                    i.PersonID,
                    i.CreatedByUserID,
                    i.InvoiceDate,
                    i.TotalAmount,
                    i.DiscountAmount
                ))
                .FirstOrDefaultAsync();

            return invoice;
        }

        public static async Task<List<InvoiceDTO>> GetAllInvoices()
        {
            using var context = new GymDbContext();

            return await context.Invoices
                .Select(i => new InvoiceDTO(
                    i.InvoiceID,
                    i.PersonID,
                    i.CreatedByUserID,
                    i.InvoiceDate,
                    i.TotalAmount,
                    i.DiscountAmount
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewInvoice(InvoiceDTO dto)
        {
            using var context = new GymDbContext();

            var invoice = new Database.Invoice
            {
                PersonID = dto.PersonID,
                CreatedByUserID = dto.CreatedByUserID,
                InvoiceDate = dto.InvoiceDate,
                TotalAmount = dto.TotalAmount,
                DiscountAmount = dto.DiscountAmount
            };

            await context.Invoices.AddAsync(invoice);
            await context.SaveChangesAsync();

            return invoice.InvoiceID;
        }

        public static async Task<bool> UpdateInvoice(InvoiceDTO dto)
        {
            using var context = new GymDbContext();

            var invoice = await context.Invoices.FindAsync(dto.InvoiceID);

            if (invoice == null)
                return false;

            invoice.PersonID = dto.PersonID;
            invoice.CreatedByUserID = dto.CreatedByUserID;
            invoice.InvoiceDate = dto.InvoiceDate;
            invoice.TotalAmount = dto.TotalAmount;
            invoice.DiscountAmount = dto.DiscountAmount;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteInvoice(int invoiceId)
        {
            using var context = new GymDbContext();

            var invoice = await context.Invoices.FirstOrDefaultAsync(i => i.InvoiceID == invoiceId);

            if (invoice == null)
                return false;

            context.Invoices.Remove(invoice);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int invoiceId)
        {
            using var context = new GymDbContext();
            return await context.Invoices.AnyAsync(i => i.InvoiceID == invoiceId);
        }

        public static async Task<bool> HasInvoiceItems(int invoiceId)
        {
            using var context = new GymDbContext();
            return await context.InvoiceItems.AnyAsync(ii => ii.InvoiceID == invoiceId);
        }

        public static async Task<bool> HasInvoiceSubscriptions(int invoiceId)
        {
            using var context = new GymDbContext();
            return await context.InvoiceSubscriptions.AnyAsync(ins => ins.InvoiceID == invoiceId);
        }

        public static async Task<bool> HasPayments(int invoiceId)
        {
            using var context = new GymDbContext();
            return await context.Payments.AnyAsync(p => p.InvoiceID == invoiceId);
        }

        public static async Task<(List<InvoiceDTO> Items, int TotalCount)> GetInvoicesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Invoices.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.InvoiceID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new InvoiceDTO(e.InvoiceID, e.PersonID, e.CreatedByUserID, e.InvoiceDate, e.TotalAmount, e.DiscountAmount))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
