using System;
using System.Linq;

namespace BalotoAppOnline
{
    public class Sorteo
    {
        public DateTime Fecha { get; set; }
        public int[] Numeros { get; set; }

        public Sorteo()
        {
            Numeros = new int[6];
        }

        public bool EsValido()
        {
            if (Numeros == null || Numeros.Length != 6) return false;
            for (int i = 0; i < 5; i++)
                if (Numeros[i] < 1 || Numeros[i] > 43) return false;
            if (Numeros[5] < 1 || Numeros[5] > 16) return false;

            var firstFive = Numeros.Take(5).ToArray();
            return firstFive.Distinct().Count() == 5;
        }

        public string ObtenerClave() => FormattableString.Invariant($"{Fecha:yyyy-MM-dd}:")
            + string.Join(",", Numeros.Take(5).OrderBy(numero => numero).Append(Numeros[5]));

        // Las cinco balotas principales son un conjunto; la Súper Balota se compara aparte.
        public (int Balotas, bool SuperBalota, int Categoria) CompararTiquete(int[] tiquete)
        {
            int balotas = Numeros.Take(5).Intersect(tiquete.Take(5)).Count();
            bool superBalota = Numeros[5] == tiquete[5];
            int categoria = (balotas, superBalota) switch
            {
                (5, true) => 1, (5, false) => 2,
                (4, true) => 3, (4, false) => 4,
                (3, true) => 5, (3, false) => 6,
                (2, true) => 7, (_, true) => 8,
                _ => 0
            };
            return (balotas, superBalota, categoria);
        }

        public override bool Equals(object obj)
        {
            if (obj is Sorteo other)
                return Fecha == other.Fecha && Numeros.SequenceEqual(other.Numeros);
            return false;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + Fecha.GetHashCode();
            for (int i = 0; i < Numeros.Length; i++)
                hash = hash * 31 + Numeros[i];
            return hash;
        }
    }
}
