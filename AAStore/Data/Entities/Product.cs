using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAStore.Data.Entities;

public class Product
{
    public  int Id { get; set; }
    public string Name { get; set; } = null;

    public string? Category { get; set; }

    public string Seller { get; set; }
}
