using System;
using System.Collections.Generic;
using System.IO;

namespace YachtLapozgato
{
    internal class Storage
    {
        public static List<Yacht> ReadContent()
        {
            try
            {
                return TryReadContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        private static List<Yacht> TryReadContent()
        {
            List<Yacht> list = new List<Yacht>();

            string[] lines = File.ReadAllLines("yacht_koltsegek_2024.csv");

            // első sor fejléc → kihagyjuk
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');

                Yacht y = new Yacht();

                y.Id = parts[0];
                y.Name = parts[1];
                y.Date=parts[2];
                y.Category=parts[3];
                y.Amount = parts[4];
                y.Note=parts[5];

                list.Add(y);
            }

            return list;
        }
    }
}
