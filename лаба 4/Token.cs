using System;
using System.Xml.Serialization;

namespace TextTokenizer
{
    // Говорим сериализатору, какие классы могут быть внутри Token
    [XmlInclude(typeof(Word))]
    [XmlInclude(typeof(Punctuation))]
    public abstract class Token
    {
        [XmlText] // Значение выводится прямо внутрь тега
        public string Value { get; set; }

        [XmlIgnore]
        public int LineNumber { get; set; }
        public Token() { }

        public Token(string value, int lineNumber=1)
        {
            Value = value;
            LineNumber = lineNumber;
        }

        public override string ToString()
        {
            return Value;
        }
    }

    public class Word : Token
    {
        public Word() : base() { }
        public Word(string value, int lineNumber = 1) : base(value, lineNumber) { }
    }

    public class Punctuation : Token
    {
        public Punctuation() : base() { }
        public Punctuation(string value, int lineNumber = 1) : base(value, lineNumber) { }
    }
}