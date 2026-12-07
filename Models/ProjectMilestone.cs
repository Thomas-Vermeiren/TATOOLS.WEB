using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TATOOLS.Web.Models
{
    public class ProjectMilestone
    {
        // Primary Key
        public int Id { get; set; }

        // Relatie met Project
        [Required]
        public int ProjectId { get; set; }

        [ForeignKey(nameof(ProjectId))]

       
        
        [ValidateNever]
        public Project Project { get; set; } = null!;

    // Milestone naam
    [Required]
        [MaxLength(200)]
        [Display(Name = "Milestone")]
        public string Name { get; set; } = string.Empty;

        // Omschrijving
        [MaxLength(500)]
        public string? Description { get; set; }

        // Geplande datum
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Planned Date")]
        public DateOnly PlannedDate { get; set; }

        // Baseline datum
        [DataType(DataType.Date)]
        [Display(Name = "Baseline Date")]
        public DateOnly? BaselineDate { get; set; }

        // Werkelijke datum
        [DataType(DataType.Date)]
        [Display(Name = "Actual Date")]
        public DateOnly? ActualDate { get; set; }

        // Categorie
        [MaxLength(50)]
        public string? Category { get; set; }

        // Kleur voor Gantt Chart
        [Required]
        [RegularExpression(
            @"^#[0-9A-Fa-f]{6}$",
            ErrorMessage = "Gebruik een geldige HEX-kleurcode.")]
        [MaxLength(7)]
        [Display(Name = "Phase Color")]
        public string Color { get; set; } = "#2563EB";

        // Status
        public bool IsCompleted { get; set; } = false;

        // Aanmaakdatum
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Berekende afwijking t.o.v. baseline
        [NotMapped]
        public int? VarianceDays
        {
            get
            {
                if (!BaselineDate.HasValue)
                    return null;

                return PlannedDate.DayNumber
                     - BaselineDate.Value.DayNumber;
            }
        }
    }
}