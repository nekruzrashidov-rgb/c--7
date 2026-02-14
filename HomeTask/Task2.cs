using System;

namespace HomeTask;

public class Task2
{
     public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public bool IsLoggedIn { get; private set; } = false;

    public Task2(string firstName, string lastName, string username, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Username = username;
        Password = password;
    }

    public void Login(string username, string password)
    {
    if(Username == username && Password == password){
        IsLoggedIn = true;
        System.Console.WriteLine("User logged in successfully");
    }
        else
        {
            System.Console.WriteLine("Your password or username is incorrect");
        }
    }
    public void Logout()
    {
        System.Console.WriteLine("User Loget out");
    }
    public string GetFullInfo()
    {
        string status = IsLoggedIn ? "true" : "false";
        return $"{FirstName} {LastName} — {status}";
    }
}
