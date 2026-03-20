using System;
using System.Collections.Generic;
using System.Linq;

namespace ScriptureMemorizer
{
    public class Scripture
    {
        private Reference _reference;
        private List<Word> _words;

        public Scripture(Reference reference, string text)
        {
            _reference = reference;
            _words = text.Split(' ').Select(word => new Word(word)).ToList();
        }

        public void HideRandomWords(int count)
        {
            Random rand = new Random();
            int hiddenCount = 0;
            int attempts = 0;
            int maxAttempts = _words.Count * 2; // Evitar loop infinito caso todas já estejam ocultas

            while (hiddenCount < count && attempts < maxAttempts && !IsCompletelyHidden())
            {
                int index = rand.Next(_words.Count);
                if (!_words[index].IsHidden())
                {
                    _words[index].Hide();
                    hiddenCount++;
                }
                attempts++;
            }
        }

        public bool IsCompletelyHidden()
        {
            return _words.All(word => word.IsHidden());
        }

        public string GetDisplayText()
        {
            string referenceText = _reference.GetDisplayText();
            string wordsText = string.Join(" ", _words.Select(w => w.GetDisplayText()));
            return $"{referenceText}\n{wordsText}";
        }
    }
}