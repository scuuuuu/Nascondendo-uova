using System;
using System.Threading;
using System.Threading.Tasks;
using QueueESstack;

namespace Nascondendo_uova
{
    internal class CAnselmo
    {
        CFabbrica fabbrica;
        CQueue<CUovo> prato;
        CUovo precedente;
        int nascoste;
        int daNasc;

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
                await fabbrica.UovoScivolo.WaitAsync();
                await fabbrica.semScivolo.WaitAsync();

                CUovo uovo = fabbrica.scivolo.Dequeue();
                fabbrica.semScivolo.Release();

                if (precedente == null || CondivideColore(precedente, uovo))
                {
                    prato.Enqueue(uovo);
                    precedente = uovo;
                    nascoste++;
                    Console.WriteLine($"Anselmo nasconde uovo ({uovo.colore1}-{uovo.colore2}), tot: {nascoste}");
                }
                else
                {
                    uovo.Ricolora(precedente);
                    await fabbrica.semScivolo.WaitAsync();
                    fabbrica.scivolo.Enqueue(uovo);
                    fabbrica.semScivolo.Release();

                    fabbrica.UovoScivolo.Release();
                    Console.WriteLine($"Uovo rimandato e ricolorato ({uovo.colore1}-{uovo.colore2})");
                }
                await Task.Delay(100);
            }

            Console.WriteLine("Anselmo ha nascosto tutte le uova.");
        }

        private bool CondivideColore(CUovo u1, CUovo u2)
        {
            return u1.colore1 == u2.colore1 || u1.colore1 == u2.colore2 || u1.colore2 == u2.colore1 || u1.colore2 == u2.colore2;
        }
    }
}