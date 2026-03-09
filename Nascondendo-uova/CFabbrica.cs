using System;
using System.Collections.Generic;
using System.Text;
using QueueESstack;
namespace Nascondendo_uova
{
    internal class CFabbrica
    {
        public CQueue<CUovo> scivolo { get; set; }
        public SemaphoreSlim semScivolo { get; set; }//semaforo per scivolo
        public SemaphoreSlim UovoScivolo { get; set; }//semaforo per dire che è pronto un uovo
        public CFabbrica()
        {
            scivolo = new CQueue<CUovo>();
            semScivolo = new SemaphoreSlim(1, 1);
            UovoScivolo = new SemaphoreSlim(0);
        }
        public async Task InviaUova()
        {
            while (true)
            {
                await Task.Delay(500);//simula tempo
                CUovo uovo = new CUovo();
                await semScivolo.WaitAsync();
                scivolo.Enqueue(uovo);//aggiungo uovo alla coda
                semScivolo.Release();
                UovoScivolo.Release();//dico che c'è un uovo pronto
                Console.WriteLine($"Coniglio invia uovo ({uovo.colore1}-{uovo.colore2})");
            }
        }
        
    
    }

    
}
