using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fakultet
{
    public class Student
    {
        private string ime;
        private string smer;
        private string pol;
        private int godRodjenja;

        public string Ime { get => ime; set => ime = value; }
        public string Smer { get => smer; set => smer = value; }
        public string Pol { get => pol; set => pol = value; }
        public int GodRodjenja { get => godRodjenja; set => godRodjenja = value; }

        public override string ToString()
        {
            return $"Ime i prezime: {ime} | Pol: {pol} | Godina rođenja: {godRodjenja} | Smer: {smer}\r\n\r\n";
        }

    }
}
