using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Extension
{
   public static class IntExtension
    {
       public static string ToDRLString(this int? myInt)
       {
           if (myInt == null)
               return "0";

           return myInt.ToString()!;

       }
    }
}
