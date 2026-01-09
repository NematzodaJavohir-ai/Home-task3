//Hometask-1
/*
void Print(int a)
{
    if (a == 0)
        return;

    Print(a- 1);
    Console.Write(a + " ");
}

Print(10);
*/
//Hometask-2
/*
void Print(int a)
{
    if (a == 0)
        return;
    Console.Write(a + " ");
    Print(a - 1);

}

Print(10);
*/
//hometask-3
/*
int Digitsum(int a)
{
    if (a == 0)
    {
        return 0;
    }
    else
    {
        return a+Digitsum(a-1);
    }

}
int sum=Digitsum(10);
Console.Write(sum);
*/
//Hometask 4
/*
void Digitsum(int a)
{
    if (a == 0)
    {
        return;
    }
    else
    {
        Digitsum(a / 10);
        Console.Write((a % 10) + " ");
    }

}
int a = Convert.ToInt32(Console.ReadLine());
Digitsum(a);
*/
//Home task-5
/*
int Digitsum(int a)
{
    if (a == 0)
        return 0;

    int cnt = Digitsum(a / 10);
    Console.Write((a % 10) + " ");
    return cnt + 1;
}

int a = Convert.ToInt32(Console.ReadLine());
int b = Digitsum(a);

Console.WriteLine();
Console.WriteLine(b);
*/







