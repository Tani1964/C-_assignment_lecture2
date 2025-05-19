namespace ConsoleApp2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose a program to run: EvenNumberPrinter or GradeChecker");
        string? programType = Console.ReadLine();
        runProgram(programType ?? string.Empty);
    }

    static void runProgram(string programType){
        switch (programType)
        {
            case "EvenNumberPrinter":
                EvenNumberPrinter();
                break;
            case "GradeChecker":
                GradeChecker();
                break;
            default:
                Console.WriteLine("Invalid program type.\n Choose between EvenNumberPrinter or GradeChecker");
                break;
        }
    }

    static void EvenNumberPrinter(){
        int rangeStart = 0;
        int rangeEnd = 100;
        Console.WriteLine("Even numbers between " + rangeStart + " and " + rangeEnd + ":");
        Console.WriteLine(string.Join(", ", GetEvenNumbers(rangeStart, rangeEnd)));

    }

    static int[] GetEvenNumbers(int start, int end)
    {
        List<int> evenNumbers = new List<int>();

        for (int i = start; i <= end; i++)
        {
            if (IsEven(i))
            {
                evenNumbers.Add(i);
            }
        }

        return evenNumbers.ToArray();
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }



    static void GradeChecker(){
        Console.WriteLine("Your grade is: " + CheckGrade(GetGrade()));
    }

    static int GetGrade()
    {
        Console.Write("Enter your grade: ");
        return Convert.ToInt32(Console.ReadLine());
    }

    static string CheckGrade(int grade)
    {
        return grade >= 70 ? "A" : grade >= 60 ? "B" : grade >= 55 ? "C" : grade >= 41 ? "D" : grade <= 40 ? "F, You are an idiot..." : "Invalid grade";
    }
}
