using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Wilds.Entities.Runtime
{
    /// <summary>Preserves consumer-supplied vocabulary exactly as admitted.</summary>
    /// <remarks>No normalization, interpretation, deduplication, or ordering is applied.</remarks>
    public sealed class Vocabulary
    {
        private static readonly Vocabulary EmptyVocabulary = new Vocabulary(Array.Empty<string>());
        private readonly ReadOnlyCollection<string> _terms;

        /// <summary>Creates vocabulary from terms preserved in caller-supplied order.</summary>
        public Vocabulary(IEnumerable<string> terms)
        {
            if (terms == null) throw new ArgumentNullException(nameof(terms));
            var preserved = new List<string>();
            foreach (var term in terms)
            {
                if (term == null) throw new ArgumentException("Vocabulary terms cannot be null.", nameof(terms));
                preserved.Add(term);
            }
            _terms = preserved.AsReadOnly();
        }

        /// <summary>Gets an empty vocabulary instance.</summary>
        public static Vocabulary Empty => EmptyVocabulary;
        /// <summary>Gets the preserved consumer terms.</summary>
        public IReadOnlyList<string> Terms => _terms;
    }
}
