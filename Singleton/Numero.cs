namespace Singleton
{
    internal class Numero
    {
        private int _numero;
        private Numero() 
        {
            // Constructor privado para evitar instanciación externa
            Console.WriteLine("Numero instancia creada.");
        }

        private static Numero _intancia;

        public static Numero Intancia
        {
            get
            {
                if (_intancia == null)
                {
                    _intancia = new Numero();
                }

                return _intancia;
            }
        }

        public int Value
        {
            get => _numero;
            set => _numero = value;
        }

    }
}
