// looping
// 1 - for loop
// 2- while loop
// 3- do while loop
// 4- Foreach

 
/*
int i;
for (i = 0; i < 10; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine($"{i} Even");


    }
    else
    {
        Console.WriteLine($"{i} Odd");
    }
    
}
*/

//*****************************************************
/*
int sum_odd = 0;
int sum_even = 0;
int m = 50;
for (int i = 1; i < m; i++)
{
    if (i % 2 == 0)
    {
        sum_even += i;
        Console.WriteLine(i);
    }
    else
    {
        sum_odd += i;
        Console.WriteLine($"{i}odd");

    }

}

Console.WriteLine($" Odd {sum_odd}");
Console.WriteLine($" Even {sum_even}");
*/
/*
for (int i = 6; i > 0; i--)
{
    for (int j = 0; j < i; j++)
    {

        Console.Write("*");
    }
    Console.WriteLine();

}
*/
/*


int num_1 = 0;
int num_2 = 0;
int result = num_1 * num_2;

for ( num_1 = 0; num_1 <= 10; num_1++) 
{ 
    for ( num_2 = 0; num_2 <= 10; num_2++)
    {

        Console.WriteLine($"{num_1} * {num_2} = {num_1*num_2}");
    }
    Console.WriteLine("**********************");
}
//*******************************************************************************


*/

// 2- while loop
Console.WriteLine(" Enter the number :");
int number = Convert.ToInt32(Console.ReadLine());

while (number <= -1)
{
    Console.WriteLine("enter psitvvve number ");
    number = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("this is positive number");
/*



string password = "admin";
Console.WriteLine("enter the password ");
string passInput = Console.ReadLine();

while (passInput != password)
{
    Console.WriteLine("enter psitv number ");
    passInput = Console.ReadLine();

}
*/

//*****************************************************

/*
int input = 0;
Console.WriteLine("please enter new number ");
input = Convert.ToInt32(Console.ReadLine());


while (input != 0 )
{
    if (input != 0)
    {
        if (input % 2 == 0)
        {
            Console.WriteLine("even Number");

        }
        else
        {
            Console.WriteLine("odd number ");

        }
        Console.WriteLine("please enter new number ");
        input = Convert.ToInt32(Console.ReadLine());
    }

}

*/
/*

int input = 0;
do
{
    Console.WriteLine("please enter new number ");
    input = Convert.ToInt32(Console.ReadLine());
    if (input != 0)
    {
        if (input % 2 == 0)
        {
            Console.WriteLine("even Number");

        }
        else
        {
            Console.WriteLine("odd number ");

        }

    }
}
while (input != 0);
Console.WriteLine("exist loop");

*/
