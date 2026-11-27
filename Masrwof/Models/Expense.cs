using System;
using System.Collections.Generic;
using System.Text;
using Masrwof.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Masrwof.Models
{
public class Expense: InterfaceId
{
   [Key]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Category  { get; set; }
}
}