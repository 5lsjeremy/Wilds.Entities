using System;

namespace Wilds.Entities.Runtime
{
    /// <summary>Identifies one admission event without assigning domain meaning to the admitted content.</summary>
    public readonly struct AdmissionId : IEquatable<AdmissionId>
    {
        /// <summary>Creates an admission identifier from a non-empty GUID.</summary>
        public AdmissionId(Guid value)
        {
            if (value == Guid.Empty) throw new ArgumentException("Admission ID cannot be empty.", nameof(value));
            Value = value;
        }

        /// <summary>Gets the underlying identifier value.</summary>
        public Guid Value { get; }

        /// <summary>Creates a new admission identifier.</summary>
        public static AdmissionId New() => new AdmissionId(Guid.NewGuid());

        /// <inheritdoc />
        public bool Equals(AdmissionId other) => Value.Equals(other.Value);
        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is AdmissionId other && Equals(other);
        /// <inheritdoc />
        public override int GetHashCode() => Value.GetHashCode();
        /// <inheritdoc />
        public override string ToString() => Value.ToString("D");
        /// <summary>Compares admission identifiers for equality.</summary>
        public static bool operator ==(AdmissionId left, AdmissionId right) => left.Equals(right);
        /// <summary>Compares admission identifiers for inequality.</summary>
        public static bool operator !=(AdmissionId left, AdmissionId right) => !left.Equals(right);
    }
}
