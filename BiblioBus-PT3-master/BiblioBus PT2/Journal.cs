using System;
using System.Collections.Generic;
using System.Text;

namespace BiblioBus_PT2
{
    internal class Journal : Livre
    {
        public string date;

        public Journal(string titre, string auteur, string editeur, string date) : base(titre, auteur, editeur)
        {
            this.date = date;
        }
    }
}
