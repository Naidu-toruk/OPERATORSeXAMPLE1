using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPERATORSeXAMPLE1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BOOL IS A DATATYPE .IT WILL STORE ONLY TRUE OR FALSE ONLY.
            /*CASES:
             --------------
            TRUE  &&  TRUE=>TRUE
            TRUE   &&  FALSE=>FALSE
            FALSE &&  FALSE=>FALSE
            -----------------------------
            TRUE  ||  TRUE=>TRUE
            TRUE  || FALSE=>TRUE
            FALSE ||  FALSE=>FALSE
            ----------------------
            !TRUE=>FALSE
            !FALSE=>TRUE
            */

            bool a = true, b = false, result;
// AND operator
result = a && b;
Console.WriteLine("AND Operator: " + result);
// OR operator
result = a || b;
Console.WriteLine("OR Operator: " + result);
// NOT operator
result = !a;
Console.WriteLine("NOT Operator: " + result);
Console.ReadLine();
}
}
}
