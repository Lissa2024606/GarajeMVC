namespace GarajeMVC.Models
{
    public class Garaje
    {
        public int NumeroGaraje { get; set; }
        public string Descripcion { get; set; }
        public int Capacidad { get; set; }
        public int EspaciosOcupados { get; set; }
        public List<Auto> Autos { get; set; }

        public Garaje(int numeroGaraje, string descripcion, int capacidad, int espaciosOcupados)
        {
            NumeroGaraje = numeroGaraje;
            Descripcion = descripcion;
            Capacidad = capacidad;
            EspaciosOcupados = espaciosOcupados;
            Autos = new List<Auto>();
        }
        // Método para ingresar un auto al garaje
        public void IngresarAuto(Auto auto)
        {
            this.Autos.Add(auto);
            EspaciosOcupados++;
        }
        // Método para retornar la lista de autos
        public List<Auto> GetAutos()
            
          
        {
            return this.Autos;
        }
        public string GetDescripcion()
        {
            return this.Descripcion;
        }

    }
}
    

