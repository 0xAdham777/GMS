using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Invoice;
using GMS.DataAccess.EntityData.Invoice;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Invoice
    {
        public enMode Mode = enMode.AddNew;

        public int InvoiceID { get; set; }
        public int? PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public InvoiceDTO IDTO
        {
            get { return new InvoiceDTO(InvoiceID, PersonID, CreatedByUserID, InvoiceDate, TotalAmount, DiscountAmount); }
        }

        private readonly InvoiceDTO? _OldInvoiceDTO;
        private readonly CreateInvoiceWithSubscriptionDTO? _CreateInvoiceWithSubscriptionDTO;
        private readonly CreateInvoiceWithItemDTO? _CreateInvoiceWithItemDTO;

        public Invoice(InvoiceDTO dto, enMode cMode = enMode.AddNew)
        {
            InvoiceID = dto.InvoiceID;
            PersonID = dto.PersonID;
            CreatedByUserID = dto.CreatedByUserID;
            InvoiceDate = dto.InvoiceDate;
            TotalAmount = dto.TotalAmount;
            DiscountAmount = dto.DiscountAmount;

            if (cMode == enMode.Update)
            {
                _OldInvoiceDTO = new InvoiceDTO(dto.InvoiceID, dto.PersonID, dto.CreatedByUserID,
                    dto.InvoiceDate, dto.TotalAmount, dto.DiscountAmount);
            }

            Mode = cMode;
        }

        public Invoice(CreateInvoiceWithSubscriptionDTO dto)
        {
            _CreateInvoiceWithSubscriptionDTO = dto;
            PersonID = dto.PersonID;
            CreatedByUserID = dto.CreatedByUserID;
            InvoiceDate = dto.InvoiceDate;
            TotalAmount = dto.TotalAmount;
            DiscountAmount = dto.DiscountAmount;
            Mode = enMode.AddNew;
        }

        public Invoice(CreateInvoiceWithItemDTO dto)
        {
            _CreateInvoiceWithItemDTO = dto;
            PersonID = dto.PersonID;
            CreatedByUserID = dto.CreatedByUserID;
            InvoiceDate = dto.InvoiceDate;
            TotalAmount = dto.TotalAmount;
            DiscountAmount = dto.DiscountAmount;
            Mode = enMode.AddNew;
        }

        private async Task<Result> _AddNewInvoice()
        {
            try
            {
                if (_CreateInvoiceWithSubscriptionDTO != null)
                {
                    using var context = new GymDbContext();
                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var dbInvoice = new DataAccess.Database.Invoice
                        {
                            PersonID = _CreateInvoiceWithSubscriptionDTO.PersonID,
                            CreatedByUserID = _CreateInvoiceWithSubscriptionDTO.CreatedByUserID,
                            InvoiceDate = _CreateInvoiceWithSubscriptionDTO.InvoiceDate,
                            TotalAmount = _CreateInvoiceWithSubscriptionDTO.TotalAmount,
                            DiscountAmount = _CreateInvoiceWithSubscriptionDTO.DiscountAmount
                        };

                        await context.Invoices.AddAsync(dbInvoice);
                        await context.SaveChangesAsync();

                        var dbInvoiceSub = new DataAccess.Database.InvoiceSubscription
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            SubscriptionPlanID = _CreateInvoiceWithSubscriptionDTO.SubscriptionPlanID,
                            Quantity = _CreateInvoiceWithSubscriptionDTO.Quantity,
                            UnitPrice = _CreateInvoiceWithSubscriptionDTO.UnitPrice
                        };

                        await context.InvoiceSubscriptions.AddAsync(dbInvoiceSub);
                        await context.SaveChangesAsync();

                        var dbPayment = new DataAccess.Database.Payment
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            PaymentAmount = _CreateInvoiceWithSubscriptionDTO.PaymentAmount,
                            PaymentDate = _CreateInvoiceWithSubscriptionDTO.PaymentDate
                        };

                        await context.Payments.AddAsync(dbPayment);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        InvoiceID = dbInvoice.InvoiceID;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        return Result.Fail(Messages.ExceptionError);
                    }
                }
                else if (_CreateInvoiceWithItemDTO != null)
                {
                    using var context = new GymDbContext();
                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var dbInvoice = new DataAccess.Database.Invoice
                        {
                            PersonID = _CreateInvoiceWithItemDTO.PersonID,
                            CreatedByUserID = _CreateInvoiceWithItemDTO.CreatedByUserID,
                            InvoiceDate = _CreateInvoiceWithItemDTO.InvoiceDate,
                            TotalAmount = _CreateInvoiceWithItemDTO.TotalAmount,
                            DiscountAmount = _CreateInvoiceWithItemDTO.DiscountAmount
                        };

                        await context.Invoices.AddAsync(dbInvoice);
                        await context.SaveChangesAsync();

                        var dbInvoiceItem = new DataAccess.Database.InvoiceItem
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            ProductID = _CreateInvoiceWithItemDTO.ProductID,
                            Quantity = _CreateInvoiceWithItemDTO.Quantity,
                            UnitPrice = _CreateInvoiceWithItemDTO.UnitPrice
                        };

                        await context.InvoiceItems.AddAsync(dbInvoiceItem);
                        await context.SaveChangesAsync();

                        var dbPayment = new DataAccess.Database.Payment
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            PaymentAmount = _CreateInvoiceWithItemDTO.PaymentAmount,
                            PaymentDate = _CreateInvoiceWithItemDTO.PaymentDate
                        };

                        await context.Payments.AddAsync(dbPayment);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        InvoiceID = dbInvoice.InvoiceID;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        return Result.Fail(Messages.ExceptionError);
                    }
                }
                else
                {
                    InvoiceID = await InvoiceData.AddNewInvoice(IDTO);

                    if (InvoiceID <= 0)
                        return Result.Fail(Messages.OperationFailed);
                }
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceAdded, InvoiceID);
        }

        private async Task<Result> _UpdateInvoice()
        {
            try
            {
                bool updated = await InvoiceData.UpdateInvoice(IDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceUpdated);
        }

        public static async Task<List<InvoiceDTO>> GetAllInvoices()
        {
            return await InvoiceData.GetAllInvoices();
        }

        public static async Task<Invoice?> Find(int invoiceId)
        {
            var dto = await InvoiceData.GetInvoiceById(invoiceId);

            if (dto != null)
                return new Invoice(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewInvoice();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateInvoice();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int invoiceId)
        {
            try
            {
                bool deleted = await InvoiceData.DeleteInvoice(invoiceId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceDeleted);
        }

        public static async Task<bool> Exists(int invoiceId)
        {
            return await InvoiceData.Exists(invoiceId);
        }

        public static async Task<Result<List<DebtDTO>>> AllDebts(int personId)
        {
            try
            {
                var debts = await InvoiceData.GetPersonDebts(personId);
               
                return Result<List<DebtDTO>>.Ok(Messages.OperationSucceeded, debts);
            }
            catch
            {
                return Result<List<DebtDTO>>.Fail(Messages.ExceptionError);
            }
        }

        public static async Task<(List<InvoiceDTO> Items, int TotalCount)> GetInvoicesPage(int pageNumber, int pageSize)
        {
            return await InvoiceData.GetInvoicesPage(pageNumber, pageSize);
        }
    }
}
