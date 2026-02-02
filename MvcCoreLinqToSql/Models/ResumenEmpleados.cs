namespace MvcCoreLinqToSql.Models
{
    public class ResumenEmpleados
    {
        public int Personas { get; set; }
        public int MaximoSalario { get; set; }
        public int MediaSalarial { get; set; }
        public List<Empleado> Empleados { get; set; }

        public ResumenEmpleados()
        {
            this.Empleados = new List<Empleado>();
        }
    }
}
