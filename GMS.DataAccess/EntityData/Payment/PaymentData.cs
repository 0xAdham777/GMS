using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Payment;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Payment
{
    public static class PaymentData
    {
        public static async Task<PaymentDTO?> GetPaymentById(int paymentId)
        {
            using var context = new GymDbContext();

            var payment = await context.Payments
                .Where(p => p.PaymentID == paymentId)
                .Select(p => new PaymentDTO(
                    p.PaymentID,
                    p.InvoiceID,
                    p.PaymentAmount,
                    p.PaymentDate
                ))
                .FirstOrDefaultAsync();

            return payment;
        }

        public static async Task<List<PaymentDTO>> GetAllPayments()
        {
            using var context = new GymDbContext();

            return await context.Payments
                .Select(p => new PaymentDTO(
                    p.PaymentID,
                    p.InvoiceID,
                    p.PaymentAmount,
                    p.PaymentDate
                ))
                .ToListAsync();
        }

        public static async Task<List<PaymentDTO>> GetByInvoiceId(int invoiceId)
        {
            using var context = new GymDbContext();

            return await context.Payments
                .Where(p => p.InvoiceID == invoiceId)
                .Select(p => new PaymentDTO(
                    p.PaymentID,
                    p.InvoiceID,
                    p.PaymentAmount,
                    p.PaymentDate
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewPayment(PaymentDTO dto)
        {
            using var context = new GymDbContext();

            var payment = new Database.Payment
            {
                InvoiceID = dto.InvoiceID,
                PaymentAmount = dto.PaymentAmount,
                PaymentDate = dto.PaymentDate
            };

            await context.Payments.AddAsync(payment);
            await context.SaveChangesAsync();

            return payment.PaymentID;
        }

        public static async Task<bool> UpdatePayment(PaymentDTO dto)
        {
            using var context = new GymDbContext();

            var payment = await context.Payments.FindAsync(dto.PaymentID);

            if (payment == null)
                return false;

            payment.InvoiceID = dto.InvoiceID;
            payment.PaymentAmount = dto.PaymentAmount;
            payment.PaymentDate = dto.PaymentDate;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeletePayment(int paymentId)
        {
            using var context = new GymDbContext();

            var payment = await context.Payments.FirstOrDefaultAsync(p => p.PaymentID == paymentId);

            if (payment == null)
                return false;

            context.Payments.Remove(payment);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int paymentId)
        {
            using var context = new GymDbContext();
            return await context.Payments.AnyAsync(p => p.PaymentID == paymentId);
        }

        public static async Task<decimal> GetTotalPaymentsByInvoiceId(int invoiceId)
        {
            using var context = new GymDbContext();

            return await context.Payments
                .Where(p => p.InvoiceID == invoiceId)
                .SumAsync(p => p.PaymentAmount);
        }

        public static async Task<(List<PaymentDTO> Items, int TotalCount)> GetPaymentsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Payments.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.PaymentID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new PaymentDTO(e.PaymentID, e.InvoiceID, e.PaymentAmount, e.PaymentDate))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
