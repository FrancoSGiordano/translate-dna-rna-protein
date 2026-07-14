namespace Domain.Services
{
    public class SequenceAlignmentService
    {
        public double CalculateSimilarityPercentage(string generatedSequence, string experimentalSequence)
        {
            if (string.IsNullOrWhiteSpace(generatedSequence) || string.IsNullOrWhiteSpace(experimentalSequence))
                return 0.0;

            var seq1 = generatedSequence.Replace("[", "").Replace("]", "").Replace(" ", "").Trim();
            var seq2 = experimentalSequence.Replace("[", "").Replace("]", "").Replace(" ", "").Trim();

            int distance = CalculateLevenshteinDistance(seq1, seq2);
            int maxLength = Math.Max(seq1.Length, seq2.Length);

            if (maxLength == 0) return 100.0;

            double similarity = (1.0 - ((double)distance / maxLength)) * 100.0;
            return Math.Round(similarity, 2);
        }

        private int CalculateLevenshteinDistance(string source, string target)
        {
            int[,] matrix = new int[source.Length + 1, target.Length + 1];

            for (int i = 0; i <= source.Length; i++) matrix[i, 0] = i;
            for (int j = 0; j <= target.Length; j++) matrix[0, j] = j;

            for (int i = 1; i <= source.Length; i++)
            {
                for (int j = 1; j <= target.Length; j++)
                {
                    int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;

                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }
            return matrix[source.Length, target.Length];
        }
    }
}
