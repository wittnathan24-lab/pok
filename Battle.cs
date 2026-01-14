using System;
using System.Collections.Generic;
using System.Media;
using System.Windows;
namespace PokemonBattle
{
    public class Battle
    {
        public Pokemon PokemonJoueur { get; set; }
        public Pokemon PokemonEnnemi { get; set; }
        public Player Joueur { get; set; }
        private int Tour { get; set; }
        private string? DernierObjetUtilise { get; set; }
        public bool VeutContinuer { get; set; }

        public Battle(Pokemon pokemonJoueur, Pokemon pokemonEnnemi, Player joueur)
        {
            PokemonJoueur = pokemonJoueur;
            PokemonEnnemi = pokemonEnnemi;
            Joueur = joueur;
            Tour = 0;
        }

        public void Start()
        {
            Console.WriteLine($"\n========== COMBAT ==========");
            Console.WriteLine($"{PokemonJoueur.Nom} VS {PokemonEnnemi.Nom}");
            Console.WriteLine("============================\n");

            while (PokemonJoueur.EstVivant && PokemonEnnemi.EstVivant)
            {
                ExecuteTour();
            }

            AfficherResultat();
        }

        private void ExecuteTour()
        {
            Tour++;
            Console.WriteLine($"\n--- TOUR {Tour} ---");
            AfficherEtat();

            bool actionEffectuee = false;
            
            while (!actionEffectuee)
            {
                int choix = AfficherMenuJoueur();

                switch (choix)
                {
                    case 1:
                        int indexAttaque = ChoisirAttaque();
                        if (indexAttaque >= 0 && indexAttaque < PokemonJoueur.Attaques.Count)
                        {
                            string nomAttaque = PokemonJoueur.Attaques[indexAttaque].Nom;
                            PokemonJoueur.Attaquer(PokemonEnnemi, nomAttaque);
                            actionEffectuee = true;
                        }
                        break;

                    case 2:
                        bool resultat = UtiliserObjet();
                        // Si potion utilisée, le tour n'est pas terminé
                        // Si autre objet, le tour est terminé
                        if (resultat && DernierObjetUtilise != "Potion")
                        {
                            actionEffectuee = true;
                        }
                        break;

                    case 3:
                        Console.WriteLine($"-> {PokemonJoueur.Nom} s'enfuit du combat!");
                        PokemonJoueur.Pv = 0;
                        return;
                }
            }

            if (PokemonEnnemi.EstVivant)
            {
                Console.WriteLine($"\n-> {PokemonEnnemi.Nom} attaque!");
                Random rand = new Random();
                int indexAttaqueEnnemi = rand.Next(PokemonEnnemi.Attaques.Count);
                string nomAttaqueEnnemi = PokemonEnnemi.Attaques[indexAttaqueEnnemi].Nom;
                PokemonEnnemi.Attaquer(PokemonJoueur, nomAttaqueEnnemi);
            }

            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
        }
        private void PlaySoundFromFile()
        {
            var player = new SoundPlayer(@"yippee-original-sound-effect-made-with-Voicemod.mp3");
             player.Play(); // or PlaySync() for synchronous playback
        }
        private int AfficherMenuJoueur()
        {
            Console.WriteLine($"\nQue faire ?");
            Console.WriteLine("1. Attaquer");
            Console.WriteLine("2. Utiliser un objet");
            Console.WriteLine("3. Fuir");
            Joueur.AfficherArgent();
            Console.Write("Choix (1-3): ");

            int choix = 0;
            while (!int.TryParse(Console.ReadLine(), out choix) || choix < 1 || choix > 3)
            {
                Console.Write("Choix invalide. Réessayez: ");
            }
            return choix;
        }

        private int ChoisirAttaque()
        {
            Console.WriteLine("\nAttaques disponibles:");
            for (int i = 0; i < PokemonJoueur.Attaques.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {PokemonJoueur.Attaques[i].Nom} (Puissance: {PokemonJoueur.Attaques[i].Puissance})");
            }
            Console.Write("Choisir une attaque (1-" + PokemonJoueur.Attaques.Count + "): ");

            int choix = 0;
            while (!int.TryParse(Console.ReadLine(), out choix) || choix < 1 || choix > PokemonJoueur.Attaques.Count)
            {
                Console.Write("Choix invalide. Réessayez: ");
            }
            return choix - 1;
        }

