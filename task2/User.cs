namespace task2;

public class User
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    bool IsLoggedIn;
    public void Login(string username, string password)
    {
        if (UserName == username && Password == password)
        {
            IsLoggedIn=true;
            Console.WriteLine("User logged in successfully");
        }
        else Console.WriteLine("Your password or username is incorrect");
    }
    public void Logout()
    {
        IsLoggedIn=false;
    }
    public string GetFullInfo()
    {
        return $"{FirstName} {LastName} - {IsLoggedIn}";
    }
}
