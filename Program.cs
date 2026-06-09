using APBD_Task2.Database;
using APBD_Task2.Models;

var db = Singleton.Instance;

var user1 = new User(1, "John");
var user2 = new User(2, "Alice");

var laptop = new Laptop("Dell", 16);
var camera = new Camera("Sony", 42);
var projector = new Projector("Epson", true);

db.Users.Add(user1);
db.Users.Add(user2);

db.Equipments.Add(laptop);
db.Equipments.Add(camera);
db.Equipments.Add(projector);

db.Rentals.Add(new Rental(1, user1, laptop));
db.Rentals.Add(new Rental(2, user2, camera));

Console.WriteLine("Users:");
foreach (var user in db.Users)
{
    Console.WriteLine($"{user.Id} - {user.Name}");
}

Console.WriteLine("Equipment:");
foreach (var item in db.Equipments)
{
    Console.WriteLine($"{item.Id} - {item.Name}");
}

Console.WriteLine("Rentals:");
foreach (var rental in db.Rentals)
{
    Console.WriteLine($"{rental.Id} - {rental.User.Name} rented {rental.Equipment.Name}");
}