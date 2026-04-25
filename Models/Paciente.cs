using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Pacientes_16963")]
public class Paciente
{
    [Key]
    public string id { get; set; }

    public string nombre { get; set; }

    public int gravedad { get; set; }

    public string estado { get; set; }

    public string medico_responsable { get; set; }

    public DateTime fecha_ingreso { get; set; }
}
