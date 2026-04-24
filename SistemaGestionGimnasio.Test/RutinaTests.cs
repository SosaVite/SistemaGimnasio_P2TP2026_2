using Xunit;
using SistemaGestionGimnasio.Modelos;

namespace SistemaGestionGimnasio.Test 
{
    public class RutinaTests 
    {
        [Fact]

        public void AgregarEjercicio_DebeAsignarALista() 
        {
            //Arrange

            Rutina rutina = new Rutina("Brazo",120);
            Ejercicio ejercicio1 = new Ejercicio("Press",4,2,60);
            Ejercicio ejercicio2 = new Ejercicio("Fondo", 10, 3, 60);
            Ejercicio ejercicio3 = new Ejercicio("Lagartija", 15, 3, 60);

            //Act

            rutina.AgregarEjercicio(ejercicio1);
            rutina.AgregarEjercicio(ejercicio2);
            rutina.AgregarEjercicio(ejercicio3);

            //Assert

            Assert.Contains("Press", rutina.ObtenerEjercicio()[0].Nombre);
            Assert.NotEmpty(rutina.ObtenerEjercicio());


        }
    }
}
