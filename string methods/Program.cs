namespace string_methods
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //MyLength("Helloo");


            //Contains("Hello World", "world");

            //Console.WriteLine(MyStartsWith("Hello World", "hel"));

            //Console.WriteLine(MyEndsWith("Hello World", "wor"));

            //MySubstring(6);

            //MySubstring(0, 5);

            //Console.WriteLine(MyIndexOf('w'));

            //Console.WriteLine(Contains("WORLD"));

            //Console.WriteLine(MyTrim());
            //Console.WriteLine("   Hello World   ");
            //MySplit(':');
        }

        static bool Contains(string text, string subText)
        {
            text = text.ToLower();
            subText = subText.ToLower();

            for (int i = 0; i <= text.Length - subText.Length; i++)
            {
                bool match = true;

                for (int j = 0; j < subText.Length; j++)
                {
                    if (text[i + j] != subText[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                    return true;
            }

            return false;
        }





        static void MyLength(string text)
        {
            int count = 0;

            try
            {
                for (int i = 0; true; i++)
                {
                    char c = text[i];
                    count++;

                }


            }
            catch (Exception)
            {
                Console.WriteLine(count);

            }

        }

        static bool MyStartsWith(string text, string prefix)
        {

            text = text.ToLower();
            prefix = prefix.ToLower();
            if (prefix.Length > text.Length)
                return false;
            for (int i = 0; i < prefix.Length; i++)
            {
                if (text[i] != prefix[i])
                    return false;
            }
            return true;
        }


        static bool MyEndsWith(string text, string suffix)
        {
            text = text.ToLower();
            suffix = suffix.ToLower();

            if (suffix.Length > text.Length)
            {
                return false;
            }
            for (int i = 0; i < suffix.Length; i++)
            {
                if (text[text.Length - suffix.Length + i] != suffix[i])
                {
                    return false;
                }
            }
            return true;


        }

        static void MySubstring(int startIndex)
        {
            string text = "hello wworld";
            string result = "";
            for (int i = startIndex; i < text.Length; i++)
            {

                result += text[i];
            }
            Console.WriteLine(result);

        }

        static void MySubstring(int startIndex, int length)
        {
            string text = "hello wworld";
            string result = "";

            for (int i = startIndex; i < startIndex + length && i < text.Length; i++)
            {
                result += text[i];
            }
            Console.WriteLine(result);
        }



        static int MyIndexOf(char text)
        {
            string str = "hello world";
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == text)
                {
                    return i + 1;
                }
            }
            return -1;
        }


        static int Contains(string subText)
        {
            string text = "Hello World";
            text = text.ToLower();
            subText = subText.ToLower();

            for (int i = 0; i <= text.Length - subText.Length; i++)
            {
                bool match = true;

                for (int j = 0; j < subText.Length; j++)
                {
                    if (text[i + j] != subText[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                    return i + 1;
            }

            return -1;
        }


        static string MyTrim()
        {
            string text = "   Hello World   ";
            string result = "";
            int startIndex = 0;
            int endIndex = text.Length - 1;

            while (text[startIndex] == ' ')
            {
                startIndex++;
            }
            while (text[endIndex] == ' ')
            {
                endIndex--;
            }
            for (int i = startIndex; i <= endIndex; i++)
            {
                result += text[i];
            }

            return result;
        }


        static void MySplit(char separator)
        {
            string text = ":Hello :World :from :CSharp";
            string currentWord = "";
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == separator)
                {
                    Console.WriteLine(currentWord);
                    currentWord = "";
                }
                else
                {
                    currentWord += text[i];


                }
            }

            if (currentWord.Length > 0)
            {
                Console.WriteLine(currentWord);
            }

        }
    }
}
