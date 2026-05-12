using NetLibraryClassesProject;

Employee employee = new Employee("Bobby");
//employee.salary = 50000;
//employee.position = "";

class Saler : Employee
{
    public Saler() : base("Saler") 
    {
        this.name = "Saler";
        //this.age = 25;
        this.position = "Saler";
    }
}
