using System;

namespace Wilds.Entities.Runtime
{
    /// <summary>Records how a mapped representation was produced from an admission.</summary>
    public sealed class MappingProvenance
    {
        /// <summary>Creates mapping provenance from originating admission and mapper identities.</summary>
        public MappingProvenance(AdmissionProvenance admission, Type mapperType, Type representationType)
        {
            Admission = admission ?? throw new ArgumentNullException(nameof(admission));
            MapperType = mapperType ?? throw new ArgumentNullException(nameof(mapperType));
            RepresentationType = representationType ?? throw new ArgumentNullException(nameof(representationType));
        }
        /// <summary>Gets the exact originating admission provenance.</summary>
        public AdmissionProvenance Admission { get; }
        /// <summary>Gets the concrete consumer-supplied mapper type.</summary>
        public Type MapperType { get; }
        /// <summary>Gets the produced representation type.</summary>
        public Type RepresentationType { get; }
    }
}
