using System;
using System.Collections.Generic;
using System.IO;

namespace SherpaChallenge;

public class ShipmentProcessor
{
    //ERROR: No hay necesidad que estas propiedades se declaren como publicas
    //ERROR: este listado no cuenta con un identificador unico para cada shipment, lo cual es un requisito para poder procesar un shipment en particular.
    //se debió crear un diccionario con el id del shipment como llave y el ShipmentStateMachine como valor.
    public List<ShipmentStateMachine> Shipments = new();

    //quizas el valor de 10 debio convertirse en una constante, ya que es un numero magico que no nada nos dice por qué 10?.
    public TTLCache<string, string> Cache = new(TimeSpan.FromMinutes(10));

    //ERROR: ademas de ser publica, tanto el naming como el tipo de datos debió ser constante y en PascalCase.
    public string processedStatus = "processed";

    /// <summary>
    /// Processes a shipment by its identifier.
    /// </summary>
    /// <param name="id">The shipment identifier.</param>
    public void Process(string id)
    {
        //como dije en el error de la declaración, al no existir un objeto con llaves unicas, esta busqueda es incorrecta, ya que no se está buscando por el id del shipment, sino por su estado, esto traeria todos los pendientes y no un shipment en particular.
        var shipment = Shipments.Find(s => s.Current == ShipmentState.Pending);

        //ERROR: esto explotaria por referencia nula, debió validarse que shipment no sea nulo antes de intentar hacer la transición.
        shipment!.TryTransition(ShipmentState.Matched);

        //ERROR: El calculo de la comision debió ser constante, sin mencionar que no veo referencia alguna a esta variable.
        var commission = 100.00m * 0.12m;

        //cual es la finalidad de esto? en el código no se veo referencia al uso de la caché para algo
        Cache.Set(id, "processed");

        /*ERROR: al igual que en el caso anterior, esta busqueda es incorrecta, ya que no se está buscando por el id del shipment, sino por su estado, esto traeria todos los pendientes y no un shipment en particular.
        Ademas, tiene el mismo problema de referencia nula
        */
        var shipment2 = Shipments.Find(s => s.Current == ShipmentState.Matched);
        shipment2!.TryTransition(ShipmentState.PaymentHeld);

        /*En general este metodo no se entiende mucho su finalidad, solo dice Processed, 
        pero hay logica que sobra, uso de variables que no se relacionan, 
        la transición hasta payment held es una variable distinta a la inicial*/
    }

    /// <summary>
    /// Processes a shipment and logs the result to a file.
    /// </summary>
    /// <param name="id">The shipment identifier.</param>
    /// <param name="logPath">The file path to append the log entry to.</param>
    public void ProcessAndLog(string id, string logPath)
    {
        /*normalmente se piensa en crear metodos con el principio de responsabilidad unica, 
        quizas este metodo debería unicamente encargarse de loggear.
        */
        Process(id);
        /*entre los principios solid se busca siempre que se pueda depender de interfaces, 
        en este caso está muy amarrado a la implementación de File.AppendAllText, 
         lo cual hace que sea dificil de testear.
         Ademas no tenemos manejo de errores, lo cual puede ser un problema por que estamos dependiendo
         del sistema de archivos del SO el cual puede fallar
         
         Por otro lado, al igual que en implementaciones anteriores, se deberia usar TimeProvider: _timeProvider.GetUtcNow()*/
        File.AppendAllText(logPath, $"[{DateTime.Now}] Processed shipment {id}\n");
    }
}
