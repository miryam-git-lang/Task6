string text = "hakebvebeqpe";
char symbol = ' ';
int count  = 0;
int max = 0;

for (int i = 0; i < text.Length - 1; i++)
{
	for (int j = 0;	j < text.Length; j++)
	{
		if (text[j] == text[i + 1])
		{
			count++;

			if (count > max)
			{
			   max = count;
			   symbol = text[j];
			}
			
		}
	}

	count = 0;
}

Console.WriteLine(symbol + " " + max);