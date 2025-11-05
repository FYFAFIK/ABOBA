// Services/EquipmentService.cs
using WpfApp1.Models;
using Microsoft.EntityFrameworkCore;

public class EquipmentService
{
    private readonly ServiceCenterContext _context;

    public EquipmentService(ServiceCenterContext context)
    {
        _context = context;
    }

    public List<Equipment> GetAllEquipment()
    {
        return _context.Equipment
            .Include(e => e.Manufacturer)
            .Include(e => e.Supplier)
            .Include(e => e.Type)
            .ToList();
    }

    public Equipment GetEquipmentById(int id)
    {
        return _context.Equipment
            .Include(e => e.Manufacturer)
            .Include(e => e.Supplier)
            .Include(e => e.Type)
            .FirstOrDefault(e => e.EquipmentId == id);
    }

    public void UpdateEquipment(Equipment equipment)
    {
        _context.Equipment.Update(equipment);
        _context.SaveChanges();
    }
}