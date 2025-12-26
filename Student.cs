namespace CsharpLesson14Home;

public class Student:Person
{
    private const int MAX_COURSES = 30;

    private int numCourses = 0;
    private string[] courses = new string[MAX_COURSES];
    private int[] grades = new int[MAX_COURSES];

    public Student(string name, string address)
        : base(name, address)
    {
    }

    public void AddCourseGrade(string course, int grade)
    {
        if (numCourses < MAX_COURSES)
        {
            courses[numCourses] = course;
            grades[numCourses] = grade;
            numCourses++;
        }
    }

    public void PrintGrades()
    {
        for (int i = 0; i < numCourses; i++)
        {
            Console.WriteLine(courses[i] + ": " + grades[i]);
        }
    }

    public double GetAverageGrade()
    {
        int sum = 0;
        for (int i = 0; i < numCourses; i++)
        {
            sum += grades[i];
        }

        return numCourses == 0 ? 0 : (double)sum / numCourses;
    }

    public override string ToString()
    {
        return "Student: " + base.ToString();
    }
}