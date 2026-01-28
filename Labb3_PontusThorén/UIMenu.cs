using Labb3_PontusThorén.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_PontusThorén
{
    internal class UIMenu
    {
        public static void RunQueries()
        {
            using (var context = new Labb2PontusContext())
            {
                RunMainMenu(context);
            }
        }

        private static void RunMainMenu(Labb2PontusContext context)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Välkommen till Labb 3.");
                Console.WriteLine("Välj ett nummer för att hoppa in i ditt val.");
                Console.WriteLine("1) Hämta alla elever.");
                Console.WriteLine("2) Hämta alla elever i en viss klass.");
                Console.WriteLine("3) Lägg till ny personal.");
                Console.WriteLine("4) Avsluta.");
                Console.WriteLine("Ditt val: ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ogiltigt val.");
                    return;
                }
                switch (choice)
                {
                    case 1:
                        GetAllStudents(context);
                        break;
                    case 2:
                        GetAllStudentsInOneClass(context);
                        break;
                    case 3:
                        AddNewStaff(context);
                        break;
                    case 4:
                        running = false;
                        break;
                    default:
                        break;
                }
            }
        }
        private static void GetAllStudents(Labb2PontusContext context)
        {
            Console.Clear();
            Console.WriteLine("Sortera på:");
            Console.WriteLine("1) Förnamn stigande");
            Console.WriteLine("2) Förnamn fallande");
            Console.WriteLine("3) Efternamn stigande");
            Console.WriteLine("4) Efternamn fallande");
            Console.WriteLine("Ditt val: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }
            List<Student> students;
            switch (choice)
            {
                case 1:
                    students = context.Students
                        .OrderBy(s => s.FirstName)
                        .ToList();
                    break;

                case 2:
                    students = context.Students
                        .OrderByDescending(s => s.FirstName)
                        .ToList();
                    break;

                case 3:
                    students = context.Students
                        .OrderBy(s => s.LastName)
                        .ToList();
                    break;

                case 4:
                    students = context.Students
                        .OrderByDescending(s => s.LastName)
                        .ToList();
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    return;
            }
            Console.Clear();
            Console.WriteLine($"{"Förnamn",-10} {"Efternamn"}\n");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.FirstName,-10} {s.LastName}");
            }

            Console.ReadKey();
        }

        private static void GetAllStudentsInOneClass(Labb2PontusContext context)
        {
            var classes = context.Classes.ToList();
            foreach (var c in classes)
            {
                Console.WriteLine($"KlassId: {c.ClassId} - {c.ClassName}.");
            }

            Console.Write("Välj klassId du vill se: ");
            if (!int.TryParse(Console.ReadLine(), out int classId))
            {
                Console.WriteLine("Ogiltligt val.");
                return;
            }
            Console.Clear();
            Console.WriteLine("Sortera elever på:");
            Console.WriteLine("1) Förnamn stigande");
            Console.WriteLine("2) Förnamn fallande");
            Console.WriteLine("3) Efternamn stigande");
            Console.WriteLine("4) Efternamn fallande");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }
            List<Student> students;
            switch (choice)
            {
                case 1:
                    students = context.Students
                        .Where(s => s.ClassId == classId)
                        .OrderBy(s => s.FirstName)
                        .ToList();
                    break;
                case 2:
                    students = context.Students
                        .Where(s => s.ClassId == classId)
                        .OrderByDescending(s => s.FirstName)
                        .ToList();
                    break;
                case 3:
                    students = context.Students
                        .Where(s => s.ClassId == classId)
                        .OrderBy(s => s.LastName)
                        .ToList();
                    break;
                case 4:
                    students = context.Students
                        .Where(s => s.ClassId == classId)
                        .OrderByDescending(s => s.LastName)
                        .ToList();
                    break;
                default:
                    Console.WriteLine("Ogiltigt val.");
                    return;
            }
            var selectedClass = context.Classes.FirstOrDefault(c => c.ClassId == classId);
            if (selectedClass == null)
            {
                Console.WriteLine("Kunde inte hitta klassen.");
                return;
            }
            Console.WriteLine($"Eleverna i klassen {selectedClass.ClassName}.\n");
            Console.WriteLine($"{"Förnamn",-10} {"Efternamn"}\n");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.FirstName,-10} {s.LastName}");
            }
            Console.ReadKey();
        }

        private static void AddNewStaff(Labb2PontusContext context)
        {
            Console.WriteLine("Skriv in förnamn: ");
            string firstNameInput = Console.ReadLine();
            Console.WriteLine("Skriv in efternamn: ");
            string lastNameInput = Console.ReadLine();
            Console.WriteLine("Skriv in personnummer: ");
            string personNRInput = Console.ReadLine();
            int positionId = SelectPosition(context);
            if (positionId == -1)
            {
                Console.WriteLine("Avbryt.");
                return;
            }

            var newMember = new Staff()
            {
                FirstName = firstNameInput,
                LastName = lastNameInput,
                PersonNr = personNRInput,
                PositionId = positionId
            };

            context.Staff.Add(newMember);
            context.SaveChanges();

            Console.WriteLine($"Ny personal {firstNameInput} {lastNameInput}  sparad!");
            Console.ReadKey();
        }

        private static int SelectPosition(Labb2PontusContext context)
        {
            var positions = context.Positions.ToList();

            if (positions.Count == 0)
            {
                Console.WriteLine("Inga positioner finns.");
                return -1;
            }
            for (int i = 0; i < positions.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {positions[i].PositionName}");
            }
            Console.Write("Välj en position (nummer): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > positions.Count)
            {
                Console.WriteLine("Ogiltigt val.");
                return -1;
            }
            return positions[choice - 1].PositionId;
        }
    }
}
