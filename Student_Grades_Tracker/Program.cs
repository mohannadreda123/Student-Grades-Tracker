namespace Backend
{
    public class Person
    {
        internal class Program
        {
            static Dictionary<string, List<double>> grades = new Dictionary<string, List<double>>
            {
                { "Amr", [10, 15, 12, 18, 10] },
                { "Ahmed", [45, 50, 48, 52, 55] },
                { "Khaled", [25, 30, 28, 35, 27] },
                { "Mohamed", [70, 75, 80, 68, 72] },
                { "Mohanad", [85, 90, 92, 88, 95] },
            };
            static double CalcAverage(List<double> grades)
            {
                double sum = 0;
                foreach (var grade in grades) sum += grade;
                return sum / grades.Count;
            }
            static string Level(double avg)
            {
                if (avg >= 0 && avg <= 20) return "Freshman";
                else if (avg > 20 && avg <= 40) return "Sophomore";
                else if (avg > 40 && avg <= 60) return "Junior";
                else return "Senior";
            }
            static void Main(string[] args)
            {
                Console.Write("\t\t\t-------------------- Monthly Student Report 📊 ");
                Console.WriteLine("--------------------\n");
                Console.WriteLine("Student Name\t\tGrades\t\t\t\tAverage\t\tGrade Level");
                foreach (var st in grades)
                {
                    Console.Write($"{st.Key}\t\t\t");
                    for (int i = 0; i < st.Value.Count; i++)
                    {
                        Console.Write($"{st.Value[i]}");
                        if (i < st.Value.Count - 1) Console.Write(" / ");
                    }
                    Console.Write($"\t\t{CalcAverage(st.Value)}\t\t");
                    Console.WriteLine($"{Level(CalcAverage(st.Value))}");
                }
            }
        }
    }
}