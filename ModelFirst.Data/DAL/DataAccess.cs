using ModelFirst.Data.Model;
using System.Collections.Generic;
using System.Linq;

namespace ModelFirst.Data.DAL
{
    public class DataAccess
    {
        StanfordUniversityContainer _dbContext;
        public DataAccess()
        {
            _dbContext = new StanfordUniversityContainer();
        }

        public void InsertStudent(Student student)
        {
            _dbContext.Students.Add(student);
            _dbContext.SaveChanges();
        }

        public List<Student> GetAllStudents()
        {
            return _dbContext.Students.ToList();
        }
    }
}
