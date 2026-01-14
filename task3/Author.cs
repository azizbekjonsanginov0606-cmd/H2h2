namespace task3;

public class Author
{
    private string _name;

    private int _age;

    private string _nationality;

    public Author() { }

    public Author(string name, int age)
    {
        _name = name;
        _age = age;
    }

    public Author(string name, int age, string nationality)
    {
        _name = name;
        _age = age;
        _nationality = nationality;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetAge()
    {
        return _age;
    }

    public string GetNationality()
    {
        return _nationality;
    }

    public void Introduce()
    {
        Console.WriteLine($"Номи ман {_name}. Ман {_age} сола ҳастам. Ман аз {_nationality} ҳастам.");
    }

    public void CelebrateBirthday()
    {
        _age++;
    }
}
