using System;

namespace PokemonBattle
{
    public class Player
    {
        public string Nom { get; set; }
        public int Argent { get; set; }
        public Inventory Inventaire { get; set; }

        public Player(string nom, int argentDeDepart)
        {
            Nom = nom;
            Argent = argentDeDepart;
            Inventaire = new Inventory();
        }

        public bool AcheterObjet(string nomObjet, int cost, int quantite = 1)
        {
            int coutTotal = cost * quantite;

            if (Argent < coutTotal)
            {
                Console.WriteLine($"-> Argent insuffisant! Il vous manque {coutTotal - Argent}€");
                return false;
            }

            Argent -= coutTotal;
            Inventaire.AddItem(nomObjet, quantite);
            Console.WriteLine($"-> Achat réussi! Argent restant: {Argent}€");
            return true;
        }

        public void DepenseArgent(int montant)
        {
            Argent -= montant;
            if (Argent < 0)
                Argent = 0;
        }

        public void GagneArgent(int montant)
        {
            Argent += montant;
            Console.WriteLine($"-> +{montant}€ ! Argent total: {Argent}€");
        }

        public void AfficherArgent()
        {
            Console.WriteLine($"Argent: {Argent}€");
        }
    }
}