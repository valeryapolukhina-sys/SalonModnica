using System;
using System.Text;

namespace SalonModnica
{
    public static class CaesarCipher
    {
        private const int Key = 3;

        public static string Encrypt(string text)
        {
            return ShiftText(text, Key);
        }

        public static string Decrypt(string text)
        {
            return ShiftText(text, -Key);
        }

        private static string ShiftText(string text, int shift)
        {
            if (string.IsNullOrEmpty(text)) return text;

            StringBuilder result = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    if (c >= 'А' && c <= 'Я') baseChar = 'А';
                    if (c >= 'а' && c <= 'я') baseChar = 'а';

                    int offset = c - baseChar;
                    int newOffset = (offset + shift) % 32;
                    if (newOffset < 0) newOffset += 32;
                    result.Append((char)(baseChar + newOffset));
                }
                else if (char.IsDigit(c)) // <--- ДОБАВЛЕНО ДЛЯ ЦИФР
                {
                    int digit = c - '0';
                    int newDigit = (digit + shift) % 10;
                    if (newDigit < 0) newDigit += 10;
                    result.Append(newDigit.ToString());
                }
                else
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }
    }
}