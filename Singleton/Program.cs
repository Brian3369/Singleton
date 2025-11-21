using Singleton;

//Parallel.For(0, 10, _ =>
//{
//    var lazyLogger = LazyNumero.Intancia;
//    lazyLogger.Value += 3;
//});

//var lazyLoggerFinal = LazyNumero.Intancia;

//Console.WriteLine($"Valor final de LazyNumero: {lazyLoggerFinal.Value}");

var usar = new Usar();

usar.UsarSi();

var numero = Numero.Intancia;
Console.WriteLine($"Valor de Numero: {numero.Value}");