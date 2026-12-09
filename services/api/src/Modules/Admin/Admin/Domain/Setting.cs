using SikkhaMontri.BuildingBlocks.Persistence;

namespace SikkhaMontri.Modules.Admin.Domain;

/// <summary>admin.settings — one business-rule value, stored as JSON text.</summary>
public sealed class Setting : Entity
{
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
    public string? Description { get; set; }
}
