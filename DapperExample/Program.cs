using Dapper;
using DapperExample.Entities;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace DapperExample
{
    internal class Program
    {
        private static readonly string _connectionString = "Server=localhost;Database=LibraryDb;User Id=sa;Password=bitspa.1;TrustServerCertificate=true";

        //static async Task Main(string[] args)
        //{
        //    var results = await GetCategoriesAsync();
        //    Console.WriteLine(JsonSerializer.Serialize(results));
        //}

        //static async Task<IEnumerable<Category>> GetCategoriesAsync()
        //{
        //    using SqlConnection connection = new(_connectionString);
        //    connection.Open();
        //    return await connection.QueryAsync<Category>("SELECT Id, Name FROM Categories WHERE Id IN @Ids", new { Ids = new int[] { 1, 2, 4 } });
        //}

        static void Main(string[] args)
        {
            Console.WriteLine(JsonSerializer.Serialize(GetBooks(), new JsonSerializerOptions { WriteIndented = true }));

            Console.WriteLine("Press 1 to add a new book otherwise press any key to exit");
            if (short.TryParse(Console.ReadLine(), out var option))
            {
                if (option == 1)
                {
                    Console.Write("Name: ");
                    var name = Console.ReadLine();

                    Console.Write("CategoryId: ");
                    var categoryId = Console.ReadLine();

                    Console.Write("ISBN: ");
                    var isbn = Console.ReadLine();

                    Console.Write("Publication Date: ");
                    var pubDate = Console.ReadLine();

                    var book = new Book()
                    {
                        Name = name ?? string.Empty,
                        Category = new Category { CategoryId = Convert.ToInt32(categoryId), Name = string.Empty },
                        ISBN = isbn,
                        PublicationDate = DateTime.Parse(pubDate ?? DateTime.Now.ToString("dd/MM/yyyy"))
                    };

                    AddRecord(book);
                }
            }
        }

        static IEnumerable<Book> GetBooks()
        {
            var query = "SELECT B.Id, B.Name, BD.ISBN, BD.PublicationDate, C.Id AS CategoryId, C.Name, A.Id AS AuthorId, A.FirstName, A.LastName" +
                " FROM BookAuthors AS BA" +
                " INNER JOIN Books AS B ON B.Id = BA.BookId" +
                " INNER JOIN Categories AS C ON C.Id = B.CategoryId" +
                " INNER JOIN BookDetails BD ON BD.BookId = B.Id" +
                " INNER JOIN Authors AS A ON A.Id = BA.AuthorId;";

            using var con = new SqlConnection(_connectionString);
            con.Open();

            var books = con.Query<Book, Category, Author, Book>(query, (book, category, author) =>
            {
                book.Category = category;
                book.Authors.Add(author);
                return book;
            }, splitOn: "CategoryId, AuthorId");

            return books;
        }

        static void AddRecord(Book book)
        {
            using var con = new SqlConnection(_connectionString);
            con.Open();

            var query = "INSERT INTO Books VALUES(@name, @categoryId)";
            con.Execute(query, new { book.Name, book.Category?.CategoryId });

            var newId = con.ExecuteScalar("SELECT @@IDENTITY");

            query = "INSERT INTO BookDetails VALUES(@bookId, @isbn, @publicationDate)";
            con.Execute(query, new { BookId = Convert.ToInt32(newId), book.ISBN, book.PublicationDate });
        }
    }
}
