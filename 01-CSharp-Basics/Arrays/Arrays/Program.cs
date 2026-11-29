//declare array
string[] Students = new string[4];

//intialize the array
bool [] checks = new bool[2] { true, false};

//intialize the array
Students[0] = "Mohamed";
Students[1] = "Ahmed";
Students[2] = "Mohamed Adel";
Students[3] = "Sherif";

//intialize the array
int[] Numbers = new int[4];

for (int i = 0; i < Students.Length; i++)
{
    Numbers[i] = i+2;
}


Console.WriteLine("Students Names: ");
for (int i = 0;i < Students.Length; i++)
{
    Console.Write($" {Students[i]}, ");
}