using Microsoft.VisualStudio.TestTools.UnitTesting;
using LibraryManagement;

namespace LibraryTests
{
    [TestClass]
    public class LibraryTest
    {
        [TestMethod]
        public void TestAddBook()
        {
            Library lib = new Library();
            Book book = new Book { Title = "Test", Author = "A", ISBN = "123" };

            lib.AddBook(book);

            Assert.AreEqual(1, lib.Books.Count);
        }

        [TestMethod]
        public void TestRegisterBorrower()
        {
            Library lib = new Library();
            Borrower b = new Borrower { Name = "Giridhar", LibraryCardNumber = "001" };

            lib.RegisterBorrower(b);

            Assert.AreEqual(1, lib.Borrowers.Count);
        }

        [TestMethod]
        public void TestBorrowBook()
        {
            Library lib = new Library();

            Book book = new Book { Title = "Test", Author = "A", ISBN = "123" };
            Borrower b = new Borrower { Name = "Giridhar", LibraryCardNumber = "001" };

            lib.AddBook(book);
            lib.RegisterBorrower(b);

            lib.BorrowBook("123", "001");

            Assert.IsTrue(book.IsBorrowed);
            Assert.AreEqual(1, b.BorrowedBooks.Count);
        }

        [TestMethod]
        public void TestReturnBook()
        {
            Library lib = new Library();

            Book book = new Book { Title = "Test", Author = "A", ISBN = "123" };
            Borrower b = new Borrower { Name = "Giridhar", LibraryCardNumber = "001" };

            lib.AddBook(book);
            lib.RegisterBorrower(b);

            lib.BorrowBook("123", "001");
            lib.ReturnBook("123", "001");

            Assert.IsFalse(book.IsBorrowed);
        }

        [TestMethod]
        public void TestViewBooks()
        {
            Library lib = new Library();
            lib.AddBook(new Book { Title = "Test", Author = "A", ISBN = "123" });

            Assert.AreEqual(1, lib.ViewBooks().Count);
        }
    }
}