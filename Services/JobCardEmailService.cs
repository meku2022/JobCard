using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;
using SpeedMeterJobCard.Models;

namespace SpeedMeterJobCard.Services;

public class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "Speed Meter Trading PLC";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class JobCardEmailService(IOptions<EmailSettings> options)
{
    private readonly EmailSettings _settings = options.Value;

    public async Task SendJobCardEmailAsync(JobCard jobCard, string recipientEmail)
    {
        if (string.IsNullOrWhiteSpace(recipientEmail))
        {
            throw new ArgumentException("Recipient email address is required.", nameof(recipientEmail));
        }

        if (string.IsNullOrWhiteSpace(_settings.SmtpHost) || string.IsNullOrWhiteSpace(_settings.SenderEmail))
        {
            throw new InvalidOperationException("SMTP EmailSettings are not configured in appsettings.json.");
        }

        var subject = $"Speed Meter Trading PLC - Job Card {jobCard.JobCardNumber} ({jobCard.FormNo})";
        var body = BuildPlainTextSummary(jobCard);

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(recipientEmail.Trim());

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.EnableSsl,
            Credentials = string.IsNullOrWhiteSpace(_settings.Username)
                ? CredentialCache.DefaultNetworkCredentials
                : new NetworkCredential(_settings.Username, _settings.Password)
        };

        await client.SendMailAsync(message);
    }

    private static string BuildPlainTextSummary(JobCard card)
    {
        var sb = new StringBuilder();
        sb.AppendLine("SPEED METER TRADING PLC");
        sb.AppendLine("Sub City Bole, House No. 1701/01, Addis Ababa, Ethiopia | Tel: (+251) 989 999 900");
        sb.AppendLine($"Form No.: {card.FormNo} | Job Card No.: {card.JobCardNumber}");
        sb.AppendLine($"Date: {card.Date:yyyy-MM-dd} | Branch: {card.BranchCode} {card.BranchName}".Trim());
        sb.AppendLine("------------------------------------------------------------");
        sb.AppendLine($"Owner Name: {card.OwnerName}");
        sb.AppendLine($"Tel: {card.Tel}");
        sb.AppendLine($"Vehicle: {card.VehicleModel} ({card.VehicleType}) | Plate No.: {card.PlateNo}");
        sb.AppendLine($"Engine No.: {card.EngineNo} | Chassis No.: {card.ChassisNo} | Km: {card.Km}");
        sb.AppendLine("------------------------------------------------------------");
        sb.AppendLine("Job Order (Left):");
        sb.AppendLine(card.JobOrderLeft ?? "-");
        sb.AppendLine();
        sb.AppendLine("Job Order (Right):");
        sb.AppendLine(card.JobOrderRight ?? "-");
        sb.AppendLine("------------------------------------------------------------");
        sb.AppendLine($"Tire No.: {card.TireNo} | Battery No.: {card.BatteryNo} | Fuel Level: {card.FuelLevel} | Other: {card.Other}");

        var flaggedItems = card.ConditionItems
            .Where(i => i.Checked || !string.IsNullOrWhiteSpace(i.ConditionCode))
            .ToList();

        if (flaggedItems.Count > 0)
        {
            sb.AppendLine("------------------------------------------------------------");
            sb.AppendLine("Vehicle Condition Checklist (Checked / Coded Items):");
            foreach (var item in flaggedItems)
            {
                var codeText = string.IsNullOrWhiteSpace(item.ConditionCode) ? "" : $" [Code: {item.ConditionCode}]";
                sb.AppendLine($"  - [{item.Section}] {item.ItemName}: {(item.Checked ? "Checked" : "Unchecked")}{codeText}");
            }
        }

        sb.AppendLine("------------------------------------------------------------");
        sb.AppendLine($"Warranty Claim: {(card.IsWarrantyClaim ? "Yes" : "No")} | Ref Job: {card.WarrantyReferenceJobNumber} | Months: {card.WarrantyMonths} | Km: {card.WarrantyKm}");
        sb.AppendLine($"Customer / Driver: {card.CustomerDriverName} | Customer Service: {card.CustomerServiceName}");

        return sb.ToString();
    }
}