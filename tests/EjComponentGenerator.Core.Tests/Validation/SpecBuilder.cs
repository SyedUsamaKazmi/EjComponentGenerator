using EjComponentGenerator.Core.Spec;

namespace EjComponentGenerator.Core.Tests.Validation;

/// <summary>Builds a valid spec so each test only states what it changes.</summary>
internal static class SpecBuilder
{
    public static ComponentSpec Valid() => new()
    {
        Identity = new ComponentIdentity
        {
            Code = "NCCONF",
            DisplayName = "NC Confinement",
            Kind = ComponentKind.Sentence,
            StateCode = "NC",
            StateName = "North Carolina",
            FolderName = "Confinement",
            FileStem = "Confinement",
        },
        CaseCategories = [new CaseCategory { Key = "CR", ComponentGuid = "107CC752-D5D5-4299-B660-7A767BDE85FB" }],
        Fields = [new FieldSpec { Name = "Comment", Control = ControlType.TextBox }],
    };

    public static ComponentSpec WithIdentity(Func<ComponentIdentity, ComponentIdentity> change)
    {
        var spec = Valid();
        return spec with { Identity = change(spec.Identity) };
    }
}
