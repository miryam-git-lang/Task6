string str = "cbslaabfobeab";
char A = 'a';
int count = 0;
foreach (var item in str)
{

	if (item == A)
	{
		count ++;
	}

}
Console.WriteLine("a herfi " + count + " denedir");