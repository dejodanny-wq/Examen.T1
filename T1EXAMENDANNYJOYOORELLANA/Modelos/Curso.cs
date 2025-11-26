using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace T1EXAMENDANNYJOYOORELLANA.Modelos
{
    [Table("cursos")]
    public class Curso
    {
        [Key]
        [Column("id_curso")]
        public int CursoId { get; set; }
        [Column("codigo_curso")]
        public string CodigoCurso { get; set; }

        [Column("nombre_curso")]
        public string NombreCurso { get; set; }

        [Column("creditos")]
        public int Creditos { get; set; }
        [Column("horas_semanales")]
        public int HorasSemanales {get; set;}

        [ForeignKey("NivelAcademico")]
        [Column("nivel_academico_id")]
        public int NivelAcademicoId { get; set; }
        [JsonIgnore]
        public NivelAcademico NivelAcademico { get; set; }
    }
 }
