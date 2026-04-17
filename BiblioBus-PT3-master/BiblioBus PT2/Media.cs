using System;
using System.Collections.Generic;
using System.Text;

namespace BiblioBus_PT2
{
    internal class Media
    {
        protected string titres;
        protected string auteurs;
        protected int nbExemplaire = 1;
        protected Egenre genres = Egenre.NonSpécifié;
        public string Titres { get => titres; }
        public string Auteurs { get => auteurs; }
        public int NbExemplaire { get => nbExemplaire; set => nbExemplaire = value; }
        public Egenre Genres { get => genres; set => genres = value; }

        // Exercice 4: NbExemplaires
        public void nouvelExemplaires()
        {
            this.nbExemplaire++;
        }
        public void nouvelExemplaires(int nb)
        {
            this.nbExemplaire += nb;
        }
        public void perteExemplaires()
        {
            if (this.nbExemplaire > 0)
                this.nbExemplaire--;
        }
        // Exercice 5: ToString()
        public override string ToString()
        {
            string ch = "" + this.genres;
            ch += " - " + this.titres + " - " + this.auteurs + " - " + this.editeurs;
            return ch;
        }
        // Exercice 6: estPresent()
        public bool estPresent()
        {
            return this. nbExemplaire > 0;
        }
        // Exercice 7: equals()
        public bool equals(Livre L)
        {
            if (L == null)
                return false;
            return
                this.titres == L.titres &&
                this.auteurs == L.auteurs &&
                this.editeurs == L.editeurs;
        }
        // Exercice 8: NouvelEditeur()
        public Livre nouvelEditeur(string unEditeur)
        {
            return new Livre(this.Titres, this.Auteurs, unEditeur, this.Genres, this.nbExemplaire);
        }
    }
}
