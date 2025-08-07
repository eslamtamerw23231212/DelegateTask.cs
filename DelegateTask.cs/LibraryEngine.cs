using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateTask.cs
{
    // تعريف الـ Delegate

    internal class LibraryEngine
    {
        // الدالة تأخذ قائمة كتب ومندوب يقوم بعملية على كل كتاب
        public static void ProcessBooks(List<Book> blist, BookDelegate process)
        {
            foreach (Book book in blist)
            {
                process(book);
            }
        }
    }
}