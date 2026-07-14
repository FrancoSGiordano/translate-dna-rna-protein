using Application.DTOs;
using Application.Interfaces;
using Domain.Services;
using Domain.ValueObjects;

namespace Application.UseCases
{
    public class TranslateDnaUseCase : ITranslateDnaUseCase
    {
        private readonly GeneticTranslator _translator;
        private readonly SpliceosomeService _spliceosome;
        private readonly SequenceAlignmentService _alignment;

        public TranslateDnaUseCase(GeneticTranslator translator, SpliceosomeService spliceosome, SequenceAlignmentService alignment)
        {
            _translator = translator;
            _spliceosome = spliceosome;
            _alignment = alignment;
        }

        public TranslateDnaResult Execute(string rawDnaSequence, string? experimentalProtein)
        {
            var dna = new DnaSequence(rawDnaSequence);
         
            var preMrna = dna.Transcribe();

            var (matureRna, introns) = _spliceosome.Process(preMrna);

            var protein = _translator.Translate(matureRna);

            double? matchPercentage = null;

            if (!string.IsNullOrWhiteSpace(experimentalProtein))
            {
                matchPercentage = _alignment.CalculateSimilarityPercentage(protein, experimentalProtein);
            }

            return new TranslateDnaResult(preMrna.Value, matureRna.Value, introns, protein, matchPercentage);
        }
    }
}
