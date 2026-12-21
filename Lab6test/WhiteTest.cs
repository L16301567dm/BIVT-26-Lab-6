using Lab6;

namespace Lab6test
{
    [TestClass]
    public sealed class WhiteTest
    {
        Lab6.White _main = new Lab6.White();
        const double E = 0.0001;

        public static IEnumerable<object[]> FirstCases => new object[][]
        {
            new object[] { Texts.TextCases[0], 27.6 },
            new object[] { Texts.TextCases[1], 25.333333333333332 },
            new object[] { Texts.TextCases[2], 18 },
            new object[] { Texts.TextCases[3], 16.8 },
            new object[] { Texts.TextCases[4], 19.4 },
            new object[] { Texts.TextCases[5], 16.8 }
        };

        [TestMethod]
        [DynamicData(nameof(FirstCases))]
        public void Test01(string text, double expected)
        {
            var studentAnswer = _main.Task1(text);

            Assert.AreEqual(expected, studentAnswer, E);
        }

        public static IEnumerable<object[]> SecondCases => new object[][]
        {
            new object[] { Texts.TextCases[0], 5, 12 },
            new object[] { Texts.TextCases[1], 1, 42 },
            new object[] { Texts.TextCases[2], 1, 12 },
            new object[] { Texts.TextCases[3], 4, 14 },
            new object[] { Texts.TextCases[4], 6, 2 },
            new object[] { Texts.TextCases[5], 6, 0 }
        };

        [TestMethod]
        [DynamicData(nameof(SecondCases))]
        public void Test02(string text, int vowels, int expected)
        {
            var studentAnswer = _main.Task2(text, vowels);

            Assert.AreEqual(expected, studentAnswer);
        }

        private static string[,] table = new string[,]
        {
            { "это", "[]" },
            { "которая", "@@" },
            { "one", "-_-" },
            { "the", "-_-" },
            { "полит", "><" },
            { "пол", ")(" },
            { "total", ":)" }
        };

        private static string[] answers = new string[]
        {
            $"1 июля 2015 года Греция объявила о дефолте по государственному долгу, став первой развитой страной в истории, @@ не смогла выплатить свои долговые обязательства в полном объеме. Сумма дефолта составила порядка {1.6} миллиарда евро или {1.9} миллиарда долларов. Этому предшествовали долгие переговоры с международными кредиторами, такими как Международный валютный фонд (МВФ), Европейский центральный банк (ЕЦБ) и Европейская комиссия (ЕК), о программах финансовой помощи и реструктуризации долга. Основными причинами дефолта стали недостаточная эффективность реформ, направленных на улучшение финансовой стабильности страны, а также политическая нестабильность, что вызвало потерю доверия со стороны международных инвесторов и кредиторов. Последствия дефолта оказались глубокими и долгосрочными: сокращение кредитного рейтинга страны, увеличение затрат на заемный капитал, рост стоимости заимствований и утрата доверия со стороны международных инвесторов.",
            "William Shakespeare, widely regarded as -_- of -_- greatest writers in -_- English language, authored a :) of 37 plays, along with numerous poems and sonnets. He was born in Stratford-upon-Avon, England, in 1564, and died in 1616. Shakespeare's most famous works, including \"Romeo and Juliet\", \"Hamlet\", \"Macbeth\", and \"Othello\" were written during -_- late 16th and early 17th centuries. \"Romeo and Juliet\", a tragic tale of young love, was penned around 1595. \"Hamlet\", -_- of his most celebrated tragedies, was written in -_- early 1600s, followed by \"Macbeth\", a gripping drama exploring themes of ambition and power, around 1606. \"Othello\", a tragedy revolving around jealousy and deceit, was also composed during this period, believed to be around 1603.",
            "Двигатель самолета – [] сложная инженерная конструкция, обеспечивающая подъем, управление и движение в воздухе! Он состоит из множества компонентов, каждый из которых играет важную роль в общей работе механизма. Внутреннее устройство двигателя включает в себя компрессор, камеру сгорания, турбину и системы управления и охлаждения. Принцип работы основан на воздушно-топливной смеси, @@ подвергается сжатию, воспламенению и расширению, обеспечивая движение воздушного судна.",
            "После многолетних исследований ученые обнаружили тревожную тенденцию в вырубке лесов Амазонии. Анализ данных показал, что основной участник разрушения лесного покрова – человеческая деятельность! За последние десятилетия рост объема вырубки достиг критических показателей. Главными факторами, способствующими этому, являются промышленные рубки, производство древесины, расширение сельскохозяйственных угодий и незаконная добыча древесины. Это приводит к очень Очень ОЧЕНЬ очень-очень серьезным экологическим последствиям, таким как потеря биоразнообразия, ухудшение климата и угроза вымирания многих видов животных и растений.",
            "Рельсы, рельсы, шпалы, шпалы, едет поезд -123 запоздалый? Первое, первое самое кругосветное путешествие было осуществлено флотом, возглавляемым португальским исследователем Фернаном Магелланом. Путешествие началось 20 сентября 1519 года, когда флот, состоящий из пяти кораблей и примерно 270 человек, отправился из порту Сан-Лукас в Испании. Хотя Магеллан не закончил свое путешествие из-за гибели в битве на Филиппинах в 1521 году, его экспедиция стала первой, @@ успешно обогнула Землю и доказала ее круглую форму. Это путешествие открыло новые морские пути и имело огромное значение для картографии и географических открытий.",
            "Фьорды – [] ущелья, формирующиеся ледниками и заполняющиеся морской водой. Название происходит от древнескандинавского слова \"fjǫrðr\". Эти глубокие заливы, окруженные высокими горами, представляют захватывающие виды и природную красоту. Они популярны среди туристов и известны под разными названиями: в Норвегии – \"фьорды\", в Шотландии – \"фьордс\", в Исландии – \"фьордар\". Фьорды играют важную роль в культуре и туризме региона, продолжая вдохновлять людей со всего мира."
        };

