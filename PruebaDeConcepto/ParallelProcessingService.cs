using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelizationTask
{
    public class ParallelProcessingService
    {
        public void ProcesarDatosEnParalelo()
        {
            ConcurrentBag<int> resultados = new ConcurrentBag<int>();
            int[] numeros = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Parallel.ForEach(numeros, (numero) =>
            {
                int resultado = numero * 10;
                Thread.Sleep(50); 
                resultados.Add(resultado);
                Console.WriteLine($"Número {numero} -> Hilo ID: {Thread.CurrentThread.ManagedThreadId}");
            });

            Console.WriteLine(string.Join(", ", resultados));
        }
    }
}