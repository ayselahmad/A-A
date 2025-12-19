
using AAStore.Data.Contexts;
using AAStore.Data.Entities;
using Microsoft.EntityFrameworkCore;

AppDbContext _context = new();

//var products = _context.Products.ToList();

//foreach (var product in products)
//{
//    Console.WriteLine($"{product.Id}. {product.Name} - {product.Category}");

//}

//Product p1 = new()
//{
//    Name = "CR200",
//    Category = "GPS",
//    Seller = "Cellocator"
//};

//Product p2 = new()
//{
//    Name = "Compact",
//    Category = "GPS",
//    Seller = "Cellocator"
//};


Product p3 = new()
{
    Name = "BLE-1000",
    Category = "Fuel Sensor",
    Seller = "Amazon"
};

//_context.Products.AddRange(p1,p2);
//_context.SaveChanges();
_context.Entry(p3).State = EntityState.Added;
_context.SaveChanges();

//Product product = _context.Products.Find(4);
//product.Seller = "Teltonika";
//_context.Products.Update(product);
//_context.SaveChanges();