using System;
class one
{
    private string username;
    private string password;
    private string email;

    public string Username
    {
        get { return username; }
        set { username = value; }
    }
    public string Password
    {
        get { return password; }
        set
        {
            if (value.Length >= 6)
                password = value;
            else
                Console.WriteLine("Password must contain atleast 6 characters.");
        }
    }
    public string Email
    {
        get { return email; }
        set
        {
            if (value.Contains("@"))
                email = value;
            else
                Console.WriteLine("Email must contain @");
        }
    }
}