namespace NetLibraryClassesProject
{
    public class Employee
    {
        private int id;
        private protected string lastName;
        protected string name;
        internal decimal salary;
        protected internal string position;


        public Employee(string name) 
        { 
            this.name = name;
        }

        public string GetName() { return name; }
    }

    public class Manager : Employee
    {
        int age;
        public Manager(int age) : base("Manager")
        {
            this.name = "Manager";
            this.age = age;
        }
    }

    public class Company
    {
        Employee boss;
        public Company()
        {
            boss = new Employee("Boss");
            boss.salary = 1000000;
            boss.position = "Boss";
        }
    }

    internal class Person
    {

    }
}
