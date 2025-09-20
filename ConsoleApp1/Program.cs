#region Readnumber
//Console.WriteLine("please enter your number");
//Console.Write("number:");
//int.TryParse(Console.ReadLine(), out int number);
//Console.WriteLine("===================");
//Console.WriteLine("number is :"+number);
#endregion

#region Convert
//string text = "123abc";
//int number = Convert.ToInt32(text);
//Console.WriteLine(number);  // throws a FormatException because the string isn’t a valid integer

#endregion

#region arithmetic

//double a = 0.1;
//double b = 0.2;
//double result = a + b;
//Console.WriteLine("0.1 + 0.2 = " + result);  // Floating-point numbers use binary representation,
//                                             // so 0.1 + 0.2 prints 0.30000000000000004 instead of  0.3
// because of precision limitations.

#endregion

#region subsrting

//string text = "Hello World";
//string sub = text.Substring(6, 5); // start at index 6, length 5
//Console.WriteLine(sub);

#endregion

#region valuetype

//int x = 10;
//int y = x;   
//y = 20;      
//Console.WriteLine($"x = {x}, y = {y}");
#endregion

#region referencetype

//using ConsoleApp1;

//class Program
//{
//    static void Main()
//    {
//        Person p1 = new Person { Name = "Alice" };
//        Person p2 = p1;         
//        p2.Name = "Bob";         
//        Console.WriteLine($"p1.Name = {p1.Name}, p2.Name = {p2.Name}");
//    }
//}
#endregion

#region stringvariable

//string firstName = "Hello";
//string lastName = "World";
//string fullText = firstName + " " + lastName;
//Console.WriteLine(fullText);
#endregion

#region simpleinterest
//Console.WriteLine("please enter your principal");
//double.TryParse(Console.ReadLine(), out double principal);

//Console.WriteLine("please enter your rate");
//double.TryParse(Console.ReadLine(), out double rate);

//Console.WriteLine("please enter your time");
//double.TryParse(Console.ReadLine(), out double time);

//double interest = (principal * rate * time) / 100;
//Console.WriteLine($"simple interest= {interest}");
#endregion

#region Bmi
//Console.WriteLine("please enter your weight (kg):");
//double.TryParse(Console.ReadLine(), out double weight);

//Console.WriteLine("please enter your height (m):");
//double.TryParse(Console.ReadLine(), out double height);

//double bmi= weight/(height*height);
//Console.WriteLine($"your bmi={bmi}");

#endregion

#region ternaryoperator
//Console.WriteLine("please enter temperature:");
//double.TryParse(Console.ReadLine(), out double temp);
//string status = (temp<10) ? "too cold" : (temp > 30) ? "too hot" : "just good";
//Console.WriteLine(status);
#endregion

#region Date
//Console.WriteLine("please enter your day:");
//int.TryParse(Console.ReadLine(), out int day);

//Console.WriteLine("please enter your month");
//int.TryParse(Console.ReadLine(), out int month);

//Console.WriteLine("please enter your year");
//int.TryParse(Console.ReadLine(), out int year);

//DateTime date=new DateTime(year, month, day);

//Console.WriteLine($"Today's date:{day},{month},{year}");
//Console.WriteLine($"Today's date:{date:dd/MM/yyyy}");
//Console.WriteLine($"Today's date:{date:dd-MM-yyyy}");

#endregion

//EX.12.  Output:c  the event is on 06/14/2024.

//EX.13.  Output:f  A value 1 will be assigned to d.   (30<20)=f , !f=t and convert.int(t)=1

//EX.14.  Output:d  6  1 .     13/2=6 because both are intgers and 13%2=1

//EX.15.  Output:d  7  7 .     part1 num+z=2+5=7    part2 z=6+1=7







