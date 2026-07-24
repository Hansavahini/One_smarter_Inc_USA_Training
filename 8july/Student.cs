using System;
public class Student
{
    private int rollno;
    private String name;
    private long dob;
    private String branch;
    char gender;
    // float height;
    public Student(int rollno, String name, long dob,String branch,char gender)
    {
        this.rollno=rollno;
        this.name=name;
        this.dob=dob;
        this.branch=branch;
        this.gender=gender;
    }
    public void display()
    {
        Console.WriteLine(rollno+" "+name+" "+dob+" "+gender);
    }

}
