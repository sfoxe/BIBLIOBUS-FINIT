using System;
using System.Collections.Generic;
using System.Text;
//Début TD 2 - Bibliobus

namespace BiblioBus_PT2
{
    internal class Bibliobus
    {
        // Exercice 9: Attributs
        protected string nom;
        protected int taille = 200;
        protected Media[] catalogue = new Media[100];
        protected int limite = 0;
        private static List<Bibliobus> lb = new List<Bibliobus>();

        public static List<Bibliobus> Lb { get => lb; set => lb = value; }

        // Exercice 10: Constructeur(s)
        public Bibliobus(string nom)
        {
            this.nom = nom;
        }
        public Bibliobus(string nom, int taille)
        {
            this.nom = nom;
            this.taille = taille;
        }
        // Exercice 11: AjoutLivre
        public void ajoutLivre(string titre, string auteur, string editeur)
        {
            // On crée l'objet "Livre"
            Livre l = new Livre(titre.ToUpper(), auteur.ToUpper(), editeur.ToUpper());
            if (limite < taille)
            {
                catalogue[limite] = l;
                limite++;
            }
            else
            {
                Console.WriteLine("Le catalogue est plein, impossible d'ajouter un livre.");
            }
        }
        // Exercice 12: Afficher catalogue
        public void AfficherCatalogue()
        {
            Console.WriteLine("Nom du bibliobus : " + this.nom);
            for (int i = 0; i < limite; i++)
            {
                Console.WriteLine("Numéro du livre : " + (i + 1) + ", ");
                Console.WriteLine(this.catalogue[i]);
            }
        }
        // Exercice 13: Caractéristique d'un livre
        public string getTitre(int identifiant)
        {
            return this.catalogue[identifiant].Titres;
        }
        public string getAuteur(int identifiant)
        {
            return this.catalogue[identifiant].Auteurs;
        }
        public string getEditeur(int identifiant)
        {
            return this.catalogue[identifiant].Editeurs;
        }
        public Egenre getGenre(int identifiant)
        {
            return this.catalogue[identifiant].Genres;
        }
        public int getNbExemplaire(int identifiant)
        {
            return this.catalogue[identifiant].NbExemplaire;
        }
        // Exercice 14: Afficher les caractéristiques d'un livre
        public string  afficheLivre(int identifiant)
        {
            string ch = "[ " + identifiant + " ] ";
            ch += this.getTitre(identifiant) + ", ";
            ch += this.getAuteur(identifiant) + ", ";
            ch += this.getEditeur(identifiant) + ", ";
            ch += this.getGenre(identifiant) + ", ";
            ch += this.getNbExemplaire(identifiant) + " exemplaires.";
            return ch;
        }
        // Exercice 15: Signature
        public void afficherListCatalogue()
        {
            for (int i = 0; i < limite; i++)
            {
                if (catalogue[i].estPresent())
                    Console.WriteLine(this.afficheLivre(i));
            }
        }
        public void afficherListCatalogueReelementPresent()
        {
            for (int i = 0; i < limite; i++)
            {
                if (catalogue[i].estPresent())
                    Console.WriteLine(this.afficheLivre(i));
            }
        }
        public void afficheLivreGenre(Egenre genre)
        {
            for (int i = 0; i < limite; i++)
            {
                if(this.getGenre(i) == genre)
                {
                    Console.WriteLine(this.afficheLivre(i));
                }
            }
        }
        public bool estConnu(Livre l)
        {
            for (int i = 0; i < limite; i++)
            {
                if (this.catalogue[i].equals(l))
                {
                    return true;
                }
            }
            return false;
        }
        public bool reellementPresent(Livre l)
        {
            if (l.estPresent())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool reellementPresent(int id)
        {
            if (catalogue[id].estPresent())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void sortirLivre(int identifiant)
        {
            if(identifiant < limite)
            {
                this.catalogue[identifiant] = this.catalogue[limite -1];
                limite--;
            }
        }

        public int getNbExemplairesParAuteur(string auteur)
        {
            int nbExemplaire = 0;
            string auteurMaj = auteur.ToUpper();
            for (int i = 0; i < limite; i++)
            {
                if (this.catalogue[i].Auteurs == auteurMaj)
                {
                    nbExemplaire += this.catalogue[i].NbExemplaire;
                }
            }
            return nbExemplaire;
        }

        public int getNbExemplairesParGenre(Egenre genre)
        {
            int nbExemplaire = 0;
            for (int i = 0; i < limite; i++)
            {
                if (this.catalogue[i].Genres == genre)
                {
                    nbExemplaire += this.catalogue[i].NbExemplaire;
                }
            }
            return nbExemplaire;
        }
        // Ex 21: Tableaux d'indices 
        public List<int> tabIndiceParAuteur(string auteur)
        {
            List<int> tabIndice = new List<int>();
            string auteurMaj = auteur.ToUpper();
            for (int i = 0; i < limite; i++)
            {
                if (this.catalogue[i].Auteurs == auteurMaj)
                {
                    tabIndice.Add(i);
                }
            }
            return tabIndice;
        }
        public List<int> tabIndiceParGenre(Egenre genre)
        {
            List<int> tabIndice = new List<int>();
             for (int i = 0; i < limite; i++)
            {
                if (catalogue[i].Genres == genre)
                {
                    tabIndice.Add(i); 
                }
            }
            return tabIndice;
        }
        // Ex 20: Ajout de livre v2
        public void ajoutLivreV2(string titre, string auteur, string editeur)
        {
            // On crée l'objet "Livre"
            Livre l = new Livre(titre.ToUpper(), auteur.ToUpper(), editeur.ToUpper());

            // Vérifier si un livre équivalent existe déjà dans le catalogue
            if (estConnu(l))
            {
                // Si le livre existe déjà, on ajoute un exemplaire au livre existant
                for (int i = 0; i < limite; i++)
                {
                    if (catalogue[i].equals(l))
                    {
                        catalogue[i].nouvelExemplaires();
                        return;
                    }
                }
            }
            // Ajouter dans catalogue à l'indice "limite" avec "if" et "else" pour vérifier que le catalogue n'est pas plein
            if (limite < taille)
            {
                catalogue[limite] = l;
                limite++;
            }
            else
            {
                Console.WriteLine("Le catalogue est plein, impossible d'ajouter un livre.");
            }
        }
        // Exercice 22: Appartenance du livre au bibliobus
        public static Bibliobus livreReconnaitre(Livre l)
        {
            Livre ll = new Livre(l.Titres.ToUpper(), l.Auteurs.ToUpper(), l.Editeurs.ToUpper());
            foreach (var b in lb)
            {
                for (int i = 0; i < b.limite; i++)
                {
                    if (b.catalogue[i].equals(ll))
                    {
                        return b;
                    }
                }
            }
            return null;
        }
        // Exercice 23: Mediathèque 
        public void ajoutMedia(Media m)
        {
            for (int i = 0; i < limite; i++)
            {
                if (catalogue[i].equals((Livre)m))
                {
                    catalogue[i].nouvelExemplaires();
                    return;
                }
            }
            if (limite < taille)
            {
                catalogue[limite] = m;
                limite++;
            }
            else
            {
                Console.WriteLine("Le catalogue est plein");
            }
        }
    }
}