        private bool UtiliserObjet()
        {
            Joueur.Inventaire.DisplayInventory();
            if (Joueur.Argent == 0)
            {
                Console.WriteLine("vous n'avez pas assez d'argent pour acheter des objets.");
                return false;
            }

            var itemList = new List<string>();
            int index = 1;
            
            foreach (var nomObjet in Joueur.Inventaire.Items.Keys)
            {
                int coutObjet = ObtenirCoutObjet(nomObjet);
                Console.WriteLine($"{index}. {nomObjet} x{Joueur.Inventaire.Items[nomObjet]} - {coutObjet}€");
                itemList.Add(nomObjet);
                index++;
            }
            Console.WriteLine($"{itemList.Count + 1}. Annuler");

            Console.Write("Choix: ");
            int choix = 0;
            
            while (!int.TryParse(Console.ReadLine(), out choix) || choix < 1 || choix > itemList.Count + 1)
            {
                Console.Write("Choix invalide. Réessayez: ");
            }

            if (choix == itemList.Count + 1)
            {
                return false;
            }

            string nomObjetChoisi = itemList[choix - 1];
            int cost = ObtenirCoutObjet(nomObjetChoisi);

            if (nomObjetChoisi == "Potion")
            {
                if (Joueur.Argent < cost)
                {
                    Console.WriteLine("-> Argent insuffisant pour acheter une Potion!");
                    return false;
                }
                if (PokemonJoueur.Pv == Pokemon.MaxPv)
                {
                    Console.WriteLine($"-> {PokemonJoueur.Nom} a déjà la santé au maximum!");
                    return false;
                }
                PokemonJoueur.Soigner(20);
                Console.WriteLine($"-> {PokemonJoueur.Nom} utilise une Potion et récupère 20 PV!");
                DernierObjetUtilise = "Potion";
                PlaySoundFromFile();
            }
            else if (nomObjetChoisi == "Pokéball")
            {
                if (Joueur.Argent < cost)
                {
                    Console.WriteLine("-> Argent insuffisant pour acheter une Pokéball!");
                    return false;
                }
                Random rand = new Random();
                if (rand.NextDouble() < 0.4)
                {
                    Console.WriteLine($"-> Succès! {PokemonEnnemi.Nom} a été capturé!");
                    PokemonEnnemi.RecevoirDegats(PokemonEnnemi.Pv);
                }
                else
                {
                    int degatsPerte = PokemonEnnemi.Pv / 4;
                    PokemonEnnemi.RecevoirDegats(degatsPerte);
                    Console.WriteLine($"-> Échec! {PokemonEnnemi.Nom} s'échappe et subit {degatsPerte} dégâts!");
                }
                DernierObjetUtilise = "Pokéball";
            }
            else if (nomObjetChoisi == "Fleur")
            {
                if (Joueur.Argent < cost)
                {
                    Console.WriteLine("-> Argent insuffisant pour acheter une Fleur!");
                    return false;
                }
                Console.WriteLine($"-> {PokemonJoueur.Nom} utilise une Fleur sur {PokemonEnnemi.Nom}!");
                Console.WriteLine($"-> {PokemonEnnemi.Nom} tombe amoureux/amoureuse de {PokemonJoueur.Nom}!");
                Console.WriteLine($"-> {PokemonEnnemi.Nom} est trop amoureux/amoureuse pour continuer le combat!");
                PokemonEnnemi.RecevoirDegats(PokemonEnnemi.Pv);
                DernierObjetUtilise = "Fleur";
            }

            Joueur.DepenseArgent(cost);
            Joueur.Inventaire.RemoveItem(nomObjetChoisi, 0);
            Console.WriteLine($"-> Dépense: -{cost}€ (Argent: {Joueur.Argent}€)");
            return true;
        }

        private int ObtenirCoutObjet(string nomObjet)
        {
            return nomObjet switch
            {
                "Potion" => 100,
                "Pokéball" => 200,
                "Fleur" => 1000,
                _ => 0
            };
        }

        private void AfficherEtat()
        {
            Console.WriteLine($"{PokemonJoueur.Nom}: {PokemonJoueur.Pv}/{Pokemon.MaxPv} PV");
            Console.WriteLine($"{PokemonEnnemi.Nom}: {PokemonEnnemi.Pv}/{Pokemon.MaxPv} PV");
        }

        private void AfficherResultat()
        {
            Console.WriteLine("\n========== RÉSULTAT ==========");
            if (PokemonJoueur.EstVivant)
            {
                Console.WriteLine($"Victoire! {PokemonJoueur.Nom} a gagné!");
                Joueur.GagneArgent(500);
                Console.WriteLine($"\nVoulez-vous continuer à combattre ? (o/n)");
                string? reponse = Console.ReadLine()?.ToLower();
                VeutContinuer = (reponse == "o" || reponse == "yes");
                
                // Restaurer les PV du pokémon pour le prochain combat
                if (VeutContinuer)
                {
                    PokemonJoueur.Soigner(Pokemon.MaxPv);
                }
            }
            else
            {
                Console.WriteLine($"Défaite! {PokemonEnnemi.Nom} a gagné!");
                VeutContinuer = false;
            }
            Console.WriteLine("==============================\n");
        }
    }
}