namespace task4;

public class Country
{
    private string _name;
    private string _capital;
    private int _population;
    private string _officialLanguage;
    public Country(string name, string capital, int population, string officialLanguage)
    {
        _name=name;
        _capital=capital;
        _population=population;
        _officialLanguage=officialLanguage;
        Console.WriteLine($"Country Name: {_name}");
        Console.WriteLine($"Capital: {_capital}");
        Console.WriteLine($"Population: {_population}");
        Console.WriteLine($"Official Language: {_officialLanguage}");
    }

    public void SetCapital(string capital)
    {
        _capital=capital;
    }

    public string GetCapital()
    {
        return _capital;
    }

    public void SetPopulation(int population)
    {
        _population=population;
    }

    public int GetPopulation()
    {
        return _population;
    } 

public void SetOfficialLanguage(string language)
    {
        _officialLanguage=language;
    } 

public string GetOfficialLanguage()
    {
        return _officialLanguage;
    }
}
