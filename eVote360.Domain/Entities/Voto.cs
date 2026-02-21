using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Domain.Entities.Usuarios;

namespace eVote360.Domain.Entities;

public class Voto : EntidadBase
{
    //Eleccion a la que pertenece el voto
    public required int EleccionId { get; set; }
    public Eleccion? Eleccion { get; set; }
    public required int CiudadanoId { get; set; }
    public Ciudadano? Ciudadano { get; set; }

    //Candidato por el que se votó
    public required int CandidatoId { get; set; }
    public Candidato? Candidato { get; set; }

    //Puesto Electivo para el que se votó al Candidato
    public int PuestoDeCandidatoId { get; set; }
    public PuestoElectivo PuestoDeCandidato { get; set; }

    public required DateTime Fecha { get; set; }
}
