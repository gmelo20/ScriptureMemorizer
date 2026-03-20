using System;
using System.Collections.Generic;
using System.IO;

namespace ScriptureMemorizer
{
    class Program
    {
        static void Main(string[] args)
        {
            // Carregar escrituras do arquivo
            List<Scripture> scriptures = LoadScripturesFromFile("scriptures.txt");

            if (scriptures.Count == 0)
            {
                Console.WriteLine("Nenhuma escritura encontrada. Verifique o arquivo scriptures.txt");
                return;
            }

            // Escolher uma escritura aleatória
            Random rand = new Random();
            Scripture scripture = scriptures[rand.Next(scriptures.Count)];

            // Loop principal do memorizador
            while (true)
            {
                Console.Clear();
                Console.WriteLine(scripture.GetDisplayText());
                Console.WriteLine();
                Console.Write("Pressione Enter para continuar ou digite 'quit' para sair: ");
                string input = Console.ReadLine();

                if (input.ToLower() == "quit")
                    break;

                if (scripture.IsCompletelyHidden())
                {
                    Console.Clear();
                    Console.WriteLine(scripture.GetDisplayText());
                    Console.WriteLine("\nTodas as palavras estão ocultas. Programa encerrado.");
                    break;
                }

                // Esconde algumas palavras (a cada Enter, esconde 3 palavras aleatórias)
                scripture.HideRandomWords(3);
            }
        }

        static List<Scripture> LoadScripturesFromFile(string filePath)
        {
            List<Scripture> scriptures = new List<Scripture>();

            if (!File.Exists(filePath))
            {
                // Criar arquivo padrão com algumas escrituras
                string[] defaultScriptures = {
                    "John 3:16|For God so loved the world that he gave his one and only Son, that whoever believes in him shall not perish but have eternal life.",
                    "Proverbs 3:5-6|Trust in the Lord with all your heart and lean not on your own understanding; in all your ways submit to him, and he will make your paths straight.",
                    "Philippians 4:13|I can do all this through him who gives me strength.",
                    "1 Nephi 3:7|And it came to pass that I, Nephi, said unto my father: I will go and do the things which the Lord hath commanded, for I know that the Lord giveth no commandments unto the children of men, save he shall prepare a way for them that they may accomplish the thing which he commandeth them."
                };
                File.WriteAllLines(filePath, defaultScriptures);
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('|');
                if (parts.Length != 2) continue;

                string referenceStr = parts[0].Trim();
                string text = parts[1].Trim();

                // Interpretar a referência (ex: "John 3:16" ou "Proverbs 3:5-6")
                Reference reference = ParseReference(referenceStr);
                if (reference != null)
                {
                    scriptures.Add(new Scripture(reference, text));
                }
            }

            return scriptures;
        }

        static Reference ParseReference(string referenceStr)
        {
            // Separa livro e o resto
            int lastSpace = referenceStr.LastIndexOf(' ');
            if (lastSpace == -1) return null;

            string book = referenceStr.Substring(0, lastSpace);
            string chapterVerse = referenceStr.Substring(lastSpace + 1);

            // Separa capítulo e versículo(s)
            string[] chapterVerseParts = chapterVerse.Split(':');
            if (chapterVerseParts.Length != 2) return null;

            if (!int.TryParse(chapterVerseParts[0], out int chapter))
                return null;

            string versePart = chapterVerseParts[1];
            if (versePart.Contains('-'))
            {
                string[] verses = versePart.Split('-');
                if (verses.Length == 2 && int.TryParse(verses[0], out int startVerse) && int.TryParse(verses[1], out int endVerse))
                {
                    return new Reference(book, chapter, startVerse, endVerse);
                }
            }
            else
            {
                if (int.TryParse(versePart, out int verse))
                {
                    return new Reference(book, chapter, verse);
                }
            }

            return null;
        }
    }
}