using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lavrova_LR2.Models
{
    public class Theatre
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; }

        public string? Address { get; set; }

        // Популярность = сумма проданных билетов всех постановок
        public int Popularity => Performances.Sum(p => p.RegisteredCount);

        public List<Performance> Performances { get; set; } = new();
    }
}
