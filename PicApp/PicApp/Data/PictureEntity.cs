//-
using System;
using SQLite;


namespace PicApp.Data;

/// <summary>
/// Database table model
/// </summary>
[Table("Pictures")]
public class PictureEntity : IPictureEntity
{
    [PrimaryKey]
    // [PrimaryKey, AutoIncrement]
    public Guid Id { get; set; }
    public string PicturePath { get; set; } = null!;
    public string? PictureFileName { get; set; }
    public DateTime? PictureDate { get; set; }
    public string? Description { get; set; }
}
