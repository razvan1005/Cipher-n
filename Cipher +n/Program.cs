using System;
using System.Text;

namespace Cipher__n
{
    internal class Program
    {
        class PlusNCipher
        {

            private static string ApplyShift(string text, int shift)
            {
                StringBuilder result = new StringBuilder();

                foreach (char ch in text)
                {

                    if (ch >= 'A' && ch <= 'Z')
                    {
                        char letter = (char)(ch + shift);


                        if (letter > 'Z')
                            letter = (char)(letter - 26);
                        else if (letter < 'A')
                            letter = (char)(letter + 26);

                        result.Append(letter);
                    }

                    else if (ch >= 'a' && ch <= 'z')
                    {
                        char letter = (char)(ch + shift);


                        if (letter > 'z')
                            letter = (char)(letter - 26);
                        else if (letter < 'a')
                            letter = (char)(letter + 26);

                        result.Append(letter);
                    }
                    else
                    {
        
                        result.Append(ch);
                    }
                }

                return result.ToString();
            }


            public static string Encrypt(string text, int n)
            {
                int shift = n % 26;
                return ApplyShift(text, shift);
            }

            public static string Decrypt(string text, int n)
            {
                int shift = (n % 26) * -1;
                return ApplyShift(text, shift);
            }


            public static void Cryptanalysis(string cipherText)
            {
                Console.WriteLine("\n=== Cryptanalysis (+n) ===");

                for (int key = 0; key <= 25; key++)
                {
                    string attempt = Decrypt(cipherText, key);
                    Console.WriteLine($"Key {key,2}: {attempt}");
                }
            }
        }

        static void Main()
        {
            Console.Write("Text: ");
            string plainText = Console.ReadLine();

            Console.Write("\nn (0..25): ");
            int n = int.Parse(Console.ReadLine());


            string cipherText = PlusNCipher.Encrypt(plainText, n);
            Console.WriteLine("\nCiphertext (+n): " + cipherText);


            string decryptedText = PlusNCipher.Decrypt(cipherText, n);
            Console.WriteLine("\nDecrypted (-n): " + decryptedText);

            PlusNCipher.Cryptanalysis(cipherText);
        }
    }
}
