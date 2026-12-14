using System.ComponentModel.DataAnnotations;

namespace SpeedMeterJobCard.Models;

public class JobCardPhoto
{
    public int Id { get; set; }

    public int JobCardId { get; set; }
    public JobCard? JobCard { get; set; }

    [MaxLength(120)]
    public string Caption { get; set; } = string.Empty;

    [MaxLength(260)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ContentType { get; set; } = "image/jpeg";

    public byte[] Data { get; set; } = [];

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}