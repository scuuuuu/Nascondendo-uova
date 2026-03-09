using System;
using System.Threading;
using System.Threading.Tasks;
using QueueESstack;

namespace Nascondendo_uova
{
    internal class CAnselmo
    {
        CFabbrica fabbrica;
        CQueue<CUovo> prato;//dove anselmo nasconde le uova
        CUovo precedente;//lo uso per controllare i colori
        int nascoste;//uova nascoste al momento
        int daNasc;//uova da nascondere passato dal main

        public CAnselmo(CFabbrica fab, int daNasc)
        {
            prato = new CQueue<CUovo>();
            precedente = null;
            fabbrica = fab;
            this.daNasc = daNasc;
            nascoste = 0;
        }

        public async Task NascondiUova()
        {
            while (nascoste < daNasc)
            {
                await fabbrica.UovoScivolo.WaitAsync();//aspetto che l'uovo sia pronto, quindi che venga fatto release
                await fabbrica.semScivolo.WaitAsync();

                CUovo uovo = fabbrica.scivolo.Dequeue();//prendo l'uovo dalla coda
                fabbrica.semScivolo.Release();
                //se il primo uovo condivide un colore col precedente
                if (precedente == null || CondivideColore(precedente, uovo))
                {
                    prato.Enqueue(uovo);//nascondo nel prato
                    precedente = uovo;
                    nascoste++;
                    Console.WriteLine($"Anselmo nasconde uovo ({uovo.colore1}-{uovo.colore2}), tot: {nascoste}");
                }
                else
                {
                    //lo rimanda alla fabbrica
                    uovo.Ricolora(precedente);
                    await fabbrica.semScivolo.WaitAsync();
                    fabbrica.scivolo.Enqueue(uovo);//lo rimette nella coda dopo averlo ricolorato
                    fabbrica.semScivolo.Release();

                    fabbrica.UovoScivolo.Release();
                    Console.WriteLine($"Uovo rimandato e ricolorato ({uovo.colore1}-{uovo.colore2})");
                }
                await Task.Delay(100);
            }

            Console.WriteLine("Anselmo ha nascosto tutte le uova.");
        }   

        private bool CondivideColore(CUovo u1, CUovo u2)//controlla che le uova condividano n colroe
        {
            return u1.colore1 == u2.colore1 || u1.colore1 == u2.colore2 || u1.colore2 == u2.colore1 || u1.colore2 == u2.colore2;
        }
    }
}