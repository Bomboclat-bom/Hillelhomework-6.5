using System.Transactions;

int[,] array = new int[4,4]
{
    { 1, 2, 3, 4 },
    { 5, 6, 7, 8 },
    { 9, 10, 11, 12 },
    { 13, 14, 15, 16 }
};
Console.WriteLine("The sum of each diagonal: ");
int holder = 0;
int secondHolder = 0;
for (int i = 0; i < 4; i++)
{   
   holder = holder + array[i, i];     
}
Console.WriteLine("The first diagonal: " + holder);

for (int i = 0; i < 4; i++)
{    
   secondHolder = secondHolder + array[i, 3 - i]; ;
}
Console.WriteLine("The second diagonal: " + secondHolder);