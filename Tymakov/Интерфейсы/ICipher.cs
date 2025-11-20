namespace CipherInterface
{
    public interface ICipher
    {
        string Encode(string input_text);
        string Decode(string input_text);
    }
}