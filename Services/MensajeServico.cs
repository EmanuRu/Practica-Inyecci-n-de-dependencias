namespace IntectandoDependencias.Services
{
    public class MensajeServico : MensajeInterfaz
    {
        public string MostrarMensaje(string mensaje) 
        {
            return $"El mensaje es: {mensaje}";
        }
    }
}
