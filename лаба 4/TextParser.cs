using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace TextTokenizer
{
    public class TextParser
    {
        public static Text ParseFile(string filePath)
        {
            Text text = new Text();
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {filePath} не найден!");
                return text;
            }

            string content = File.ReadAllText(filePath);
            return ParseText(content);
        }

        public static Text ParseText(string content)
        {
            Text text = new Text();
            if (string.IsNullOrWhiteSpace(content))
                return text;

            // Разбиваем на предложения с сохранением их позиций в исходном тексте
            string sentencePattern = @"[^.!?]+[.!?]*";
            MatchCollection sentenceMatches = Regex.Matches(content, sentencePattern);

            foreach (Match sentenceMatch in sentenceMatches)
            {
                string rawSentence = sentenceMatch.Value;
                if (string.IsNullOrWhiteSpace(rawSentence))
                    continue;

                Sentence sentence = new Sentence();
                string tokenPattern = @"([А-Яа-яЁёA-Za-z0-9]+)|([^\sА-Яа-яЁёA-Za-z0-9])";
                MatchCollection tokenMatches = Regex.Matches(rawSentence, tokenPattern);

                foreach (Match tokenMatch in tokenMatches)
                {
                    int absoluteIndex = sentenceMatch.Index + tokenMatch.Index;
                    int lineNumber = 1;
                    for (int i = 0; i < absoluteIndex; i++)
                    {
                        if (content[i] == '\n')
                            lineNumber++;
                    }

                    if (tokenMatch.Groups[1].Success)
                    {
                        sentence.AddToken(new Word(tokenMatch.Value, lineNumber));
                    }
                    else if (tokenMatch.Groups[2].Success)
                    {
                        sentence.AddToken(new Punctuation(tokenMatch.Value, lineNumber));
                    }
                }

                if (sentence.Tokens.Count > 0)
                {
                    text.AddSentence(sentence);
                }
            }

            return text;
        }
    }
}