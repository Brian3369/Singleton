using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public class Usar
    {
        public void UsarSi()
        {
            var numero = Numero.Intancia;
            numero.Value = 42;
        }
    }
}
