using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace TextTokenizer
{
    public class ConcordanceEntry
    {
        public int Frequency { get; set; }
        public SortedSet<int> LineNumbers { get; set; }

        public ConcordanceEntry()
        {
            LineNumbers = new SortedSet<int>();
        }
    }

    [XmlRoot("text")] // Корневой тег будет <text>
    public class Text
    {
        [XmlElement("sentence")] // Тег для предложений
        public List<Sentence> Sentences { get; set; }

        public Text()
        {
            Sentences = new List<Sentence>();
        }

        public void AddSentence(Sentence sentence)
        {
            Sentences.Add(sentence);
        }

        // Построение конкорданса
        public SortedDictionary<string, ConcordanceEntry> BuildConcordance()
        {
            Dictionary<string, ConcordanceEntry> concordance = new Dictionary<string, ConcordanceEntry>(StringComparer.Ordinal);

            foreach (var sentence in Sentences)
            {
                foreach (var token in sentence.Tokens)
                {
                    if (token is Word word && !string.IsNullOrWhiteSpace(word.Value))
                    {
                        string key = word.Value.ToLowerInvariant();

                        if (!concordance.TryGetValue(key, out ConcordanceEntry entry))
                        {
                            entry = new ConcordanceEntry();
                            concordance[key] = entry;
                        }

                        entry.Frequency++;
                        entry.LineNumbers.Add(word.LineNumber);
                    }
                }
            }

            return new SortedDictionary<string, ConcordanceEntry>(concordance, StringComparer.Ordinal);
        }
        public override string ToString()
        {
            return string.Join(" ", Sentences.Select(s => s.ToString()));
        }
    }
}