namespace myFirstProject;

class Program
{
    class Employee
    {
        public string FirstName { get; }
        public string LastName  { get; }
        public string BirthDate  { get; }
        public string Department { get; }
        
        public Employee(string firstName, string lastName, string birthDate, string department)
        {
            FirstName = firstName;
            LastName  = lastName;
            BirthDate  = birthDate;
            Department = department;
        }
    }
    
    class Abteilung
    {
        public string Name { get; }
        
        public Abteilung(string name)
        {
            Name = name;
        }
    }
    
    static void Main(string[] args)
    {
        bool endOperation = false;
        var employeeList = new List<Employee>();
        var abteilungsList = new List<Abteilung>();

        while (!endOperation)
        {
            Console.WriteLine("\n=== Console Abteilungsleitung ===");
            Console.WriteLine("1 - Mitarbeiter hinzufügen");
            Console.WriteLine("2 - Abteilung hinzufügen");
            Console.WriteLine("3 - Abteilung übersicht");
            Console.WriteLine("4 - Alle Mitarbeiter anshauen");
            Console.WriteLine("5 - Mitarbeiter entfernen");
            Console.WriteLine("6 - Abteilung entfernen");
            Console.WriteLine("0 - Program beenden");
            Console.WriteLine("=== === === ===");
            Console.WriteLine();

            Console.WriteLine("Ihre wahl: ");

            var choice = Console.ReadKey(intercept: true).KeyChar;
            
            switch (choice)
            {
                case '1':
                    Console.Clear();
                    Console.WriteLine("Geben Sie den Vornamen ein");
                    string firstName = Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Geben Sie den Namen ein");
                    string lastName = Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Geben Sie den Geburtsdatum ein");
                    string birthDate = Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Zur welche Abteilung gehört Mitarbeiter?");

                    string department;
                    
                    if (abteilungsList.Count == 0)
                    {
                        Console.Clear();
                        Console.WriteLine("Sie sollten zuerst die Abteilung hinzufügen.");
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("=== Abteilungen ===");
                        int i = 1;
                        foreach (var abteilung in abteilungsList)
                        {
                            Console.WriteLine($"{i}. {abteilung.Name}");
                            i++;
                        }
                        Console.WriteLine("=== === === ===");
                        
                        Console.WriteLine("Geben Sie die Nummer der Abteilung ein");
                        
                        var input = Console.ReadLine();
                        
                        Console.Clear();
                        if (!int.TryParse(input, out int nummer))
                        {
                            Console.WriteLine("Bitte eine Zahl eingeben.");
                            Console.Clear();
                            break;
                        }
                        
                        Console.Clear();
                        if (nummer < 1 || nummer > abteilungsList.Count)
                        {
                            Console.WriteLine("Nummer ist außerhalb des Bereichs.");
                            Console.Clear();
                            break;
                        }

                        department = abteilungsList[nummer - 1].Name;
                    };
                    
                    if (string.IsNullOrWhiteSpace(firstName) ||
                        string.IsNullOrWhiteSpace(lastName) ||
                        string.IsNullOrWhiteSpace(birthDate))
                    {
                        Console.Clear();
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;
                    }

                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Sind Sie sicher? Geben Sie bitte 'yes' ein." +
                                      "\nWenn nicht, drücken Sie einfach beliebte Taste und dann Eingabetaste");
                    Console.ResetColor();
                    
                    string confirmation = Console.ReadLine();

                    Console.Clear();
                    if (confirmation == "yes")
                    {
                        employeeList.Add(new Employee(firstName, lastName, birthDate, department));
                        Console.Clear();
                        Console.WriteLine("Mitarbeiter wurde erfolgreich hinzugefügt!");
                        Thread.Sleep(2000);
                        
                        break;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        Console.Clear();
                        
                        break;
                    }
                    
                    Console.Clear();
                    break;
                case '2':
                    Console.Clear();
                    Console.WriteLine("=== === Abteilung erstellen === ===");
                    Console.WriteLine("Geben Sie bitte den Name der Abteilung ein:");
                    string departmentName = Console.ReadLine();

                    Console.Clear();
                    if (string.IsNullOrWhiteSpace(departmentName))
                    {
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    }
                    
                    Console.Clear();
                    
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Sind Sie sicher? Geben Sie bitte 'yes' ein." +
                                      "\nWenn nicht, drücken Sie einfach beliebte Taste und dann Eingabetaste");
                    Console.ResetColor();
                    
                    string confirmationDepartment = Console.ReadLine();

                    Console.Clear();
                    if (confirmationDepartment == "yes")
                    {
                        abteilungsList.Add(new Abteilung(departmentName));
                        Console.Clear();
                        Console.WriteLine("Die Abteilung wurde erfolgreich hinzugefügt!");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    } else
                    {
                        Console.Clear();
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    }
                    
                    Console.Clear();
                    break;
                case '3':
                    if (abteilungsList.Count == 0)
                    {
                        Console.Clear();
                        Console.WriteLine("Es gibt noch keine Abteilungen");
                        Thread.Sleep(2000);
                        Console.Clear();
                        
                        Console.Clear();
                        break;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("=== Abteilungen ===");
                        int i = 1;
                        foreach (var abteilung in abteilungsList)
                        {
                            Console.WriteLine($"{i}. {abteilung.Name}");
                            i++;
                        }
                        
                    };
                    
                    Console.WriteLine();
                    Console.WriteLine("Enter, um zum Menü zurückzukehren...");
                    Console.ReadLine();
                    
                    Console.Clear();
                    break;
                case '4':
                    if (employeeList.Count == 0)
                    {
                        Console.Clear();
                        Console.WriteLine("Es gibt noch keine Mitarbeiter");
                        Thread.Sleep(2000);
                        Console.Clear();
                        break;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("=== Mitarbeiter ===");
                        int i = 1;
                        foreach (var employee in employeeList)
                        {
                            Console.WriteLine(
                                $"{i}. {employee.FirstName} {employee.LastName} {employee.BirthDate} | Abteilung: {employee.Department}");
                            i++;
                        }
                    };

                    Console.WriteLine();
                    Console.WriteLine("Enter, um zum Menü zurückzukehren...");
                    Console.ReadLine();

                    Console.Clear();
                    break;
                case '5':
                    Console.Clear();
                    Console.WriteLine("Geben Sie den Vornamen zu entfernen ein");
                    string firstNameToRemove = Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Geben Sie den Namen zu entfernen ein");
                    string lastNameToRemove = Console.ReadLine();
                    
                    if (string.IsNullOrWhiteSpace(firstNameToRemove) ||
                        string.IsNullOrWhiteSpace(lastNameToRemove))
                    {
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    }

                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Sind Sie sicher? Geben Sie bitte 'yes' ein." +
                                      "\nWenn nicht, drücken Sie einfach beliebte Taste und dann Eingabetaste");
                    Console.ResetColor();
                    
