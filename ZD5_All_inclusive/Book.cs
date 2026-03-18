using System;

namespace ZD5_All_inclusive
{
    public class Book
    {
        public string title = "Неизвестно";
        public int pages;

        public string GetInfo()
        {
            return $"Книга: {title}, страниц: {pages}";
        }
    }
}