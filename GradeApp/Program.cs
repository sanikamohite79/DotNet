using System;
using System.Collections.Generic;

namespace GradeApp;

public class Program
{
    public static void Main()
    {
        // Create a list of students
        List<Student> students = new List<Student>();

        // Add students
        students.Add(new Student(1, "Roshan", 89));
        students.Add(new Student(2, "Sarthak", 90));
        students.Add(new Student(3, "Naina", 68));

        // Display student details
        Console.WriteLine("Student Details");
        Console.WriteLine("----------------");

        foreach (Student s in students)
        {
            s.Show();
        }

        // Calculate total marks
        int total = 0;

        foreach (Student student in students)
        {
            total = total + student.Average();
        }

        // Calculate average
        int average = total / students.Count;

        Console.WriteLine("----------------");
        Console.WriteLine("Total Marks: " + total);
        Console.WriteLine("Average Marks: " + average);
    }
}