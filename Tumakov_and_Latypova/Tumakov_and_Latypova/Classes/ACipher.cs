using System;
namespace Tumakov_and_Latypova
{
    class ACipher : ICipher
    {
        public string encode(string string1)
        {
            string result = string.Empty;
            foreach(char i in string1)
            {
                result += (char)(i + 1);            
            }
            return result;
        }
        public string decode(string string2)
        {
            string result = string.Empty;
            foreach (char k in string2)
            {
                result += (char)(k - 1);
            }
            return result;
        }
    }
}
