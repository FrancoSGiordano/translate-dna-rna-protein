using Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace Domain.Services
{
    public class SpliceosomeService
    {
        public (RnaSequence MatureRna, List<string> RemovedIntrons) Process(RnaSequence preMrna)
        {
            var sequence = preMrna.Value;

            var introns = new List<string>();

            var regex = new Regex(@"GU[AUCG]{3,}?AG");

            var matches = regex.Matches(sequence);

            foreach(Match match in matches)
            {
                introns.Add(match.Value);
            }

            var matureSequence = regex.Replace(sequence, "");

            if (string.IsNullOrWhiteSpace(matureSequence))
            {
                return (preMrna, new List<string>());
            }

            return (new RnaSequence(matureSequence), introns);
        }
    }
}
