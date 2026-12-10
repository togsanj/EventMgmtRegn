using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class FormBuilderService : IFormBuilderService
{
    private const int MaxFields = 30;

    private readonly IEventRepository _events;
    private readonly IFormFieldRepository _fields;

    public FormBuilderService(IEventRepository events, IFormFieldRepository fields)
    {
        _events = events;
        _fields = fields;
    }

    private async Task<bool> OwnsAsync(int eventId, int organizationId) =>
        await _events.GetByIdAsync(eventId, organizationId) is not null;

    // Preset pehle se form me hai ya nahi
    private static bool IsSame(FormField f, FieldPreset p) =>
        (p.SystemKey != null && f.SystemKey == p.SystemKey)
        || string.Equals(f.Label, p.Label, StringComparison.OrdinalIgnoreCase);

    public async Task<FormBuilderViewModel?> GetBuilderAsync(int eventId, int organizationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        await _fields.SeedDefaultsAsync(eventId);
        var fields = await _fields.GetByEventAsync(eventId);

        return new FormBuilderViewModel
        {
            Event = ev,
            Fields = fields,
            AvailablePresets = FormFieldOptions.Presets.Where(p => !fields.Any(f => IsSame(f, p))).ToList()
        };
    }

    public async Task<ServiceResult> AddPresetAsync(int organizationId, int eventId, string presetKey)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();

        var preset = FormFieldOptions.FindPreset(presetKey);
        if (preset is null) return ServiceResult.Fail("Unknown field.");

        var fields = await _fields.GetByEventAsync(eventId);
        if (fields.Count >= MaxFields) return ServiceResult.Fail($"A form can have at most {MaxFields} fields.");
        if (fields.Any(f => IsSame(f, preset))) return ServiceResult.Fail("This field is already in the form.");

        var id = await _fields.AddAsync(new FormField
        {
            EventId = eventId,
            SystemKey = preset.SystemKey,
            Label = preset.Label,
            FieldType = preset.FieldType,
            IsRequired = preset.IsRequired,
            Options = preset.Options?.ToList() ?? new(),
            MinValue = preset.MinValue,
            MaxValue = preset.MaxValue
        });
        return ServiceResult.Ok(id);
    }

    public async Task<FormFieldViewModel?> GetFieldFormAsync(int organizationId, int eventId, int fieldId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return null;
        if (fieldId == 0) return new FormFieldViewModel { EventId = eventId };

        var f = (await _fields.GetByEventAsync(eventId)).FirstOrDefault(x => x.Id == fieldId);
        if (f is null || f.IsLocked) return null;   // Full Name / Email edit nahi hote

        return new FormFieldViewModel
        {
            EventId = eventId,
            Id = f.Id,
            Label = f.Label,
            FieldType = f.FieldType,
            IsRequired = f.IsRequired,
            OptionsText = string.Join("\n", f.Options),
            MinLength = f.MinLength,
            MaxLength = f.MaxLength,
            MinValue = f.MinValue,
            MaxValue = f.MaxValue,
            SystemKey = f.SystemKey
        };
    }

    public async Task<ServiceResult> SaveFieldAsync(int organizationId, FormFieldViewModel model)
    {
        if (!await OwnsAsync(model.EventId, organizationId)) return ServiceResult.Missing();

        var fields = await _fields.GetByEventAsync(model.EventId);

        FormField? existing = null;
        if (model.Id > 0)
        {
            existing = fields.FirstOrDefault(f => f.Id == model.Id);
            if (existing is null) return ServiceResult.Missing();
            if (existing.IsLocked) return ServiceResult.Fail("This field is fixed and cannot be changed.");
        }
        else if (fields.Count >= MaxFields)
        {
            return ServiceResult.Fail($"A form can have at most {MaxFields} fields.");
        }

        var label = model.Label.Trim();
        if (fields.Any(f => f.Id != model.Id && string.Equals(f.Label, label, StringComparison.OrdinalIgnoreCase)))
            return ServiceResult.Fail("A field with this label already exists.");

        // Phone ka type hamesha phone rehta hai, form se aaye type ko nahi maante
        var type = existing?.SystemKey == "Phone" ? "phone" : model.FieldType;
        var info = FormFieldOptions.FindType(type);
        if (info is null) return ServiceResult.Fail("Choose a valid field type.");

        // Type ke hisaab se sirf kaam ke rules rakhte hain, baaki hata dete hain
        var field = new FormField
        {
            Id = model.Id,
            EventId = model.EventId,
            SystemKey = existing?.SystemKey,
            Label = label,
            FieldType = type,
            IsRequired = model.IsRequired,
            Options = info.IsChoice ? FormFieldOptions.ParseOptions(model.OptionsText) : new(),
            MinLength = info.IsText ? model.MinLength : null,
            MaxLength = info.IsText ? model.MaxLength : null,
            MinValue = info.IsNumber ? model.MinValue : null,
            MaxValue = info.IsNumber ? model.MaxValue : null
        };

        if (existing is null)
            return ServiceResult.Ok(await _fields.AddAsync(field));

        return await _fields.UpdateAsync(field)
            ? ServiceResult.Ok(field.Id)
            : ServiceResult.Fail("Field could not be saved.");
    }

    public async Task<ServiceResult> MoveFieldAsync(int organizationId, int eventId, int fieldId, bool up)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();
        await _fields.MoveAsync(fieldId, eventId, up);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteFieldAsync(int organizationId, int eventId, int fieldId)
    {
        if (!await OwnsAsync(eventId, organizationId)) return ServiceResult.Missing();

        var f = (await _fields.GetByEventAsync(eventId)).FirstOrDefault(x => x.Id == fieldId);
        if (f is null) return ServiceResult.Missing();
        if (f.IsLocked) return ServiceResult.Fail("Full Name and Email are always collected.");

        await _fields.DeleteAsync(fieldId, eventId);
        return ServiceResult.Ok();
    }
}