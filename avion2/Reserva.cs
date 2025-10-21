namespace ReservasAvion
{
    public class Reserva
    {
        public string Nombre { get; set; }
        public bool Ocupado { get; set; }

        public Reserva()
        {
            Nombre = "";
            Ocupado = false;
        }

        public override string ToString()
        {
            return Ocupado ? Nombre : "Libre";
        }
    }
}
