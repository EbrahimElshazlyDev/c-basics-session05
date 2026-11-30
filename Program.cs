using Commn;
using Commn.Enum_Question;

namespace C_Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            #region Q.1
            //  Book book1 = new Book();
            //Console.WriteLine(book1.password); //error because password is private and hard to access from out class 
            #endregion

            #region Q.2
            //Book book1 = new Book();
            // Console.WriteLine(book1.copiesInStock); //error because internal  to access must same project

            #endregion

            #region Q.3
            //Book book = new Book();
            //book.title = "Test";
            //Console.WriteLine(book.title);
            #endregion

            #region Q.4

            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion

            #region Q.5
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);


            #endregion

            #region Q.6


            //int gNumber = 1;
            //Genre G1;
            //if (Enum.IsDefined(typeof(Genre), gNumber))
            //{
            //    G1 = (Genre)gNumber;
            //    Console.WriteLine(G1);
            //}
            //else
            //{
            //    Console.WriteLine("invalid");
            //}
            #endregion

            #region Q.7
            //Genre genr = Genre.Fiction;
            //string res = genr.ToString();
            //Console.WriteLine(res);

            #endregion

            #region Q.8
            //string genreText = "science";
            //Genre genre=(Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(genre);
            #endregion

            #region Q.9
            Genre genre;
            //string genreText = "Mystery";
            //if (Enum.TryParse(genreText, true, out genre))
            //{
            //    Console.WriteLine(genre);
            //}
            //else
            //{ 
            //Console.WriteLine("Unknown");
            //}

            #endregion

        }
    }
}

