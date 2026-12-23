using System;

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
