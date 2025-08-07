using DelegateTask.cs;
using System.Runtime.InteropServices;
//Anynomous Method
Func<Book,object> func = delegate (Book B) {  throw new NotImplementedException(); };
Func<Book, object> func1 = delegate (Book B) { throw new NotImplementedException(); };
Func<Book, object> func2 = delegate (Book B) { throw new NotImplementedException(); };
//lambda expression
Func<Book, object> fun4(Book B) => throw new NotImplementedException(); // the two others are same.