using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Nascondendo_uova
{
    internal class CUovo
    {
        public enum ColoriUova
        {
            Verde,
            Magenta,
            Azzurro,
            Giallo,
            Arancione,
            Rosa,
            Viola
        }
        Random rnd = new Random();
        public ColoriUova colore1 { get; set; }
        public ColoriUova colore2 { get;set; }
        public CUovo()
        {
            colore1 = GeneraColore();//quando creo l'uovo mi genera i colori
            colore2 = GeneraColore();
        }
        public ColoriUova GeneraColore()
        {
            return (ColoriUova)rnd.Next(0, 7);//da il colore random
        }
        public void Ricolora(CUovo precedente)//cambia i colori dell'uovo quando viene rimandato alla fabbrica
        {
            colore1 = GeneraColoreDiverso(precedente.colore1, precedente.colore2);//genera dei colori diversi dal precedente
            colore2 = GeneraColoreDiverso(precedente.colore1, precedente.colore2);
        }

        private ColoriUova GeneraColoreDiverso(ColoriUova c1, ColoriUova c2)
        {
            //continua a generare l'uovo finche non trova un colore diverso
            ColoriUova nuovo;
            do
            {
                nuovo = GeneraColore();
            } while (nuovo == c1 || nuovo == c2);
            return nuovo;
        }
    }
}
