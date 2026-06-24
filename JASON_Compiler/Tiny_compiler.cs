using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Complier_Project
{

    public class Tiny_compiler
    {
        public static scanner Tiny_Scanner = new scanner();
        public static List<Token> TokenStream = new List<Token>();
        public static List<string> Error_List = new List<string>();

        public static void Start_Compiling(string SourceCode) //character by character
        {

            Tiny_Scanner.StartScanning(SourceCode);

        }

    }
}
