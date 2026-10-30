using Microsoft.EntityFrameworkCore;
using Route_Assignment_15.Contexts;

namespace Route_Assignment_15
{
    /*
        Task:
        Implement a full EF Core console app with all entity classes, a DbContext, and
        OnModelCreating fully configured.
        Configure the relationships between the entities:
        ● Organizer and OrganizerProfile: One-to-One.
        ● Organizer and Event: One-to-Many.
        ● Attendee and Badge: One-to-One.
        Each entity must be configured using one technique only — do not mix techniques on
        the same entity.
        Organizer and Attendee: use Data Annotations with these rules:
        ● Maximum lengths: organizer name 100 and company name 150; attendee full name 150,
        email 200, street 150, city 100, country 100 and postal code 20. 
        ● Required: the organizer name, and the attendee full name, email, street, city, country
        and postal code. The company name is optional.
        ● The table of Organizer is named EventOrganizers.
        ● The attendee postal code is stored in a column named ZipCode.
        ● Attendee has a read-only FullAddress property (street, city, country and postal code
        in one text) that must NOT become a column.
        OrganizerProfile, Event and Badge: use the Fluent API, either directly in
        OnModelCreating or in separate configuration classes. Use each of these two ways at
        least once.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                 .UseSqlServer( @"Server=.;Database=EventHubDB;Trusted_Connection=True;TrustServerCertificate=True").Options;

            using var context = new AppDbContext();

            Console.WriteLine("Database Context Created Successfully!");
        }
    }
}
