#nullable disable
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryApp
{
    internal class BookItem
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Translator { get; set; }
        public string Publisher { get; set; }
        public string ISBN { get; set; }
        public string Pages { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ImagePath { get; set; }
    }

    internal static class Data
    {
        public static string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static List<BookItem> Books = new List<BookItem>();

        public static string[] titles = Array.Empty<string>();
        public static string[] authors = Array.Empty<string>();
        public static string[] translators = Array.Empty<string>();
        public static string[] publishers = Array.Empty<string>();
        public static string[] isbns = Array.Empty<string>();
        public static string[] pages = Array.Empty<string>();
        public static decimal[] prices = Array.Empty<decimal>();
        public static string[] descriptions = Array.Empty<string>();
        public static int[] categories = Array.Empty<int>();

        static readonly Dictionary<string, Image> pictureCache = new Dictionary<string, Image>();

        //  Номууд (Books + Categories JOIN) 
        public static void LoadBooks()
        {
            var list = new List<BookItem>();

            string sql = @"
                SELECT b.BookId,
                       b.Title,
                       b.Author,
                       b.Translator,
                       b.Publisher,
                       b.ISBN,
                       b.Pages,
                       b.Price,
                       b.Description,
                       b.CategoryId,
                       c.CategoryName,
                       b.ImagePath
                FROM Books b
                INNER JOIN Categories c ON b.CategoryId = c.CategoryId
                ORDER BY b.BookId;";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new BookItem
                        {
                            BookId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = reader.GetString(2),
                            Translator = reader.GetString(3),
                            Publisher = reader.GetString(4),
                            ISBN = reader.GetString(5),
                            Pages = reader.GetInt32(6).ToString(),
                            Price = reader.GetDecimal(7),
                            Description = reader.GetString(8),
                            CategoryId = reader.GetInt32(9),
                            CategoryName = reader.GetString(10),
                            ImagePath = reader.GetString(11)
                        });
                    }
                }
            }

            Books = list;
            SyncLegacyArrays(list);
        }

        private static void SyncLegacyArrays(List<BookItem> list)
        {
            int n = list.Count;
            titles = new string[n];
            authors = new string[n];
            translators = new string[n];
            publishers = new string[n];
            isbns = new string[n];
            pages = new string[n];
            prices = new decimal[n];
            descriptions = new string[n];
            categories = new int[n];

            for (int i = 0; i < n; i++)
            {
                titles[i] = list[i].Title;
                authors[i] = list[i].Author;
                translators[i] = list[i].Translator;
                publishers[i] = list[i].Publisher;
                isbns[i] = list[i].ISBN;
                pages[i] = list[i].Pages;
                prices[i] = list[i].Price;
                descriptions[i] = list[i].Description;
                categories[i] = list[i].CategoryId;
            }
        }

        // ================= Сагс (CartItems хүснэгт) =================

        // Сагсанд ном нэмэх (байвал тоог нэмнэ)
        public static void AddToCart(int bookId, int quantity)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM CartItems WHERE BookId = @BookId)
                    UPDATE CartItems SET Quantity = Quantity + @Quantity WHERE BookId = @BookId;
                ELSE
                    INSERT INTO CartItems (BookId, Quantity) VALUES (@BookId, @Quantity);";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Сагсны мөрийн тоо
        public static int CartCount()
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM CartItems", conn))
            {
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // Сагснаас нэг номыг хасах
        public static void RemoveFromCart(int bookId)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("DELETE FROM CartItems WHERE BookId = @BookId", conn))
            {
                cmd.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Сагсыг бүхэлд нь хоослох
        public static void ClearCart()
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("DELETE FROM CartItems", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ================= Номын зураг =================
        public static Image GetPicture(int i)
        {
            if (i < 0 || i >= Books.Count) return null;

            string fileName = Books[i].ImagePath;
            if (string.IsNullOrWhiteSpace(fileName)) return null;

            if (pictureCache.TryGetValue(fileName, out Image cached))
                return cached;

            string folder = Path.Combine(Application.StartupPath, "images");
            string fullPath = Path.Combine(folder, fileName);

            if (!File.Exists(fullPath))
            {
                string alt = Path.ChangeExtension(fullPath,
                    Path.GetExtension(fullPath).Equals(".png", StringComparison.OrdinalIgnoreCase) ? ".jpg" : ".png");
                if (File.Exists(alt)) fullPath = alt;
                else return null;
            }

            using (Image original = Image.FromFile(fullPath))
            {
                var bmp = new Bitmap(original);
                pictureCache[fileName] = bmp;
                return bmp;
            }
        }
    }
}