        public static IEnumerable<object[]> ThirdCases => new object[][]
        {
            new object[] { Texts.TextCases[0], table, answers[0] },
            new object[] { Texts.TextCases[1], table, answers[1] },
            new object[] { Texts.TextCases[2], table, answers[2] },
            new object[] { Texts.TextCases[3], table, answers[3] },
            new object[] { Texts.TextCases[4], table, answers[4] },
            new object[] { Texts.TextCases[5], table, answers[5] }
        };

        [TestMethod]
        [DynamicData(nameof(ThirdCases))]
        public void Test03(string text, string[,] table, string expected)
        {
            var studentAnswer = _main.Task3(text, table);

            Assert.AreEqual(expected, studentAnswer);
        }

        public static IEnumerable<object[]> FourthCases => new object[][]
        {
            new object[] { Texts.TextCases[0], 26 },
            new object[] { Texts.TextCases[1], 105 },
            new object[] { Texts.TextCases[2], 0 },
            new object[] { Texts.TextCases[3], 0 },
            new object[] { Texts.TextCases[4], 42 },
            new object[] { Texts.TextCases[5], 0 }
        };

        [TestMethod]
        [DynamicData(nameof(FourthCases))]
        public void Test04(string text, int expected)
        {
            var studentAnswer = _main.Task4(text);

            Assert.AreEqual(expected, studentAnswer);
        }

        public static IEnumerable<object[]> FifthCases => new object[][]
        {
            new object[]
            {
                Texts.TextCases.Select(s => s.ToCharArray()).ToArray(), 44, new char[6][]
                {
                    new char[]
                    {
                        'и', 'ю', 'л', 'я', 'г', 'о', 'д', 'а', 'Г', 'р', 'е', 'ц', 'б', 'ъ', 'в', 'ф', 'т', 'п', 'с',
                        'у', 'н', 'м', 'й', 'з', 'к', 'ы', 'ь', 'С', 'Э', 'ш', 'ж', 'М', 'В', 'Ф', 'Е', 'Ц', 'Б', 'К',
                        'х', 'щ', 'О', 'ч', 'э', 'П'
                    },
                    new char[]
                    {
                        'W', 'i', 'l', 'a', 'm', 'S', 'h', 'k', 'e', 's', 'p', 'r', 'w', 'd', 'y', 'g', 'o', 'n', 'f',
                        't', 'E', 'u', 'H', 'b', 'A', 'v', 'c', 'R', 'J', 'M', 'O', 'x', 'j'
                    },
                    new char[]
                    {
                        'Д', 'в', 'и', 'г', 'а', 'т', 'е', 'л', 'ь', 'с', 'м', 'о', 'э', 'ж', 'н', 'я', 'р', 'к', 'у',
                        'ц', 'б', 'п', 'ч', 'ю', 'щ', 'д', 'ъ', 'з', 'х', 'О', 'ы', 'й', 'В', 'П', 'ш'
                    },
                    new char[]
                    {
                        'П', 'о', 'с', 'л', 'е', 'м', 'н', 'г', 'т', 'и', 'х', 'д', 'в', 'а', 'й', 'у', 'ч', 'ы', 'б',
                        'р', 'ж', 'ю', 'ц', 'к', 'А', 'з', 'п', 'ш', 'я', 'ь', 'З', 'ъ', 'Г', 'ф', 'щ', 'э', 'Э', 'О',
                        'Ч', 'Е', 'Н', 'Ь'
                    },
                    new char[]
                    {
                        'Р', 'е', 'л', 'ь', 'с', 'ы', 'р', 'ш', 'п', 'а', 'д', 'т', 'о', 'з', 'й', 'П', 'в', 'м', 'к',
                        'у', 'г', 'н', 'и', 'б', 'щ', 'ф', 'я', 'Ф', 'М', 'ч', 'С', 'Л', 'И', 'Х', 'х', 'э', 'ц', 'З',
                        'ю', 'Э'
                    },
                    new char[]
                    {
                        'Ф', 'ь', 'о', 'р', 'д', 'ы', 'э', 'т', 'у', 'щ', 'е', 'л', 'я', 'ф', 'м', 'и', 'ю', 'с', 'н',
                        'к', 'а', 'з', 'п', 'й', 'в', 'Н', 'х', 'г', 'f', 'j', 'ǫ', 'r', 'ð', 'Э', 'б', 'ж', 'О', 'Ш',
                        'И'
                    },
                }
            }
        };

        [TestMethod]
        [DynamicData(nameof(FifthCases))]
        public void Test05(char[][] input, int expected, char[][] output)
        {
            var studentAnswer = _main.Task5(input, out char[][] studentOutput);

            Assert.AreEqual(expected, studentAnswer);
            Assert.AreEqual(output.Length, studentOutput.Length);
            for (int i = 0; i < input.Length; i++)
            {
                Assert.AreSequenceEqual(output[i], studentOutput[i]);
            }
        }
    }
}
