using System;
using System.Collections.Generic;
using System.Text;
// Continet les classes "Livre" et "Bibliobus" - TD 1 / TD 2 / TD 3 - Bibliobus
// Cet espace sert à tester les classes et les méthodes créés dans les autres fichiers. Elle affiche les résultats des différentes méthodes et permet de vérifier leur bon fonctionnement. 
// Ceci est un espace de démonstration pour les fonctionnalités implémentées dans les classes "Livre" et "Bibliobus".

namespace BiblioBus_PT2
{
    public class DemoLivre
    {
        public static void Main(string[] args)
        {
            // Entrée des données de livres
            Livre l1 = new Livre("Livre 0", "Skyla Fox", "Paris", Egenre.Documentaire);
            Livre l2 = new Livre("Livre 1", "Pierre Bellemarre", "Insta", Egenre.Policier);
            Livre l3 = new Livre("Livre 2", "Ines Fox", "Cadix", Egenre.Littérature);
            Livre l4 = new Livre("Livre 3", "Skyla Fox", "Paris", Egenre.Documentaire);
            Journal j1 = new Journal("abc", "def", "ghi", "10/04/2026");
                Console.WriteLine(j1.estPresent());
            // Ameliorer l'affichage du bool
            if (l2.estPresent())
                Console.WriteLine("Ce livre est disponible");
            else
                Console.WriteLine("Ce livre n'est pas disponible");
            // Notes antérieures - A NE PAS AFFICHER

            //l2.perteExemplaires();
            //Console.WriteLine(l2.estPresent());
            //Console.WriteLine("l3 Même livre que l2 ???");
            //Console.WriteLine(l3.equals(l2));
            //Livre l4 = l3.nouvelEditeur("Dunod");
            //Console.WriteLine(l1.Genres);
            //Console.WriteLine("Début Bibliobbus");

            // Création du bibliobus et ajout des livres
            l2.perteExemplaires();
            Bibliobus b1 = new Bibliobus("Galaxy");
            b1.ajoutLivre(l1.Titres, l1.Auteurs, l1.Editeurs);
            b1.ajoutLivre(l2.Titres, l2.Auteurs, l2.Editeurs);
            b1.ajoutLivreV2(l4.Titres, l4.Auteurs, l4.Editeurs);
            b1.ajoutLivreV2(l1.Titres, l1.Auteurs, l1.Editeurs);
            //b1.AfficherCatalogue();
            //Console.WriteLine(this.afficheLivre(0));
            b1.afficherListCatalogueReelementPresent();

            foreach(int lst in b1.tabIndiceParAuteur("Skyla Fox"))
            {
                Console.WriteLine(lst);
            }

            // Projet peut être ajouté dans le portfolio académique - Bibliobus 
        }
    }
}