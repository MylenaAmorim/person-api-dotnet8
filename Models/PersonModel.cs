namespace Person.Models;

public class PersonModel
{
    public PersonModel(string name)
    {
        Name = name; 
        Id = Guid.NewGuid();  
    }

    public Guid Id { get; init; } //init serve para que o valor so possa ser alterado um vez e ja seja inicializado por isso não passa no construtor
    public string Name { get; private set; }
}