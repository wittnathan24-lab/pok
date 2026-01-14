using System;

namespace PokemonBattle
{
    public class Flower : IItem
    {
        public string Nom { get; set; }
        public int Cost { get; set; }

        public Flower(int cost = 1000)
        {
            Nom = "Fleur";
            Cost = cost;
        }

        public void Utiliser(Pokemon pokemon, Pokemon? ennemi = null)
        {
            if (ennemi == null)
            {
                Console.WriteLine("-> Impossible d'utiliser une Fleur ici!");
                return;
            }

            Console.WriteLine($"-> {pokemon.Nom} utilise une Fleur sur {ennemi.Nom}!");
            Console.WriteLine($"-> {ennemi.Nom} tombe amoureux/amoureuse de {pokemon.Nom}!");
            Console.WriteLine($"-> {ennemi.Nom} est trop amoureux/amoureuse pour continuer le combat!");
            
            // Mettre fin au combat en mettant les PV de l'ennemi à 0
            ennemi.RecevoirDegats(ennemi.Pv);
        }
    }
}