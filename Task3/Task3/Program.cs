string str = "kertenkele";
char unique = ' ';
	
for  (int i = 0; i < str.Length; i++)
{
	unique = str[i];

	for (int j = i + 1; j < str.Length - 1; j++)
	{

		if (str[i] == str[j])
		{
			unique = ' ';
		}
		

	}

	if (unique != ' ')
	{
		Console.WriteLine(unique);
		break;
	}
}




