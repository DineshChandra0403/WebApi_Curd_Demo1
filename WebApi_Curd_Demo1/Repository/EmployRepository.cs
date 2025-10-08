using WebApi_Curd_Demo1.Models;

namespace WebApi_Curd_Demo1.Repository
{
    public class EmployRepository : IEmployRepository
    {
        private List<Employ> _employ = new List<Employ>()
        {
            new Employ{Id=1,Name="Dinesh", Salary=30000},
            new Employ{Id=2,Name="Ram", Salary=20000},
            new Employ{Id=3, Name="Abhi", Salary=40000}
        };

        public IEnumerable<Employ> GetAll()
        {
            return _employ;
        }

        public Employ GetById(int id)
        {
            return _employ.FirstOrDefault(e=>e.Id == id);
        }

        public void Add(Employ employ)
        {
            employ.Id = _employ.Max(e => e.Id) + 1;
            _employ.Add(employ);
        }

        public void Update(Employ employ)
        {
            var existing =GetById(employ.Id);
            if(existing != null)
            {
                existing.Name=employ.Name;
                existing.Salary=employ.Salary;
            }
        }

        public void Patch(int id, string name, decimal salary)
        {
            var employ = GetById(id);
            if(employ != null)
            {
                if (!string.IsNullOrEmpty(name))
                {
                    employ.Name=name;
                }
                if (salary > 0)
                {
                    employ.Salary=salary;
                }
            }
        }

        public void Delete(int id)
        {
            var employ = GetById(id);
            if( employ != null )
            {
                _employ.Remove(employ);
            }
        }
    }
}
