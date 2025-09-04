// List<string> names = [];
// List<int> score = [];

// string lol = Console.ReadLine();
// string lmfao = Console.ReadLine();
// string lmao = Console.ReadLine();

// int lol2 = 0;
// int lmfao2 = 0;
// int lmao2 = 0;

// int.TryParse(lol, out lol2);
// int.TryParse(lmfao, out lmfao2);
// int.TryParse(lmao, out lmao2);


// score.Add(lol2);
// score.Add(lmfao2);
// score.Add(lmao2);

// for (int i = 0; i < score.Count; i++)
// {
//     Console.WriteLine(score[i]);
// }

// Console.ReadLine();

static (string, int) score()
{

    bool lyck = false;
    int lol = 0;

    string lmao = Console.ReadLine();

    while (lyck != false)
    {
        lol = 0;
        string lol2 = Console.ReadLine();
        lyck = int.TryParse(lol2, out lol);
        Console.WriteLine("skriv ett num");
    }

    return (lmao, lol);
}

string name;
int pts;

(name, pts) = score();

score();

string name1;
int pts1;

(name1, pts1) = score();

score();
string name2;
int pts2;

(name2, pts2) = score();
score();

Console.ReadLine();