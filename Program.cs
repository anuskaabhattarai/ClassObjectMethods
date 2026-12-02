namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // ---------------------------------
            // TASK 1: Class, Object & Fields
            // ---------------------------------
            Student student1 = new Student();

            student1.Name = "Amina";
            student1.Age = 20;
            student1.Course = "Computing";

            Student student2 = new Student();

            student2.Name = "Ravi";
            student2.Age = 21;
            student2.Course = "Business";

            Student.StudentCount = 2;

            Console.WriteLine("===== TASK 1 =====");

            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");

            Console.WriteLine();


        }
    }}