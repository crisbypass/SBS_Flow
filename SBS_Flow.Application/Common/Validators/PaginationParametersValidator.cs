using FluentValidation;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Application.Common.Validators
{
    public sealed class PaginationParametersValidator
    : AbstractValidator<PaginationParameters>
    {
        public PaginationParametersValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);
        }
    }
}
