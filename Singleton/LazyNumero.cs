namespace Singleton
{
    internal class LazyNumero
    {
        private int _Numero;
        private LazyNumero() 
        { 
        }

        private static readonly Lazy<LazyNumero> lazylogger = new Lazy<LazyNumero> (() => new LazyNumero());
        public static LazyNumero Intancia => lazylogger.Value;

        public int Value 
        {
            get => _Numero;
            set => _Numero = value;
        }
    }
}
