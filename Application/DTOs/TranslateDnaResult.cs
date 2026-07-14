namespace Application.DTOs
{
    public record TranslateDnaResult(
        string PreRnaSequence,
        string MatureRnaSequence,
        List<string> Introns,
        string ProteinSequence,
        double? MatchPercentage);
}
