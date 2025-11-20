using CipherInterface;
namespace ACipherClass
{
    public class ACipher : ICipher
    {
        public string Encode(string text)
        {
            string result = String.Empty;
            for (int i = 0; i < text.Length;i++)
            {
                char temp = text[i];
                if (char.IsLetter(temp))
                {
                    int AlphabetSize = 32;
                    char FirstChar = char.IsUpper(temp) ? 'А' : 'а';
                    int step = (temp - FirstChar + 1 + AlphabetSize) % AlphabetSize;
                    temp = (char)(FirstChar + step);
                }
                result += temp;
            }
            return result;
        }
        public string Decode(string text)
        {
            string result = String.Empty;
            for (int i = 0; i < text.Length; i++)
            {
                char temp = text[i];
                if (char.IsLetter(temp))
                {
                    int AlphabetSize = 32;
                    char FirstChar = char.IsUpper(temp) ? 'А' : 'а';
                    int step = (temp - FirstChar + AlphabetSize - 1) % AlphabetSize;
                    temp = (char)(FirstChar + step);
                }
                result += temp;
            }
            return result;
        }
    }
}