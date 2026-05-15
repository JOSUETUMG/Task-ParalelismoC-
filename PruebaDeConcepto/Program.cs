using System;
using System.Threading.Tasks;

namespace ParallelizationTask
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var asyncService = new AsyncDemoService();
            var parallelService = new ParallelProcessingService();

            asyncService.DemostrarThreadVsTask();
            
            await asyncService.DemostrarAsyncAwaitAsync(); 
            
            parallelService.ProcesarDatosEnParalelo();

            Console.ReadLine();
        }
    }
}
