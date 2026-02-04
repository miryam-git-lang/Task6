string text = "salam necesen";
char a = 'a';
int count = 0;

for  (int i = 0; i < text.Length; i++)
{
	if(text[i] == a)
	{
		count++; 
	}
}
Console.WriteLine(count);