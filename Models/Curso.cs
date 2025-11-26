using System.Text.Json.Serialization;

namespace DSW1_T1_YAULI_MISCO_PAUL.Models
{
    public class Curso
    {
        public int CursoId { get; set; }
        public string CodigoCurso { get; set; } = string.Empty;
        public string NombreCurso { get; set; } = string.Empty;
        public int Creditos { get; set; }
        public int HorasSemanales { get; set; }

        public int NivelAcademicoId { get; set; }
        [JsonIgnore]
        public NivelAcademico? NivelAcademico { get; set; }
    }
}