                    string confirmationToRemove = Console.ReadLine();

                    Console.Clear();
                    if (confirmationToRemove == "yes")
                    {
                        int index = employeeList.FindIndex(employee =>
                            employee.FirstName == firstNameToRemove && employee.LastName == lastNameToRemove);

                        if (index >= 0)
                        {
                            employeeList.RemoveAt(index);
                            
                            Console.Clear();
                            Console.WriteLine("Mitarbeiter wurde erfolgreich entfernt!");
                            Thread.Sleep(2000);
                            
                            Console.Clear();
                            break;
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Mitarbeiter wurde nicht gefunden!");
                            Thread.Sleep(2000);
                            
                            Console.Clear();
                            break;
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    }
                case '6':
                    Console.Clear();
                    Console.WriteLine("Geben Sie den Name von der Abteilung zu entfernen ein");
                    string departmentToRemove = Console.ReadLine();
                    
                    Console.Clear();
                    
                    if (string.IsNullOrWhiteSpace(departmentToRemove))
                    {
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Sind Sie sicher? Geben Sie bitte 'yes' ein." +
                                      "\nWenn nicht, drücken Sie einfach beliebte Taste und dann Eingabetaste");
                    Console.ResetColor();
                    
                    string confirmationToRemoveDepartment = Console.ReadLine();
                    
                    Console.Clear();

                    if (confirmationToRemoveDepartment == "yes")
                    {
                        int index = abteilungsList.FindIndex(abteilung =>
                            abteilung.Name == departmentToRemove);

                        if (index >= 0)
                        {
                            abteilungsList.RemoveAt(index);
                            
                            Console.Clear();
                            Console.WriteLine("Abteilung wurde erfolgreich entfernt!");
                            Thread.Sleep(2000);
                            
                            Console.Clear();
                            break;
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Abteilung wurde nicht gefunden!");
                            Thread.Sleep(2000);
                            
                            Console.Clear();
                            break;
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Die Operation wurde storniert");
                        Thread.Sleep(2000);
                        
                        Console.Clear();
                        break;
                    }
                case '0':
                    endOperation = true;
                    
                    Console.Clear();
                    return;
                default:
                    Console.WriteLine("Die Falsche Taste. Probieren Sie nochmals");
                    Console.ReadLine();
                    
                    Console.Clear();
                    break;
            }
        }
    }
}