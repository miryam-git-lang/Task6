int x = 5;
int y = 6;
string[] symbols = {"+", "-", "/", "*"};
int answer = 0;

Console.WriteLine(x);
Console.WriteLine(y);
string symbol = Console.ReadLine();

switch (symbol)
{
	case "+":
		{
			answer = x + y;
			break;
		}
	case "-":
		{
			answer = x - y;
			break;
		}
	case "/":
		{
			answer = x / y;
			break;
		}
	case "*":
		{
			answer = x * y;
			break;
		}
	default:
		Console.WriteLine("symboli duzgun daxil edin");
		break;
}

Console.WriteLine(answer);

