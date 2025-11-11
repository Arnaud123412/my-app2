using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EP_P32.DAL
{
    public class StRepository
    {
        private readonly AppDbContext dbContext;

        public StRepository()
        {
            dbContext = new AppDbContext();
        }

        public Student GetById(int id)
        {
            return dbContext.Students.FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetAll()
        {
            return dbContext.Students.ToList();
        }

        public void Update(Student student)
        {
            dbContext.Students.Update(student);
            dbContext.SaveChanges();
        }

        public void Delete(Student student)
        {
            dbContext.Students.Remove(student);
            dbContext.SaveChanges();
        }

        public void Add(Student student)
        {
            dbContext.Students.Add(student);
            dbContext.SaveChanges();
        }
    }
}