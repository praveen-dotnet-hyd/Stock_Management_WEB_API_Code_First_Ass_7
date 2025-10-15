using Stock_Management_WEB_API_Code_First_Ass_7.Models;

namespace Stock_Management_WEB_API_Code_First_Ass_7.Repositry
{
    public interface IPeripheralRepository
    {
        Task<IEnumerable<Peripheral>> GetAllPeripheralsAsync();
        Task AddPeripheralAsync(Peripheral peripheral);
        Task<Peripheral> GetPeripheralByIdAsync(int id);
        Task UpdatePeripheralAsync(Peripheral peripheral);
        Task DeletePeripheralAsync(int id);
    }
}
