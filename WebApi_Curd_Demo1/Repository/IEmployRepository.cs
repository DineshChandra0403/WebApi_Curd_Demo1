using WebApi_Curd_Demo1.Models;

namespace WebApi_Curd_Demo1.Repository
{
    public interface IEmployRepository
    {
        IEnumerable<Employ> GetAll();
        Employ GetById(int id);
        void Add(Employ employ);
        void Update(Employ employ);
        void Patch(int id, string name, decimal salary);
        void Delete(int id);

    }
}
