using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace JaratKezeloProjekt
{
    internal class JaratKezelo
    {
        List<Jarat> jaratok = new List<Jarat>();

        public void UjJarat(string jaratSzam, string kiIndulas, string celAllomas, DateTime indulas)
        {
            if (indulas < DateTime.Now)
            {
                throw new ArgumentException("");
            }
            else if (kiIndulas == celAllomas)
            {
                throw new InvalidOperationException("Nem egyezhet meg a célállomás a kiindulási hellyel");
            }
            foreach (var jarat in jaratok)
            {
                if (jarat.JaratSzam == jaratSzam)
                {
                    throw new InvalidOperationException("Ilyen járat már létezik");
                }
            }
        }
    }
}
