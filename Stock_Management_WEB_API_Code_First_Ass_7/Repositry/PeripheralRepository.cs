using Microsoft.EntityFrameworkCore;
using Stock_Management_WEB_API_Code_First_Ass_7.Models;
using System.Reflection.Metadata.Ecma335;

namespace Stock_Management_WEB_API_Code_First_Ass_7.Repositry
{
    public class PeripheralRepository:IPeripheralRepository
    {
        private readonly AppDbContext _repo;

        public PeripheralRepository(AppDbContext repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync()
        {
            return await _repo.Peripherals.ToListAsync();
        }

        public async Task<Peripheral> GetPeripheralByIdAsync(int id)
        {
            return await _repo.Peripherals.FirstOrDefaultAsync(e=>e.Id == id);
        }

        public async Task DeletePeripheralAsync(int id)
        {
            var ext= await _repo.Peripherals.FirstOrDefaultAsync(e=>e.Id==id);  
            if(ext!=null)
            {
                _repo.Peripherals.Remove(ext);  
                _repo.SaveChangesAsync();
            }
        }

        public async Task AddPeripheralAsync(Peripheral peripheral)
        {
            _repo.Peripherals.Add(peripheral);
            await _repo.SaveChangesAsync();
        }

        public async Task UpdatePeripheralAsync(Peripheral peripheral)
        {
            var ext= _repo.Peripherals.FirstOrDefault(e=>e.Id==peripheral.Id);
            if(ext!=null)
            {
                ext.Price = peripheral.Price;
                ext.Name = peripheral.Name;
                ext.Category = peripheral.Category;
                ext.QuantityInStock = peripheral.QuantityInStock;
                await _repo.SaveChangesAsync();
            }
        }
    }
}
