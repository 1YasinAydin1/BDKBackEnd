using BDK.Backend.Core.Extensions;
using BDK.Backend.Entities.Dtos;
using FluentValidation;

namespace BDK.Backend.Business.ValidationRules
{
    public class TenantAddValidation : AbstractValidator<TenantAddDto>
    {
        public TenantAddValidation()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Email).NotEmpty().EmailAddress();

            RuleFor(x => x.Vkn).NotEmpty().MaximumLength(11);
            RuleFor(x => x.Vkn).Must(ControlExtensions.TcNoControl).WithMessage("TC Numarası alanı geçersiz.").When(x => x.Vkn.Length == 11);
            RuleFor(x => x.Vkn).Must(ControlExtensions.VknControl).WithMessage("Vergi Numarası alanı geçersiz.").When(x => x.Vkn.Length < 11);

        }
    }
}
