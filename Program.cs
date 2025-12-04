namespace PracticaGit_Adria_Sanabria
{
        class Program
        {
            static void Main(string[] args)
            {
                Persona persona = new Persona("Adria Sanabria", 20);
                Salutador salutador = new Salutador();

                salutador.Saluda(persona);
            }
        }
    }
