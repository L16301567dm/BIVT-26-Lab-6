using System;
using System.Linq;

namespace Lab6
{
    public class Blue
    {
        #region  place for your methods (3+)
        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '`' || c == '\'' || c == '\u2019';
        }
        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }
        private bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }
        private bool IsRemovablePunctuation(char c)
        {
            return char.IsPunctuation(c) && !IsSentenceEnd(c);
        }
        private int LetterOrder(char c)
        {
            if (c == '\u0451')
                return '\u0435' * 2 + 1;
            return c * 2;
        }
        private void AddToArray(ref string[] array, string item)
        {
            Array.Resize(ref array, array.Length + 1);
            array[array.Length - 1] = item;
        }
        private (int start, int length)[] FindWords(string text)
        {
            (int start, int length)[] positions = new (int start, int length)[0];
            int i = 0;
            while (i < text.Length)
            {
                if (!IsWordChar(text[i]))
                {
                    i++;
                    continue;
                }

                int start = i;
                bool hasLetter = false;
                while (i < text.Length && IsWordChar(text[i]))
                {
                    if (char.IsLetter(text[i]))
                        hasLetter = true;
                    i++;
                }
                if (hasLetter)
                {
                    Array.Resize(ref positions, positions.Length + 1);
                    positions[positions.Length - 1] = (start, i - start);
                }
            }
            return positions;
        }
        public string[] GetWords(string text)
        {
            (int start, int length)[] positions = FindWords(text);
            string[] words = new string[0];
            for (int i = 0; i < positions.Length; i++)
            {
                int begin = positions[i].start;
                int end = begin + positions[i].length;
                bool digitBefore = begin > 0 && IsDigit(text[begin - 1]) && char.IsLetter(text[begin]);
                bool digitAfter = end < text.Length && IsDigit(text[end]) && char.IsLetter(text[end - 1]);
                if (digitBefore || digitAfter)
                    continue;

                AddToArray(ref words, text.Substring(begin, positions[i].length));
            }
            return words;
        }
        public string[] GetNumbers(string text)
        {
            string[] numbers = new string[0];
            int i = 0;
            while (i < text.Length)
            {
                if (!IsDigit(text[i]))
                {
                    i++;
                    continue;
                }

                int digitsStart = i;
                int start = i;
                if (i > 0 && text[i - 1] == '-' && (i == 1 || !char.IsLetterOrDigit(text[i - 2])))
                    start = i - 1;

                while (i < text.Length && IsDigit(text[i]))
                    i++;
                if (i + 1 < text.Length && (text[i] == '.' || text[i] == ',') && IsDigit(text[i + 1]))
                {
                    i++;
                    while (i < text.Length && IsDigit(text[i]))
                        i++;
                }
                bool letterBefore = digitsStart > 0 && char.IsLetter(text[digitsStart - 1]);
                bool letterAfter = i < text.Length && char.IsLetter(text[i]);
                if (!letterBefore && !letterAfter)
                    AddToArray(ref numbers, text.Substring(start, i - start));
            }
            return numbers;
        }
        public int Parse(string text)
        {
            int result = 0;
            bool negative = false;
            int i = 0;

            if (text.Length > 0 && (text[0] == '-' || text[0] == '+'))
            {
                negative = text[0] == '-';
                i = 1;
            }

            while (i < text.Length && IsDigit(text[i]))
            {
                result = result * 10 + (text[i] - '0');
                i++;
            }

            if (negative)
                return -result;
            return result;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            answer = new string[0];
            string[] parts = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string line = "";

            for (int i = 0; i < parts.Length; i++)
            {
                if (line.Length == 0)
                {
                    line = parts[i];
                }
                else if (line.Length + 1 + parts[i].Length <= lineSize)
                {
                    line = line + " " + parts[i];
                }
                else
                {
                    AddToArray(ref answer, line);
                    line = parts[i];
                }
            }

            if (line.Length > 0)
                AddToArray(ref answer, line);
            // end

            return answer;
        }
        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here
            bool[] remove = new bool[text.Length];
            (int start, int length)[] positions = FindWords(text);
            for (int i = 0; i < positions.Length; i++)
            {
                int begin = positions[i].start;
                int end = begin + positions[i].length;

                if (!text.Substring(begin, positions[i].length).Contains(sequence))
                    continue;

                for (int j = begin; j < end; j++)
                    remove[j] = true;

                int left = begin - 1;
                while (left >= 0 && IsRemovablePunctuation(text[left]))
                {
                    remove[left] = true;
                    left--;
                }

                int right = end;
                while (right < text.Length && IsRemovablePunctuation(text[right]))
                {
                    remove[right] = true;
                    right++;
                }
            }
            answer = "";
            for (int i = 0; i < text.Length; i++)
            {
                if (remove[i])
                    continue;

                char c = text[i];
                if (c == ' ' && (answer.Length == 0 || answer[answer.Length - 1] == ' '))
                    continue;

                answer = answer + c;
            }
            answer = answer.TrimEnd(' ');
            // end

            return answer;
        }
        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;
            // code here
            string[] words = GetWords(text);
            answer = words
                .Select(word => char.ToLowerInvariant(word[0]))
                .Where(letter => char.IsLetter(letter))
                .GroupBy(letter => letter)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => LetterOrder(g.Key))
                .Select(g => (g.Key, (double)g.Count() / words.Length))
                .ToArray();
            // end

            return answer;
        }
        public int Task4(string text)
        {
            int answer = 0;

            // code here
            string[] numbers = GetNumbers(text);
            for (int i = 0; i < numbers.Length; i++) answer += Parse(numbers[i]);
            // end

            return answer;
        }
        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            words = new string[symbols.Length][];
            int[] results = new int[symbols.Length];
            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = new string[0];
                string word = "";
                for (int j = 0; j <= symbols[i].Length; j++)
                {
                    if (j < symbols[i].Length && char.IsLetter(symbols[i][j])) word = word + symbols[i][j];
                    else if (word.Length > 0)
                    {
                        AddToArray(ref words[i], word);
                        word = "";
                    }
                }
                results[i] = words[i].Length;
            }
            if (results.Length > 0)
            {
                int[] sorted = (int[])results.Clone();
                Array.Sort(sorted);

                int n = sorted.Length;
                double median;
                if (n % 2 == 1)
                    median = sorted[n / 2];
                else
                    median = (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;

                answer = sorted[n - 1] - median;
            }
            // end

            return answer;
        }
    }
}
