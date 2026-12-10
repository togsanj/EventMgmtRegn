using System.ComponentModel.DataAnnotations;
using EventMgmtRegn.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EventMgmtRegn.Models.ViewModels;

public class FormBuilderViewModel
{
    public Event Event { get; set; } = new();
    public List<FormField> Fields { get; set; } = new();
    public List<FieldPreset> AvailablePresets { get; set; } = new();   // jo abhi judne baaki hain
}

public class FormFieldViewModel : IValidatableObject
{
    public int EventId { get; set; }
    public int Id { get; set; }   // 0 matlab naya field

    [Required, StringLength(150, MinimumLength = 2)]
    [Display(Name = "Field label")]
    public string Label { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Field type")]
    public string FieldType { get; set; } = "text";

    [Display(Name = "This field is mandatory")]
    public bool IsRequired { get; set; }

    [StringLength(3000)]
    [Display(Name = "Options (one per line)")]
    public string? OptionsText { get; set; }

    [Display(Name = "Minimum length")] public int? MinLength { get; set; }
    [Display(Name = "Maximum length")] public int? MaxLength { get; set; }
    [Display(Name = "Minimum value")] public decimal? MinValue { get; set; }
    [Display(Name = "Maximum value")] public decimal? MaxValue { get; set; }

    [BindNever] public string? SystemKey { get; set; }   // sirf dikhane ke liye

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        var type = FormFieldOptions.FindType(FieldType);
        if (type is null)
        {
            yield return new ValidationResult("Choose a valid field type.", new[] { nameof(FieldType) });
            yield break;
        }

        if (type.IsChoice)
        {
            var options = FormFieldOptions.ParseOptions(OptionsText);
            var needed = FieldType == "checkbox" ? 1 : 2;
            if (options.Count < needed)
                yield return new ValidationResult($"Add at least {needed} option(s), one per line.",
                    new[] { nameof(OptionsText) });
            if (options.Any(o => o.Length > 100))
                yield return new ValidationResult("Each option can be at most 100 characters.",
                    new[] { nameof(OptionsText) });
        }

        if (type.IsText)
        {
            if (MinLength is < 0)
                yield return new ValidationResult("Minimum length cannot be negative.", new[] { nameof(MinLength) });
            if (MaxLength is < 1 or > 5000)
                yield return new ValidationResult("Maximum length must be between 1 and 5000.", new[] { nameof(MaxLength) });
            if (MinLength is { } mn && MaxLength is { } mx && mn > mx)
                yield return new ValidationResult("Minimum length cannot be more than maximum length.", new[] { nameof(MinLength) });
        }

        if (type.IsNumber && MinValue is { } lo && MaxValue is { } hi && lo > hi)
            yield return new ValidationResult("Minimum value cannot be more than maximum value.", new[] { nameof(MinValue) });
    }
}