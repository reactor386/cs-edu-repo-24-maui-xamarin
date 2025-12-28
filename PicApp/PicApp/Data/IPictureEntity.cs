//-
using System;


namespace PicApp.Data;

public interface IPictureEntity
{
    public Guid Id { get; set; }
    public string PicturePath { get; set; }
}
