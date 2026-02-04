int [] arr = { 5, 4, 6 };
int fact = 1;
int save = 0;

for (int i = 0; i <= arr.Length; i++)
{

	for (int j = 0; j < arr[i]; j++)
	{
		save = arr[i] - j;
		fact *= save;
	}

Console.WriteLine(fact);
	fact = 1;

}
