using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace ConsoleApp1
{

      internal class Factorial
        {
            public long CalculateFactorial(int a)
            {
                long res = 1;

            if (a == 0)
                {
                    return 1;
                }

                for (int i = 1; i <= a; i++)
                {
                    res *= i;
                }

                return res;
            }
    }
    
}

