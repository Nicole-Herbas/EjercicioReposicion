using System.ComponentModel.DataAnnotations;

namespace Security.Models.DTOS
{
    public record UpdateHospitalDto
    {
        public Guid? Id { get; init; }
        public string? Name { get; init; }
        public string? Address { get; init; }
        public int? Type { get; init; }
    }
}