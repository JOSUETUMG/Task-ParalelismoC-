using System;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelizationTask
{
    public class AsyncDemoService
    {
        public void DemostrarThreadVsTask()
        {
            Thread hilo = new Thread(() => 
            {
                Console.WriteLine($"Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            });
            hilo.Start();
            hilo.Join();

            Task tarea = Task.Run(() => 
            {
                Console.WriteLine($"Task ID: {Thread.CurrentThread.ManagedThreadId}");
            });
            tarea.Wait();
        }

        public async Task DemostrarAsyncAwaitAsync()
        {
            await Task.Delay(2000); 
        }
    }
}