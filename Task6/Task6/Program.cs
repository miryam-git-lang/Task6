string text = "hi how are you";
string newText = "";
char space = ' ';

for(int i = 0;  i < text.Length; i++)
{
	if (text[i] != space)
	{
		newText += text[i];
	}
}
Console.WriteLine(newText);