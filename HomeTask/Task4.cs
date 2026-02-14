using System;
using System.Security.Cryptography.X509Certificates;

namespace HomeTask
{
    
};

public class Task4
{
    string fullName;
    string capital;

    int population;
    string Language;
    public Task4()
    {

    }




    public Task4(string fullName, string capital, int population, string Language)
    {
        this.fullName = fullName;
        this.capital = capital;
        this.population = population;
        this.Language = Language;
    }
    public void SetExperience(string capitalll)
    {
        capital = capitalll;
    }

    public string GetExperience()
    {
        return capital;
    }




    public void SetPopulation(int populationn)
    {
        population = populationn;
    }

    public int GetPopulation()
    {
        return population;
    }



       public void SetLanguage(string lang)
    {
        Language = lang;
    }

    public string GetLanguage()
    {
        return Language;
    }


        public string Teach()
    {
        return $"Country Name : {fullName}.\n"+
                    $"Capital : {capital}.\n"+
                    $"Population : {population}.\n"+
                    $"Official Language: {Language}.\n";

    }

}
