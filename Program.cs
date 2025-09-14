using System.Text;

Console.WriteLine("Welcome to password Generator");
Console.WriteLine("Please enter how long will be the password");
int plength = Convert.ToInt32(Console.ReadLine());
Random rand = new Random();
char[] lowerletter = new char[26];
char[] upperLetter = new char[26];
char[] numbers = new char[10];
for (int i = 0; i < lowerletter.Length; i++)
{
    lowerletter[i] = (char)(97 + i); //add from ascii number.
}
for (int i = 0; i < upperLetter.Length; i++)
{
    upperLetter[i] = (char)(65 + i);
}
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = (char)(48 + i);
}
StringBuilder password = new StringBuilder();
for(int i = 0; i < plength;i++)
{
    int group = rand.Next(0, 3); // 0= lower, 1=upper, 2= digits
    char selected = ' ';
    if(group == 0)
    {
        rand.Next(lowerletter.Length);
        selected = lowerletter[i];
    }
    else if(group == 1)
    {
        rand.Next(upperLetter.Length);
        selected = upperLetter[i];
    }
    else
    {
        rand.Next(numbers.Length);
        selected = numbers[i];
    }
    password.Append(selected);
    Console.WriteLine("Generated Password: " + password.ToString());
}



