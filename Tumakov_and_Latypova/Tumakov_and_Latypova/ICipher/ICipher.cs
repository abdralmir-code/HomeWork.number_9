using System;
namespace Tumakov_and_Latypova
{
    internal interface ICipher
    {
        string encode(string string1);
        string decode(string string2);
    }
}
