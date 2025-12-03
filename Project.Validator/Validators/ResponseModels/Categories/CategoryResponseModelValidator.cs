using FluentValidation;
using Project.Models.ResponseModels.Categories;

namespace Project.Validators.Validators.ResponseModels.Categories
{
    public class CategoryResponseModelValidator : AbstractValidator<CategoryResponseModel>
    {
        public CategoryResponseModelValidator()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("Kategori adı boş olamaz")
                .MaximumLength(100).WithMessage("Kategori adı en fazla 100 karakter olabilir");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");
        }
    }
}

