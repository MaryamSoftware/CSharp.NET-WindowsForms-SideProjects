// Practicing C# syntax
// comparing C# vs C++


using System;  // include <iostream>
               // the only library I'll need for now
 
using System.Linq; // provides us various methods to use in an array


namespace Practice_C_
    //A namespace is simply a container for classes.
    //You use it to group multiple classes under one name.
    //If you have two classes with the same name that do different things,
    //you can distinguish between them using the namespace.
{
    internal class Program
    {
        static void Main(string[] args)   // main function
                                          // static to call it without an object
        {
            Console.WriteLine("Hello world!");  //cout
                                                //Console.WriteLine by default prints a new line at end

            Console.WriteLine("10 + 20 = " + (10 + 20));  // + instead of <<
            // 10 + 20 = 30   <with out brackets (10 + 20) it prints>  10 + 20 = 1020

            Console.Write("Hi! ");
            Console.Write("How are you?");
            // Console.Write does NOT print a new line at end

            Console.WriteLine(); // shortcut: cw + tap

            // formatted string (printf)
            Console.WriteLine("Answer: {0} + {1} = {2}", 10, 20, (10 + 20));
            // Answer: 10 + 20 = 30

            // escape characters
            Console.Write("A \bB"); // AB , delete the previous character
            Console.Write("\a"); // Alert
            Console.Write("\\"); // \
            Console.WriteLine("\t"); // tap
            Console.Write("  \'  \"  "); // prints single & double quotation
            Console.Write("\n"); // new line

            // Formatted string without using escape sequences
            {
                string RecieverName = "Ali", SenderName = "Mohammed";
                DateTime TodayDate = DateTime.Now;
                DateTime MeetingDate = TodayDate.AddDays(3);

                string message =
$@"Dear {RecieverName},
From today, date: {TodayDate:D}, time: {TodayDate:t}.
The meeting will be after 3 days at the same time.
On {MeetingDate:d}, At {MeetingDate:t}.

                          Best regards, {SenderName}.";

                Console.WriteLine(message);

                /*
                 * Dear Ali,
                   From today, date: Wednesday, July 30, 2025, time: 1:00 PM.
                   The meeting will be after 3 days at the same time.
                   On 2025-08-02, At 1:00 PM.

                                         Best regards, Mohammed.
                */

            }

            // raw string
            {
                // at least 3 double quotation marks, or 4 or 5
                // available in version 11, currently using version 7.3
                string message2 = """"
                
                Dear Dr. Mohammed,
                The next meeting will be after 3 days at 12pm.

                Best regards.

                """";

                Console.WriteLine(message2);

                /* 
                   Dear Dr. Mohammed,
                   The next meeting will be after 3 days at 12pm.

                   Best regards.
                */
            }

            // Single line comment
            /* multiple line comment */

                // variables in C# & C++ are same
                // byte, short, int, long, float, double, bool, string, char
                // ushort = Unsigned short
                // ushort, uint, ulong
                // sbyte = signed byte
                // decimal == long double
                // DateTime
                double a = 25.25D;
            uint b = 12u;
            long c = 1213l;
            ulong d = 123ul;
            float e = 1.3f;
            decimal f = 1.3m;
            DateTime time = DateTime.Now;

            // data type system name
            // Byte = byte
            // Int16 = short
            // Int32 = int
            // Int64 = long
            // UInt16 = ushort
            // UInt32 = uint
            // UInt64 = ulong

            Console.WriteLine($"byte  : {Byte.MinValue} ->  {Byte.MaxValue}");
            Console.WriteLine($"short : {Int16.MinValue} -> {Int16.MaxValue}");
            Console.WriteLine($"int   : {Int32.MinValue} -> {Int32.MaxValue}");
            Console.WriteLine($"long  : {Int64.MinValue} -> {Int64.MaxValue}\n");

            Console.WriteLine($"sbyte  : {SByte.MinValue} ->  {SByte.MaxValue}");
            Console.WriteLine($"ushort : {UInt16.MinValue} -> {UInt16.MaxValue}");
            Console.WriteLine($"uint   : {UInt32.MinValue} -> {UInt32.MaxValue}");
            Console.WriteLine($"ulong  : {UInt64.MinValue} -> {UInt64.MaxValue}");


            // Naming variables
            // letters, digits, underscore(_), @ symbol
            // name can start with letter, underscore or @ symbol
            // C# is case sensitive

            var g = 10;  // auto
            //g = "aaa";  compilation error, can't change var data type

            dynamic h = 20;
            h = "aaa";  // dynamic you can change its datatype
            h = 1u;    // unsigned integer
            h = 2.5f;  // float
            h = 3.5d;  // double
            h = 4l;    // long int
            h = 5ul;   // unsigned long
            h = 6.5m;  // decimal

            int i = 1_000_000;

            int hex = 0x2F; //hexadecimal starts with 0x
            int binary = 0b_0010_1111; // binary starts with 0b

            Console.ReadKey();     // system("pause > 0");


            // how to take input
            Console.Write("Enter your name: ");
            string Name = Console.ReadLine();
            // ReadLine() takes any input as a string

            // how to take any other data type input use Convert class
            Console.Write("Enter a number: ");
            int IntNumber = Convert.ToInt32(Console.ReadLine());


            // int j = null;    error X
            int? j = null;

            j = j ?? 1;  // ?? check if j is null then save 1 to j

            string k = j?.ToString();
            // to use a null variable use it with '?'
            // or there will be an error
            // '?' checks if j is not a null then change it to a string

            // or
            k = j != null ? j.ToString() : null;


            int x = 1, y = 2, z = 3;
            Console.WriteLine($"numbers = {x}, {y}, {z}.");

            // && = and , || = or , ^ = xor     same as C++
            // > , < , == , <= , >=    same as C++

            // array in 3 ways (Reference type)
            int[] arr = { 0, 1, 2, 3, 4 };

            int[] arr2 = new int[5];
            arr2[0] = 0;
            arr2[1] = 1;
            arr2[2] = 2;
            arr2[3] = 3;
            arr2[4] = 4;

            int[] arr3 = new int[] { 0, 1, 2, 3, 4, };

            // string & array are Reference data type
            // int, double, char & bool are Value data type

            // 2 dimensional array
            // is an array has elements of arrays (array inside array)
            // int[,] 2arr = { {0, 1, 2}, {3, 4, 5} };
            
            // int[0, 0];  // 0
            // int[0, 1];  // 1
            // int[1, 2];  // 5

            // int part1 = arr[..2];  //0, 1
            // int part2 = arr[2..];  // 2, 3, 4
            // int part3 = arr[2..4]; // 2, 3

            // math library
            Math.Pow(2, 3); // 2*2*2 = 8

            // Block statement
            {
                Console.Write("Hi!");
                Console.WriteLine("Hello!");
                // it's useful to use it in interactive mode
                // i use it, i like it!!
            }

            // switch statement
            int L = 2;

            switch (L)
            {
                case 0:
                    break;
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    break;
                default:
                    break;
            }

            switch (L)
            {
                // you can group some cases

                // Odd numbers
                case 0:
                case 1:
                case 3:
                case 5:
                    Console.WriteLine("Odd");
                    break;

                // even numbers
                case 2:
                case 4:
                case 6:
                    Console.WriteLine("Even");
                    break;
            }

            object o = 3;
            switch (o)
            {
                // checking what the datatype of 'o' 

                case int m:
                    Console.WriteLine($"{m} is an integer.");
                    break;
                case string m:
                    Console.WriteLine($"{m} is a string.");
                    break;
                case bool m:
                    Console.WriteLine($"{m} is an boolean.");
                    break;
            }

            bool n = true;
            switch (n)
            {
                case true:
                    break;
                case false:
                    break;

                //or 
                case bool p when p == true:
                    break;
                case bool p when p == false:
                    break;
            }

            int cardNo = 13;
            string cardName = cardNo switch
            {
                // this feature in version 8

                // لعبة الباصره او البطه او الكوتشينه
                1 => "Ace",
                13 => "King",
                12 => "Queen",
                10 => "Jack",
                _ => cardNo.ToString() // rest of numbers
            };
            Console.WriteLine(cardName);

            // for loop, while & do while are same as C++

            // Fibonacci [0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
            for (int q = 0, prev = 0, current = 1; q < 10; q++)
            {
                Console.Write($"{prev}, ");
                int temp = prev + current;
                prev = current;
                current = temp;
            }

            // for each
            foreach (char r in "Programmer")
            {
                Console.WriteLine(r);
            }

            // jump statements = [ break, continue, goto, return]

            // goto
            int s = 0;
        start:
            if (s < 5)
            {
                Console.Write(s + ", ");  // 0, 1, 2, 3, 4
                s++;
                goto start;  //will go to start above if statement
                // same as while loop
            }

            // Casting

            short Short; int Int; float Float; double Double;

            // small sized type -> bigger sized type (implicitly == by compiler)
            Short = 100;
            Int = Short;

            Float = 2.5f;
            Double = Float;

            Double = Int;    // int -> double

            // big sized type -> smaller sized type (explicitly == by programmer)
            //Float = Double;  // error
            //Short = Int;     // error

            Float = (float)Double;   // use casting instead
            Short = (short)Int;

            Int = (int)Double;

            // Boxing & Unboxing
            // Boxing : Value datatype -> Reference datatype
            // Unboxing : Reference datatype -> Value datatype
            object Reference = "";
            int Value = 0;

            Reference = Value;  // boxing (implicitly)

            //Value = Reference;  // unboxing (explicitly) error
            Value = (int)Reference;

            // String to number  (explicitly)
            string String = "10";
            //Int = String;   // error
            Int = int.Parse(String); // use type.Parse() : int.Parse(), double.Parse()... 
            // !! in using type.Parse() if a string has any character
            // or longer number of digits there'll be RunTime error
            // so use type.TryParse() to firstly check if casting might be possible
            int.TryParse(String, out Int);   // TryParse() returns a boolean
            Console.WriteLine(Int);  // 10

            // Convert class
            Short = Convert.ToInt16(String);
            Int = Convert.ToInt32(Double);

            // BitConverter (decimal number -> binary)
            short num = 10;
            var bytes = BitConverter.GetBytes(num); // array of binary digits

            foreach (var item in bytes)
            {
                var Binary = Convert.ToString(item, 2);  // base 2
                Console.WriteLine(Binary);
            }

            // character -> Ascii -> binary -> hexadecimal
            string name = "Maryam";
            char[] letters = name.ToCharArray();
            string[] hexadecimal = new string[name.Length];
            short counter = 0;

            foreach (var item in letters)
            {
                short ascii = Convert.ToInt16(item);
                Console.Write($"\'{item}\' -> ");
                Console.Write($"ASCII: {ascii} -> ");
                Console.Write($"Binary: {Convert.ToString(ascii, 2).PadLeft(8, '0')} -> ");
                Console.Write($"Hexadecimal: {hexadecimal[counter] = Convert.ToString(ascii, 16)} or {ascii:x} \n");
                counter++;
                /*
                    Output:

                    'M' -> ASCII: 77 -> Binary: 01001101 -> Hexadecimal: 4d or 4d 
                    'a' -> ASCII: 97 -> Binary: 01100001 -> Hexadecimal: 61 or 61 
                    'r' -> ASCII: 114 -> Binary: 01110010 -> Hexadecimal: 72 or 72 
                    'y' -> ASCII: 121 -> Binary: 01111001 -> Hexadecimal: 79 or 79 
                    'a' -> ASCII: 97 -> Binary: 01100001 -> Hexadecimal: 61 or 61 
                    'm' -> ASCII: 109 -> Binary: 01101101 -> Hexadecimal: 6d or 6d 
                */
            }

            //hexadecimal -> decimal number -> character
            foreach (var item in hexadecimal)
            {
                Console.Write((char)Convert.ToInt32(item, 16));  // converts from base 16 to base 10

                // ToInt32 converts from base x
                // ToString converts to base x
            }


            // Class vs Struct

            //                                 |  Class     Struct  |
            // User defined type               |    ✔    |    ✔    |
            // Constructor                     |    ✔️    |    ✔    |
            // Destructor (Finalizer)          |    ✔️    |    ✖️    |
            // Parameterless constructor       |    ✔️    |    ✖    |
            // Support fields?                 |    ✔️    |    ✔    |
            // Field initializer               |    ✔️    |    ✖️    |
            // Support properties              |    ✔️    |    ✔    |
            // Support methods                 |    ✔️    |    ✔    |
            // Support events?                 |    ✔️    |    ✔    |
            // Indexers ?                      |    ✔️    |    ✔    |
            // Operator overloading            |    ✔️    |    ✔    |
            // Support inheritance             |    ✔️    |    ✖️    |
            // Implicitly inherit object class |    ✔️    |    ✔️    |
            // Value semantic (Value type)     |    ✖️    |    ✔️    |
            // new() is mandatory              |    ✔️    |    ✖️    |
            // mutable (values can be change)  |    ✔️    |    ✖️    |
            // Readonly                        |    ✖️    |    ✔️    |


            // every value data type (int, float,...) are of a struct
            // and reference data type (string, array,...) are of a class


            //enum
            Console.WriteLine(Month.Jan);      // Jan
            Console.WriteLine((int)Month.Jan); // 1

            foreach (var item in Enum.GetNames(typeof(Month)))
                Console.Write($"{item} = {(int)Enum.Parse(typeof(Month), item)}, ");


            // null

            //value type
            Int = default;     // 0
            Double = default;  // 0
            char A = default;  //   = 0 in ASCII

            // reference type
            String = default;  // null

            // any data type its originals of a struct is value type
            // any data type its originals of a class is reference type
            // How to check?
            // point on the data type then, right mouse click + go to definition

            // using "Nullable class" to make value data type assign a null
            Nullable<int> number = default;  // null

            // or using ? operator
            int? IntNumber = default; // null

            if (IntNumber != null)
                Console.Write(IntNumber);
            else
                Console.Write("Not available!!");

            // ASCII table
            {
                Console.WriteLine("| Decimal |  Binary  |   Hex   |   Cha   |");   // spaces = |9|10|9|9|
                Console.WriteLine("------------------------------------------");
                for (byte ch = 0; ch < 255; ++ch)
                {
                    char ch2 = (char)ch;
                    string deci = ch.ToString().PadLeft(3, '0');
                    string hexa = ch.ToString("X").PadLeft(2, ' ');
                    string bina = Convert.ToString(ch, 2).PadLeft(8, '0');

                    Console.WriteLine($"|   {deci}   | {bina} |   {hexa}    |    {ch2}    |");
                }
                Console.WriteLine("------------------------------------------");

            }



            Console.ReadKey();

        }

        // enums

        // simple enum
        enum Month
        {
            Jan = 1,
            Fep,
            Mar,
            Apr = 10,
            May,
            Jun,
            Jul,
            Aug,
            Sep,
            Oct,
            Nov,
            Dec

            // by default they assigned by integer numbers starting from 0
            //  Jan = 0, Fep = 1,...

            // but if one is assign manually? for example Apr = 10
            // then automatically the rest'll be like this May = 11, Jun = 12, Jul = 13,...

            // by default enum is integer 
            // but if I need to change that I can say:
            //         enum Month : short {}    or   enum Month : char {}

        }

        // Flag enum
        [Flags]
        enum Day
        { 
            // assigning using binary representation
            None    = 0b_0000_0000,  // 0
            Sat     = 0b_0000_0001,  // 1
            Sun     = 0b_0000_0010,  // 2
            Mon     = 0b_0000_0100,  // 4
            Tue     = 0b_0000_1000,  // 8
            Wed     = 0b_0001_0000,  // 16
            Thu     = 0b_0010_0000,  // 32
            Fri     = 0b_0100_0000,  // 64
            WeekDay = Sun | Mon | Tue | Wed | Thu, // 0b_0011_1110
            WeekEnd = Sat | Fri,     // 0b_0100_0001
        }


    }
}
