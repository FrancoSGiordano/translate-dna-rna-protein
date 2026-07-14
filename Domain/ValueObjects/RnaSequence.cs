using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public record RnaSequence
    {
        public string Value { get; }

        public RnaSequence(string sequence)
        {
            if (string.IsNullOrWhiteSpace(sequence))
                throw new ArgumentException("La secuencia de ARN no puede estar vacía.");

            var cleanSequence = sequence.ToUpper().Trim();

            if (!Regex.IsMatch(cleanSequence, "^[AUCG]+$"))
                throw new ArgumentException("Secuencia de ARN inválida. Solo se permiten A, U, C, G.");

            Value = cleanSequence;
        }
    }
}
