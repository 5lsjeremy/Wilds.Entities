using System;

namespace Wilds.Entities.Runtime
{
    /// <summary>Records attributable identity for an admitted consumer object.</summary>
    public sealed class AdmissionProvenance
    {
        /// <summary>Creates admission provenance.</summary>
        public AdmissionProvenance(AdmissionId admissionId, string sourceId, Type contentType)
        {
            if (string.IsNullOrWhiteSpace(sourceId)) throw new ArgumentException("Source ID is required.", nameof(sourceId));
            AdmissionId = admissionId;
            SourceId = sourceId;
            ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
        }
        /// <summary>Gets the admission identity.</summary>
        public AdmissionId AdmissionId { get; }
        /// <summary>Gets the consumer-supplied source identity.</summary>
        public string SourceId { get; }
        /// <summary>Gets the admitted consumer content type.</summary>
        public Type ContentType { get; }
    }
}
