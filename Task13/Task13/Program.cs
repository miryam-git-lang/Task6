string study = Console.ReadLine();
string hours = "";

switch(study)
{
	case "programming":
		{
			hours += "400 hours";
        
			break;
		}
	case "design":
		{
			hours += "250 hours";

			break;
		}
	case "system":
		{
			hours += "200 hours";

			break;
		}
		default:
		Console.WriteLine("tehsil novu yanlisdir");
		break;
}

Console.WriteLine(hours);