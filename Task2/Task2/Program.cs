int[] arr = { 7, 12, 2, 88 };
int min = arr[0];

for (int i = 0; i < arr.Length; i++)
{
	if (arr[i] < min)
	{
		
		min = arr[i];
		
	}
	
}

int[] newArr = new int[arr.Length - 1];
int j = 0;

for (int i = 0; i < arr.Length; i++)
{
	if (arr[i] != min)
	{
		newArr[j] = arr[i];
		Console.WriteLine(newArr[j]);
		j++;
	}

	
}
