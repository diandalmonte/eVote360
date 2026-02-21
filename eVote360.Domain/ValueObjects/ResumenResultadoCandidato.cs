using eVote360.Domain.Entities;

namespace eVote360.Domain.ValueObjects
{
    public record ResumenResultadoCandidato(Candidato candidato, int cantidadVotos, float porcentajeVotos, bool isGanador);
}
