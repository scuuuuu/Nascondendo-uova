using QueueESstack;
namespace Nascondendo_uova
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            CFabbrica fabbrica = new CFabbrica();
            CAnselmo anselmo = new CAnselmo(fabbrica, 10);

            Task fabb = fabbrica.InviaUova();
            Task anselm = anselmo.NascondiUova();

            await anselm;
        }
    }
}
