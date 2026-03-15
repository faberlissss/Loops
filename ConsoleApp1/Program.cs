//1.Обчислення середнього заробітку: Напишіть програму, яка запитує користувача про зарплату кожного працівника за місяць.
//Після отримання всіх значень програма має обчислити та вивести середній заробіток.

Console.WriteLine($"Enter the number of employees: ");
string? employee = Console.ReadLine();
int.TryParse(employee, out int employeeCount);
int sum = 0;
int averageSalary = 0;
for (int i = 0; i < employeeCount ; i++)
{
    Console.WriteLine($"Enter the employee's salary: ");
    string? employeeSalary = Console.ReadLine();
    int.TryParse(employeeSalary, out int employeeSalaryCount);
    sum = sum + employeeSalaryCount;
    
}
averageSalary = sum / employeeCount;
Console.WriteLine($"Result: {averageSalary}");



//2.Побудова графіку зірочками: Напишіть програму, яка будує графік за допомогою зірочок. Користувач повинен ввести
//кількість рядків графіка. Кожен рядок графіка має містити відповідну кількість зірочок.

Console.WriteLine("Enter the number of rows: ");
string? row = Console.ReadLine();
int.TryParse(row, out int rowCount);

for (int i = 0; i <= rowCount; i++)
{
    for (int a = 0; a < i; a++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

//3.Генерація простих чисел: Напишіть програму, яка генерує прості числа від 1 до заданого користувачем числа.
//Просте число - це число, яке ділиться лише на 1 і на себе.

Console.Write("Enter the number: ");
string? numberUser = Console.ReadLine();
int.TryParse(numberUser, out int numberUserInt);

for (int i = 2; i <= numberUserInt; i++)
{
    bool check = true;
    
    for (int a = 2; a < i; a++)
    {
       if (i % a == 0)
       {
           check = false;
           break; 
       }
    }

    if (check == true) 
    { 
        Console.WriteLine(i);
    }
}

//4.Генерація фібоначчівської послідовності: Напишіть програму, яка генерує перші N чисел Фібоначчі.
//Послідовність Фібоначчі починається з 0 і 1, а кожне наступне число є сумою двох попередніх чисел у послідовності.

Console.WriteLine("Enter the number: ");
string? numberN = Console.ReadLine();
int.TryParse(numberN, out int numberNInt);

int num1 = 0;
int num2 = 1;
Console.WriteLine(num1);
Console.WriteLine(num2);

for (int i = 2; i < numberNInt; i++)
{
   int res = num1 + num2;
   num1 = num2;
   num2 = res;
   Console.WriteLine(res);
   
}

//5.Калькулятор оплати праці за годину: Напишіть програму, яка запитує в користувача кількість годин, працюваних за день,
//та розмір годинної ставки. Після введення значень програма має обчислити та вивести оплату за день

Console.WriteLine("Enter the number of work hours per day: ");
string? workHours = Console.ReadLine();
int.TryParse(workHours, out int workHoursInt);

Console.WriteLine("Enter hourly rate amount: ");
string? hourlyRate = Console.ReadLine();
int.TryParse(hourlyRate, out int hourlyRateInt);

Console.WriteLine($"Result: {workHoursInt *  hourlyRateInt}");

//6.Генерація таблиці множення для конкретного числа: Напишіть програму, яка запитує в користувача число, а потім генерує
//таблицю множення для цього числа від 1 до 10.

Console.WriteLine("Enter the number: ");
string? number = Console.ReadLine();
int.TryParse(number, out int numberInt);

for (int i = 1; i <= 10; i++)
{ 
    Console.WriteLine($"{i} * {numberInt} = {i * numberInt}"); 
}
    
//7.Перевірка на простоту: Напишіть програму, яка перевіряє, чи є задане користувачем число простим.
//Число вважається простим, якщо воно ділиться лише на 1 і на себе.

Console.WriteLine("Enter your number: ");
string? numberPrime = Console.ReadLine();
int.TryParse(numberPrime, out int numberPrimeInt);
if (numberPrimeInt > 1)
{
    bool isTrue = true;

    for (int i = 2; i < numberPrimeInt; i++)
    {
        if (numberPrimeInt % i == 0)
        {
            isTrue = false;
        }
    }
    
    if (isTrue == true)
    {
        Console.WriteLine($"{numberPrimeInt} is prime");
    }
    else
    {
        Console.WriteLine($"{numberPrimeInt} is not prime");
    }
}



    






