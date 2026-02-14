using System;
using System.Security.Cryptography.X509Certificates;

namespace HomeTask
{
    
};

public class Task3
{
    string fullName;

    int Age;
    string Nation;
    int brthday;
    public Task3()
    {

    }

    public Task3(string fullnam, int Age)
    {
        this.fullName = fullnam;
        this.Age = Age;
    }

    public Task3(string fullname, int Age, string Nation)
    {
        this.fullName = fullname;
        this.Age = Age;
        this.Nation = Nation;
    }

    public string Teach()
    {
        return $"Nomi man {fullName} Man {Age} sola hastam. Man az {Nation} hastam.";
    }

    public void SetExperience(int years)
    {
        Age = years + 1;
    }

    public int GetExperience()
    {
        return Age;
    }
}
