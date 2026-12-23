using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Extension
{
   public static class IntExtension
    {
       public static String ToDRLString(this Int32? myInt)
       {
           if (myInt==null)
               return "0";

           return myInt.ToString();

       }
    }
}
