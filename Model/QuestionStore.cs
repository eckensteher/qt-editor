using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace qt.Model
{
    static class QuestionStore
    {
        static public string? DatabaseFilename { get; private set; }

        public static void LoadDatabase(string Filename)
        {
            DatabaseFilename = Filename;
        }

    }
}
