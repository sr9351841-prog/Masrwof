using System;
using System.Collections.Generic;
using System.Text;
using Masrwof.Interfaces;

namespace Masrwof.Models;

public class Expense: InterfaceId
{
   
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Category  { get; set; }
}
