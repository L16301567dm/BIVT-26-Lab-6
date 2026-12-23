using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        #region place for your methods (3+)

        private bool IsLetter(char c)
        {
            return Regex.IsMatch(new string(c, 1), @"\A\p{L}\z");
        }

        private bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }

        private bool IsWordJoiner(char c)
        {
            return c == '-' || c == '\'';
        }

        private bool IsSentenceEnd(char c)
        {
            return c == '.' || c == '!' || c == '?';
        }

        private bool IsPunctuation(char c)
        {
            return Regex.IsMatch(new string(c, 1), @"\A\p{P}\z");
        }

        private bool IsRemovablePunctuation(char c)
        {
            return IsPunctuation(c) && !IsSentenceEnd(c);
        }

        private int LetterOrder(char c)
        {
            if (c == 'ё')
                return 'е' * 2 + 1;

            return c * 2;
        }

        private void AddToArray(ref string[] array, string item)
        {
            Array.Resize(ref array, array.Length + 1);
            array[array.Length - 1] = item;
        }

        private void AddPosition(
            ref (int start, int length)[] positions,
            int start,
            int length)
        {
            Array.Resize(ref positions, positions.Length + 1);
            positions[positions.Length - 1] = (start, length);
        }

        private (int start, int length)[] FindWords(string text)
        {
            (int start, int length)[] positions =
                new (int start, int length)[0];

            int i = 0;

            while (i < text.Length)
            {
                if (!IsLetter(text[i]))
                {
                    i++;
                    continue;
                }

                int start = i;
                i++;

                while (i < text.Length)
                {
                    if (IsLetter(text[i]))
                    {
                        i++;
                        continue;
                    }

                    if (IsWordJoiner(text[i]) &&
                        i + 1 < text.Length &&
                        IsLetter(text[i + 1]))
                    {
                        i++;
                        continue;
                    }

                    break;
                }

                AddPosition(ref positions, start, i - start);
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

                bool digitBefore =
                    begin > 0 && IsDigit(text[begin - 1]);

                bool digitAfter =
                    end < text.Length && IsDigit(text[end]);

                if (digitBefore || digitAfter)
                    continue;

                AddToArray(
                    ref words,
                    text.Substring(begin, positions[i].length));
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

                if (i > 0 &&
                    text[i - 1] == '-' &&
                    (i == 1 ||
                     (!IsLetter(text[i - 2]) &&
                      !IsDigit(text[i - 2]))))
                {
                    start = i - 1;
                }

                while (i < text.Length && IsDigit(text[i]))
                    i++;

                if (i + 1 < text.Length &&
                    (text[i] == '.' || text[i] == ',') &&
                    IsDigit(text[i + 1]))
                {
                    i++;

                    while (i < text.Length && IsDigit(text[i]))
                        i++;
                }

                bool letterBefore =
                    digitsStart > 0 &&
                    IsLetter(text[digitsStart - 1]);

                bool letterAfter =
                    i < text.Length &&
                    IsLetter(text[i]);

                if (!letterBefore && !letterAfter)
                {
                    AddToArray(
                        ref numbers,
                        text.Substring(start, i - start));
                }
            }

            return numbers;
        }

        public int Parse(string text)
        {
            int result = 0;
            bool negative = false;
            int i = 0;

            if (text.Length > 0 &&
                (text[0] == '-' || text[0] == '+'))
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
            string[] answer = new string[0];
            string[] parts = text.Split(new char[] { ' ' });
            string line = "";

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0)
                    continue;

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

            return answer;
        }

        public string Task2(string text, string sequence)
        {
            bool[] remove = new bool[text.Length];
            (int start, int length)[] positions = FindWords(text);

            for (int i = 0; i < positions.Length; i++)
            {
                int begin = positions[i].start;
                int end = begin + positions[i].length;
                string word = text.Substring(begin, positions[i].length);

                if (!word.Contains(sequence))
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
                while (right < text.Length &&
                       IsRemovablePunctuation(text[right]))
                {
                    remove[right] = true;
                    right++;
                }
            }

            string answer = "";

            for (int i = 0; i < text.Length; i++)
            {
                if (remove[i])
                    continue;

                char c = text[i];

                if (c == ' ' &&
                    (answer.Length == 0 ||
                     answer[answer.Length - 1] == ' '))
                {
                    continue;
                }

                answer = answer + c;
            }

            return answer.TrimEnd(' ');
        }

        public (char, double)[] Task3(string text)
        {
            string[] words = GetWords(text);

            return words
                .Select(word =>
                    word.Substring(0, 1).ToLowerInvariant()[0])
                .GroupBy(letter => letter)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => LetterOrder(group.Key))
                .Select(group =>
                    (group.Key, (double)group.Count() / words.Length))
                .ToArray();
        }

        public int Task4(string text)
        {
            int answer = 0;
            string[] numbers = GetNumbers(text);

            for (int i = 0; i < numbers.Length; i++)
                answer += Parse(numbers[i]);

            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = new string[symbols.Length][];

            int[] results = new int[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = new string[0];
                string word = "";

                for (int j = 0; j <= symbols[i].Length; j++)
                {
                    if (j < symbols[i].Length &&
                        IsLetter(symbols[i][j]))
                    {
                        word = word + symbols[i][j];
                    }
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
                {
                    median = sorted[n / 2];
                }
                else
                {
                    median =
                        (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
                }

                answer = sorted[n - 1] - median;
            }

            return answer;
        }
    }
}