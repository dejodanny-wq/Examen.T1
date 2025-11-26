using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace T1EXAMENDANNYJOYOORELLANA.Modelos
{
    [Table("nivel_academico")]
    public class NivelAcademico
    {
        [Key]
        [Column("nivel_academico_id")]
        public int NivelAcademicoId { get; set; }


        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("orden")]
        public int Orden { get; set; }

        [JsonIgnore]
        public ICollection<Curso>? Cursos { get; set; }

        // Constructor
        public NivelAcademico()
        {
            Cursos = new List<Curso>();
        }
    }
}
