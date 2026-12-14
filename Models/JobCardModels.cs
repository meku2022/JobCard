using System.ComponentModel.DataAnnotations;

namespace SpeedMeterJobCard.Models;

public class JobCard
{
    public string? DiagramNotes { get; set; }
    public int Id { get; set; }
    public byte[]? MarkedDiagramPng { get; set; }
    public List<JobCardPhoto> Photos { get; set; } = [];
    public string? MarkedDiagramContentType { get; set; }
    [Required(ErrorMessage = "Job Card Number is required.")]
    public string JobCardNumber { get; set; } = string.Empty;

    public string FormNo { get; set; } = "SM-01";
    public DateTime Date { get; set; } = DateTime.Today;

    // Branch
    public string? BranchCode { get; set; }
    public string? BranchName { get; set; }

    // Customer & Vehicle Information
    [Required(ErrorMessage = "Owner Name is required.")]
    public string OwnerName { get; set; } = string.Empty;

    public string? Tel { get; set; }
    public string? VehicleModel { get; set; }
    public string? VehicleType { get; set; }
    public string? EngineNo { get; set; }
    public string? ChassisNo { get; set; }
    public string? PlateNo { get; set; }
    public int? Km { get; set; }

    // Job Order (Left & Right columns)
    public string? JobOrderLeft { get; set; }
    public string? JobOrderRight { get; set; }

    // Extra Identifiers & Gauge
    public string? TireNo { get; set; }
    public string? BatteryNo { get; set; }
    public string? Other { get; set; }
    public string? FuelLevel { get; set; }

    // Warranty Tracking
    public bool IsWarrantyClaim { get; set; }
    public string? WarrantyReferenceJobNumber { get; set; }
    public int WarrantyMonths { get; set; }
    public int? WarrantyKm { get; set; }
    public DateTime? WarrantyExpiresAt { get; set; }

    // Sign-off
    public string? CustomerDriverName { get; set; }
    public string? CustomerServiceName { get; set; }
    public bool TermsAccepted { get; set; }

    public List<VehicleConditionItem> ConditionItems { get; set; } = new();
}

public class VehicleConditionItem
{
    public int Id { get; set; }
    public int JobCardId { get; set; }
    public string Section { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public bool Checked { get; set; }

    // B=Broken, C=Cracked, E=Empty, D=Dented, S=Scratched, M=Missing, DM=Damage
    public string? ConditionCode { get; set; }
}

public static class JobCardDefaults
{
    public static readonly string[] ConditionCodes = ["", "B", "C", "E", "D", "S", "M", "DM"];

    public static List<VehicleConditionItem> CreateDefaultItems()
    {
        var sections = new Dictionary<string, string[]>
        {
            ["Trunk"] =
            [
                "Clutch Oil Cap", "Brake Oil Cap", "Water Tank Cap", "Engine Oil Cap",
                "Air Duct Hose", "Alternator", "Steering oil cap", "Radiator cap",
                "Horn", "Battery with cover", "Battery fasten", "Oil dip stick",
                "Starter motor", "Fuse box cover", "Front Body", "Lugs Front",
                "Hood", "Windshield FR", "Wipers arm & blade cover"
            ],
            ["Exterior"] =
            [
                "Fender FR LH", "Over Fender FR LH", "Mud guard FR LH", "Free hub lock LH",
                "Side lamp LH", "Head Lamp LH", "Fog lamp LH & RH", "Bumper horn",
                "Bumper facial LH & RH", "Radiator Grill", "Head Lamp RH", "Side lamp RH",
                "Fog lamp RH", "Fender FR RH", "Over Fender FR RH", "Free hub lock RH",
                "Mud guard FR RH", "RH Body", "Side view mirror RH", "Pedestal RH"
            ],
            ["Doors & Handle LR/RH"] =
            [
                "Door & Handle FR RH", "Door & Handle RR RH", "Door & Glass RR RH",
                "Fuel filler door", "Fuel tank cap", "Mud guard RR RH",
                "Over Fender RR RH", "Fender RR RH", "Rear Body",
                "Rear Comb. Lamp RH", "Windshield RR", "Back door", "Logo REAR",
                "Back door Opener", "License Lamp", "Spare tire carrier", "Spare tire",
                "Bumper RR & reflector", "Rear Comb. Lamp LH"
            ],
            ["LH Body"] =
            [
                "Trunk Lid", "Door & handle RR LH", "Door glass RR LH",
                "Mud guard RR LH", "Over fender RR LH", "Fender RR LH",
                "Door & handle FR LH", "Door glass FR LH", "Side view mirror LH",
                "Pedestal LH"
            ],
            ["Interior"] =
            [
                "Sun Visor LH", "Sun Visor RH", "Roof", "Air bag",
                "Fuel Level", "AC knob", "Cigarette Lighter", "Ash tray"
            ],
            ["Radio Type"] =
            [
                "Speakers", "Glove box", "Door Locks", "Door Glass Lifter",
                "Floor Mats", "Gear Shift lever knob", "Automatic shifting switch",
                "Head rest", "Room light", "Jack and handle", "Tire wrench",
                "Fire extinguisher", "Canvas and rope", "Reflector", "Peripheral",
                "Remote controller", "Wheel nut", "Wheel cap", "Bolo Inspection"
            ]
        };

        var items = new List<VehicleConditionItem>();
        foreach (var (section, names) in sections)
        {
            foreach (var name in names)
            {
                items.Add(new VehicleConditionItem
                {
                    Section = section,
                    ItemName = name
                });
            }
        }
        return items;
    }
}