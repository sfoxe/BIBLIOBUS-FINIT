using System;
using System.Collections.Generic;
using System.Text;
// Début TD 1 - Bibliobus

namespace BiblioBus_PT2
{
    public enum Egenre
    {
        Littérature,
        LittératureJeunesse,
        Policier,
        BandeDessinée,
        Documentaire,
        NonSpécifié,
    }
    internal class Livre : Media
    {
        public static string afficheGenre(Egenre g)
        {
            int val = (int)g;
            switch (val)
            {
                case 0:
                    return "Littérature";
                case 1:
                    return "Littérature Jeunesse";
                case 2:
                    return "Policier";
                case 3:
                    return "Bande Dessinée";
                case 4:
                    return "Documentaire";
                default:
                    return "Non Spécifié";
            }
        }
        // Attributs encapsulés
        protected string editeurs;
        public string Editeurs { get => editeurs; }
        // Exercice 2: Costructeurs
        public Livre(string titre, string auteur, string editeur)
        {
            this.titres = titre.ToUpper();
            this.auteurs = auteur.ToUpper();
            this.editeurs = editeur;
        }
        public Livre(string titre, string auteur, string editeur, Egenre genre)
        {
            this.titres = titre.ToUpper();
            this.auteurs = auteur.ToUpper();
            this.editeurs = editeur;
            this.genres = genre;
        }
        public Livre(string titre, string auteur, string editeur, Egenre genre, int nbExemplaire)
        {
            this.titres = titre.ToUpper();
            this.auteurs = auteur.ToUpper();
            this.editeurs = editeur;
            this.genres = genre;
            this.nbExemplaire = nbExemplaire;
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
            return this.nbExemplaire > 0;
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