using System;
using System.Collections.Generic;

namespace PokemonBattle
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Player joueur = new Player("Dresseur", 2000);

            
            List<Attaque> attaquesPikachu = new List<Attaque>
            {
                new Attaque("Éclair", PokemonType.Electrique, 20, TypeAction.Degats),
                new Attaque("Soin", PokemonType.Electrique, 15, TypeAction.Soin),
                new Attaque("Vampirisme", PokemonType.Electrique, 10, TypeAction.Vampirisme),
                new Attaque("Tonnerre", PokemonType.Electrique, 100, TypeAction.Degats)
            };

            Pokemon pikachu = new Pokemon("Pikachu", PokemonType.Electrique, 1000, 15, attaquesPikachu);

            
            joueur.Inventaire.AddItem("Potion", 1);
            joueur.Inventaire.AddItem("Pokéball", 1);
            joueur.Inventaire.AddItem("Fleur", 1);

            Console.WriteLine($"Bienvenue {joueur.Nom}!");
            joueur.AfficherArgent();
            Console.WriteLine("Appuyez sur une touche pour commencer...");
            Console.ReadKey();

            // Boucle de combats
            List<Pokemon> pokemonsAdversaires = GénérerPokemonsAdversaires();
            Random rand = new Random();
            bool jouer = true;

            while (jouer)
            {
                Pokemon pokemonEnnemi = pokemonsAdversaires[rand.Next(pokemonsAdversaires.Count)];

                Console.WriteLine($"\nUn pokémon sauvage apparaît: {pokemonEnnemi.Nom}!");
                Console.WriteLine("Appuyez sur une touche pour commencer le combat...");
                Console.ReadKey();

                // Démarrer le combat
                Battle battle = new Battle(pikachu, pokemonEnnemi, joueur);
                battle.Start();

                jouer = battle.VeutContinuer;
            }

            // Afficher l'argent final
            Console.WriteLine($"\nArgent final: {joueur.Argent}€");
            Console.WriteLine("Merci d'avoir joué!");
        }

        static List<Pokemon> GénérerPokemonsAdversaires()
        {
            var pokemons = new List<Pokemon>();

            
            pokemons.Add(new Pokemon("Raichu", PokemonType.Electrique, 95, 18, new List<Attaque>
            {
                new Attaque("Éclair", PokemonType.Electrique, 20, TypeAction.Degats),
                new Attaque("Tonnerre", PokemonType.Electrique, 100, TypeAction.Degats),
                new Attaque("Surge", PokemonType.Electrique, 40, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Magnéton", PokemonType.Electrique, 90, 16, new List<Attaque>
            {
                new Attaque("Éclair", PokemonType.Electrique, 20, TypeAction.Degats),
                new Attaque("Rayon Laser", PokemonType.Electrique, 60, TypeAction.Degats),
                new Attaque("Tremblement", PokemonType.Electrique, 50, TypeAction.Degats)
            }));

            
            pokemons.Add(new Pokemon("Salamèche", PokemonType.Feu, 100, 18, new List<Attaque>
            {
                new Attaque("Flammèche", PokemonType.Feu, 25, TypeAction.Degats),
                new Attaque("Vampirisme", PokemonType.Feu, 20, TypeAction.Vampirisme),
                new Attaque("Incinération", PokemonType.Feu, 80, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Dracaufeu", PokemonType.Feu, 110, 22, new List<Attaque>
            {
                new Attaque("Flammèche", PokemonType.Feu, 25, TypeAction.Degats),
                new Attaque("Danse Flamme", PokemonType.Feu, 90, TypeAction.Degats),
                new Attaque("Lance-Flammes", PokemonType.Feu, 120, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Ponyta", PokemonType.Feu, 80, 14, new List<Attaque>
            {
                new Attaque("Flammèche", PokemonType.Feu, 25, TypeAction.Degats),
                new Attaque("Galop", PokemonType.Feu, 35, TypeAction.Degats),
                new Attaque("Incinération", PokemonType.Feu, 80, TypeAction.Degats)
            }));

            
            pokemons.Add(new Pokemon("Carapuce", PokemonType.Eau, 95, 16, new List<Attaque>
            {
                new Attaque("Éclaboussure", PokemonType.Eau, 20, TypeAction.Degats),
                new Attaque("Soin", PokemonType.Eau, 15, TypeAction.Soin),
                new Attaque("Dégât", PokemonType.Eau, 70, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Flotteur", PokemonType.Eau, 105, 17, new List<Attaque>
            {
                new Attaque("Éclaboussure", PokemonType.Eau, 20, TypeAction.Degats),
                new Attaque("Bulle d'Eau", PokemonType.Eau, 60, TypeAction.Degats),
                new Attaque("Hydro-Cannon", PokemonType.Eau, 110, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Lokhlass", PokemonType.Eau, 120, 19, new List<Attaque>
            {
                new Attaque("Éclaboussure", PokemonType.Eau, 20, TypeAction.Degats),
                new Attaque("Vague Glacée", PokemonType.Eau, 85, TypeAction.Degats),
                new Attaque("Onde Hydro", PokemonType.Eau, 100, TypeAction.Degats)
            }));

            
            pokemons.Add(new Pokemon("Bulbizarre", PokemonType.Plante, 90, 15, new List<Attaque>
            {
                new Attaque("Fouet Lianes", PokemonType.Plante, 30, TypeAction.Degats),
                new Attaque("Poudre Soin", PokemonType.Plante, 25, TypeAction.Soin),
                new Attaque("Énergie Verte", PokemonType.Plante, 75, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Florizarre", PokemonType.Plante, 110, 20, new List<Attaque>
            {
                new Attaque("Fouet Lianes", PokemonType.Plante, 30, TypeAction.Degats),
                new Attaque("Feuille d'Acier", PokemonType.Plante, 90, TypeAction.Degats),
                new Attaque("Tempête Florale", PokemonType.Plante, 120, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Chenille", PokemonType.Plante, 70, 12, new List<Attaque>
            {
                new Attaque("Crachin", PokemonType.Plante, 15, TypeAction.Degats),
                new Attaque("Soin Naturel", PokemonType.Plante, 20, TypeAction.Soin),
                new Attaque("Feuille Tranchante", PokemonType.Plante, 55, TypeAction.Degats)
            }));

            pokemons.Add(new Pokemon("Métamorph", PokemonType.Plante, 100, 18, new List<Attaque>
            {
                new Attaque("Fouet Lianes", PokemonType.Plante, 30, TypeAction.Degats),
                new Attaque("Spore Sommeil", PokemonType.Plante, 40, TypeAction.Degats),
                new Attaque("Éruption Florale", PokemonType.Plante, 95, TypeAction.Degats)
            }));

            return pokemons;
        }
    }
}