
using IzinTakipMiniPanel.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace IzinTakipMiniPanel.DTOs
{
    public class PermissionDto : BaseDto
    {        
        public int UserId { get; set; }

        public int PermissionTypeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool isConfirmed { get; set; } = false;
    }
}
