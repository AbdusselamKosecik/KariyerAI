using FluentValidation;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Commands;

public record AddCreditsCommand(
    Guid CompanyId,
    int Amount,
    string CreditType) : IRequest<bool>;

public class AddCreditsCommandValidator : AbstractValidator<AddCreditsCommand>
{
    public AddCreditsCommandValidator()
    {
        RuleFor(x => x.CompanyId)
   .NotEmpty().WithMessage("validation.company_id_required");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("validation.amount_greater_than_zero");

        RuleFor(x => x.CreditType)
            .NotEmpty().WithMessage("validation.credit_type_required");
    }
}

public class AddCreditsCommandHandler : IRequestHandler<AddCreditsCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AddCreditsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AddCreditsCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.CompanyId);

        if (request.CreditType.Equals("ai", StringComparison.OrdinalIgnoreCase))
        {
            var transaction = new AiCreditTransaction
            {
                Id = Guid.CreateVersion7(),
                CompanyId = request.CompanyId,
                Amount = request.Amount,
                TransactionType = CreditTransactionType.Added,
                Description = $"Added {request.Amount} AI credits.",
                CreatedAt = DateTime.UtcNow
            };

            _context.AiCreditTransactions.Add(transaction); 
        }
        else if (request.CreditType.Equals("listing", StringComparison.OrdinalIgnoreCase))
        {
            var transaction = new ListingCreditTransaction
            {
                Id = Guid.CreateVersion7(),
                CompanyId = request.CompanyId,
                Amount = request.Amount,
                TransactionType = CreditTransactionType.Added,
                Description = $"Added {request.Amount} listing credits.",
                CreatedAt = DateTime.UtcNow
            };

            _context.ListingCreditTransactions.Add(transaction); 
        }
        else
        {
            throw new BusinessRuleException("errors.invalid_credit_type");
        }


        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
 