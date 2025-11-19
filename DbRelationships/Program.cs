using DbRelationships.Entities;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace DbRelationships
{
    internal class Program
    {
        private static readonly string _connectionString = "Server=localhost;Database=LibraryDb;User Id=sa;Password=bitspa.1;TrustServerCertificate=true";

        static void Main(string[] args)
        {
            var books = GetBooks();
            foreach (var book in books)
            {
                Console.WriteLine(JsonSerializer.Serialize(book));
            }
        }

        static void SpreadOperator()
        {
            var list = new List<Category>() { new() { Name = "cat1" }, new() { Name = "cat2" } };
            var list2 = new List<Category>() { new() { Name = "cat1" }, new() { Name = "cat2" } };
            var list3 = new List<Category>() { new() { Name = "cat1" }, new() { Name = "cat2" } };
            List<Category> sOp = [.. list, .. list2, .. list3, .. new List<Category>() { new() { Name = "aaaaaaa" } }];

            List<Category> categories = [];
            foreach (var category in sOp)
            {
                categories.Add(category);
            }
        }

        static void Ranges()
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8 };
            int[] numRange = numbers[..^0];
        }

        static IEnumerable<Book> GetBooks()
        {
            var query = "SELECT B.Id, B.Name, C.Id AS CategoryId, C.Name AS Category, BD.ISBN, BD.PublicationDate, A.Id AS AuthorId, A.FirstName, A.LastName" +
                " FROM BookAuthors AS BA" +
                " INNER JOIN Books AS B ON B.Id = BA.BookId" +
                " INNER JOIN Categories AS C ON C.Id = B.CategoryId" +
                " INNER JOIN BookDetails BD ON BD.BookId = B.Id" +
                " INNER JOIN Authors AS A ON A.Id = BA.AuthorId";

            using var connection = new SqlConnection(_connectionString);
            var cmd = new SqlCommand(query, connection);
            connection.Open();
            var dr = cmd.ExecuteReader();

            if (!dr.HasRows)
            {
                throw new Exception("No records found!");
            }

            //var books = new List<Book>();
            var booksDict = new Dictionary<int, Book>();

            while (dr.Read())
            {
                var book = new Book()
                {
                    Id = dr.GetInt32("Id"),
                    Name = dr.GetString("Name"),
                    Category = new Category() { Id = dr.GetInt32("CategoryId"), Name = dr.GetString("Category") },
                    ISBN = dr.GetString("ISBN"),
                    PublicationDate = dr.GetDateTime("PublicationDate"),
                    Authors = [new Author() {
                        Id = dr.GetInt32("AuthorId"),
                        FirstName = dr.GetString("FirstName"),
                        LastName = dr.GetString("LastName") }
                    ]
                };

                //books.Add(book);

                //if (!booksDict.ContainsKey(book.Id))
                //{
                //    booksDict.Add(book.Id, book);
                //}
                //else
                //{
                //    var b = booksDict[book.Id];
                //    b.Authors.Add(book.Authors.Single());
                //}

                if (!booksDict.TryAdd(book.Id, book))
                {
                    booksDict[book.Id].Authors.Add(book.Authors.First());
                }
            }

            return booksDict.Values;

            //var filteredBooks = books.GroupBy(b => b.Id).Select(g =>
            //{
            //    var groupedBook = g.First();
            //    groupedBook.Authors = [.. g.Select(b => b.Authors.First())];
            //    return groupedBook;
            //});

            //return filteredBooks;
        }
    }
}
