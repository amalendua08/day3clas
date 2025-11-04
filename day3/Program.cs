using System;
namespace day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter your First name:");
            string Firstname = Console.ReadLine();
            Console.Write("enter your Last name:");
            string Lastname = Console.ReadLine();
            Console.Write("Enter your favourite qoute:");
            string qoute = Console.ReadLine();
            string fullname= (Firstname + " " + Lastname).ToUpper();
            Console.WriteLine("First 3 letters of first name:" + Firstname.Substring(0, 3));
            Console.WriteLine("last 3 letters of last name:" + Lastname.Substring(Lastname.Length - 3));
            bool containqoute = qoute.ToLower().Contains("life");
            Console.WriteLine("contains the word:" + containqoute);
            string trimmed = qoute.Trim();
            Console.WriteLine("Trimmed qoute:" + trimmed);
            string hypen=trimmed.Replace(" ", "-");

            Console.WriteLine(" \"" + hypen + "\"");



        }
    }
}

