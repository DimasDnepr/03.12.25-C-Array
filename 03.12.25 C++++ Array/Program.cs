namespace _03._12._25_C_____Array
{    
    internal class Program
    {
        static void Main(string[] args)
        {
            ////            Завдання 4
            ////Дано 2 масиви розмірності M і N відповідно.
            ////Необхідно переписати до третього масиву загальні елементи перших двох масивів без повторень.
            const int n = 10;
            const int m = 15;
            Random rand = new Random();
            int[] Array1 = new int[n];
            int[] Array2 = new int[m];

            int counter = 0;
            int countUnique3 = 0;

            //init
            for (int i = 0; i < Array1.Length; i++)
                Array1[i] = rand.Next(1, n);

            for (int i = 0; i < Array2.Length; i++)
                Array2[i] = rand.Next(1, m);

            Console.WriteLine("Array2: [{0}]", string.Join(',', Array2));
            Console.WriteLine("Array1: [{0}]", string.Join(",", Array1));


            int[] Array3 = new int[n + m];
            int nm = 0;
            for (int i = 0; i < Array2.Length; i++)
                Array3[nm++] = Array2[i];

            for (int i = 0; i < Array1.Length; i++)
                Array3[nm++] = Array1[i];
            Console.WriteLine("Array3: [{0}]", string.Join(",", Array3));

            for (int i = 0; i < Array3.Length; i++)
            {
                counter = 0;
                for (int j = i; j < Array3.Length; j++)
                {
                    if (Array3[j] == Array3[i])
                        counter++;
                }
                if (counter == 1)
                {
                    countUnique3++;
                    //Console.Write(Array3[i] + " ");
                }
            }

            int[] Array4 = new int[countUnique3];
            if (countUnique3 > 0)
            {
                int k = 0;
                for (int i = 0; i < Array3.Length; i++)
                {
                    counter = 0;
                    for (int j = i; j < Array3.Length; j++)
                    {
                        if (Array3[j] == Array3[i])
                            counter++;
                    }
                    if (counter == 1)
                    {
                        Array4[k++] = Array3[i];
                    }
                }
            }
            Console.WriteLine("Array4: [{0}]", string.Join(",", Array4));

            //        Завдання 6
            //Користувач вводить речення з клавіатури.Вам необхідно підрахувати кількість слів у ньому.
            //Console.Write("Enter sentence: ");
            //string sentence = Console.ReadLine();
            //int countWord = 0;
            //for(int i=0;i<sentence.Length;i++)
            //{
            //    if(sentence[i] == ' ' || i == sentence.Length-1)
            //        countWord++;
            //}
            //Console.WriteLine(sentence);
            //Console.WriteLine("Count word = "+countWord);


            //            Завдання 7
            //Користувач вводить речення з клавіатури.Вам необхідно перевернути кожне слово речення і відобразити результат на екран.
            //Наприклад:
            //•	користувач ввів: "sun cat dogs dogs cup tea".
            //•	після перевороту: "nus tac sgod puc aet".

            //Console.Write("Enter sentence: ");
            //string sentence = Console.ReadLine();

            //string[] wordsArray = sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            //string[] wordRevers = new string[wordsArray.Length];

            //for (int i = 0; i < wordsArray.Length; i++)
            //{
            //    char[] chars = wordsArray[i].ToCharArray();
            //    Array.Reverse(chars);
            //    wordRevers[i] = new string(chars);
            //}

            //string result = string.Join(" ", wordRevers);
            //Console.WriteLine(result);

        }
    }
}
