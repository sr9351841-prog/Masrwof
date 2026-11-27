using System;
using System.Collections.Generic;
using System.Text;
using Masrwof.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Masrwof.Models
{
    public class Category:InterfaceId
    {
        [Key]
        public Guid Id { get; set; }
        public String Name { get; set; }
   
    }
}
