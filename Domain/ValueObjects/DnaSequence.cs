using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public record DnaSequence
    {
        public string Value { get; }

        public DnaSequence(string sequence)
        {
            if (string.IsNullOrWhiteSpace(sequence))
                throw new ArgumentException("La secuencia de ADN no puede estar vacía.");

            var cleanSequence = sequence.ToUpper().Trim();

            if (!Regex.IsMatch(cleanSequence, "^[ATCG]+$"))
                throw new ArgumentException("Secuencia de ADN inválida. Solo se permiten A, T, C, G.");

            Value = cleanSequence;
        }

        public RnaSequence Transcribe()
        {
            return new RnaSequence(Value.Replace('T', 'U'));
        }
    }
}
