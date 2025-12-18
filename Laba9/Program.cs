Console.Write("Введите кол-во сотрудников: ");
int employees = Convert.ToInt32(Console.ReadLine());

Employee[] workers = new Employee[employees];

for (int i = 0; i < employees; i++)
{
    Console.Write($"Сотрудник {i+1}. Введите ФИО: ");
    string fio = Console.ReadLine();
    Console.Write("Введите должность: ");
    string post = Console.ReadLine();
    Console.Write("Введите год поступления на работу: ");
    int year = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите зарплату: ");
    int salary = Convert.ToInt32(Console.ReadLine());

    workers[i] = new Employee(fio, post, year, salary);
}


Console.WriteLine("Введите минимальную зарплату для фильтрации: ");
int minSalary = Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < employees; i++)
{
    if (workers[i].salary > minSalary)
    {
        Console.WriteLine($"ФИО: {workers[i].fio}, Должность: {workers[i].post}, Год поступления: {workers[i].year}, Зарплата: {workers[i].salary}");
    }
}

Console.WriteLine("Введите должность для фильтрации: ");
string postFilter = Console.ReadLine();
for (int i = 0; i < employees; i++)
{
    if (workers[i].post == postFilter)
    {
        Console.WriteLine($"ФИО: {workers[i].fio}, Должность: {workers[i].post}, Год поступления: {workers[i].year}, Зарплата: {workers[i].salary}");
    }
}



class Employee
{
    public string fio;
    public string post;
    public int year;
    public int salary;

    public Employee(string fio, string post, int year, int salary)
    {
        this.fio = fio;
        this.post = post;
        this.year = year;
        this.salary = salary;
    }
}