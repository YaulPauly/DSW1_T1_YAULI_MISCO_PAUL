using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DSW1_T1_YAULI_MISCO_PAUL.Models
{
    public class NivelAcademico
    {
        public int NivelAcademicoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Orden { get; set; }
        [JsonIgnore]
        public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
    }
}
