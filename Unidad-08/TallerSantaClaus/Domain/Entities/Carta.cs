namespace Domain.Entities
{
    public class Carta
    {
        public int IdCarta { get; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
        public string RegaloPedido { get; set; }
        public string Estado { get; set; }

        // Constructor con todos los parámetros
        public Carta(int idCarta, string nombre, string ciudad, string regaloPedido, string estado)
        {
            IdCarta = idCarta;
            Nombre = nombre;
            Ciudad = ciudad;
            RegaloPedido = regaloPedido;
            Estado = estado;
        }

        // Constructor con todos los parámetros menos estado para añadir una carta desde el formulario
        public Carta(int idCarta, string nombre, string ciudad, string regaloPedido)
        {
            IdCarta = idCarta;
            Nombre = nombre;
            Ciudad = ciudad;
            RegaloPedido = regaloPedido;
            Estado = "Pendiente";
        }
    }
}
