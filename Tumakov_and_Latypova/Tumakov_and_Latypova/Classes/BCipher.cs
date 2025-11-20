using System;
namespace Tumakov_and_Latypova
{
    class BCipher : ICipher
    {
        public string encode(string string2)
        {
            string result = string.Empty;
            foreach (char j in string2)
            {
                if (j >= 'а' && j <= 'я')
                {
                    result += (char)('а' + ('я' - j));
                }
                else
                {
                    result += (char)('А' + ('Я' - j));
                }
            }
            return result;
        }
        public string decode(string string1)
        {
            string result = string.Empty;
            foreach (char c in string1)
            {
                if (c >= 'а' && c <= 'я')
                {
                    result += (char)('а' + ('я' - c));
                }
                else
                {
                    result += (char)('А' + ('Я' - c));
                }
            }
            return result;
         } 
    }
}
