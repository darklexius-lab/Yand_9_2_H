

string path = "input.txt";

Dictionary<string, int> people = new Dictionary<string, int>();



string[] buffer = new string[4];

using (System.IO.StreamReader reader = new System.IO.StreamReader(path))

{

    while (!reader.EndOfStream) // Проверка конца файла
    {
        buffer = reader.ReadLine().Split(' ');

        switch (buffer[0])
        {
            case "DEPOSIT":
                {
                    if (!people.ContainsKey(buffer[1]))
                    {
                        people.Add(buffer[1], 0);
                    }
                    people[buffer[1]]+=int.Parse(buffer[2]);


                    break;
                }
            case "TRANSFER":
                {
                    if (!people.ContainsKey(buffer[1]))
                    {
                        people.Add(buffer[1], 0);
                    }
                    if (!people.ContainsKey(buffer[2]))
                    {
                        people.Add(buffer[2], 0);
                    }
                    people[buffer[1]] -= int.Parse(buffer[3]);
                    people[buffer[2]] += int.Parse(buffer[3]); 
                    
                    break;
                }
            case "WITHDRAW":
                {
                    if (!people.ContainsKey(buffer[1]))
                    {
                        people.Add(buffer[1], 0);
                    }
                    people[buffer[1]] -= int.Parse(buffer[2]);
                    break;
                }
            case "INCOME":
                {
                    foreach (var (key, val) in people)
                    {
                        int income = int.Parse(buffer[1]);
                        if (people[key] > 0)
                        {
                            people[key] += people[key] * income / 100;
                        }
                    }
                    break;
                }
            case "BALANCE":
                {
                    if (!people.ContainsKey(buffer[1]))
                    {
                        Console.WriteLine("ERROR");
                    }
                    else
                    {
                        Console.WriteLine(people[buffer[1]]);
                    }
                    break;
                }
            default:
                {

                    break;
                }


        }



    }



}