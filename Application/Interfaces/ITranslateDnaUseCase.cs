
using Application.DTOs;

namespace Application.Interfaces
{
    public interface ITranslateDnaUseCase
    {
        TranslateDnaResult Execute(string rawDnaSequence, string? experimentalProtein);
    }
}
