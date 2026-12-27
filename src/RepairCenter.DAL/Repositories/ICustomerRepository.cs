using RepairCenter.DAL.Persistence.Records;

namespace RepairCenter.DAL.Repositories;

public interface ICustomerRepository
{
    IReadOnlyList<CustomerRecord> GetAll(string keyword, int? type, bool? isActive);
    CustomerRecord? GetById(int id);
    bool IsPhoneExists(string phone, int excludeId);
    int Insert(CustomerRecord record);
    bool Update(CustomerRecord record);
    bool SetActive(int id, bool active);
}
