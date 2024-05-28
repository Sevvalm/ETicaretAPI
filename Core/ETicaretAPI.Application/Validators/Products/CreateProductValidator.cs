using ETicaretAPI.Application.ViewModels.Products;
using ETicaretAPI.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretAPI.Application.Validators.Products
{
    public class CreateProductValidator : AbstractValidator<VM_Create_Product>
    {
        public CreateProductValidator() 
        {
            RuleFor(p => p.Name).NotEmpty().NotNull().WithMessage("Lütfen ürün adı giriniz.")
                .MaximumLength(150).MinimumLength(0).WithMessage("0 ile 150 karakter arası bir ürün adı giriniz.");

            RuleFor(p => p.Price).NotEmpty().NotNull().WithMessage("Lütfen ürünün fiyatını giriniz.")
                .GreaterThanOrEqualTo(0).WithMessage("Lütfen geçerli bir fiyat giriniz.");

            RuleFor(p => p.Stock).NotEmpty().NotNull().WithMessage("Lütfen stok adedini giriniz")
                .GreaterThanOrEqualTo(0).WithMessage("Lütfen geçerli bir stok adedi giriniz");
        }
    }
}
