using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WidgetsForSchool.Interfaces;
using WidgetsForSchool.Models;

namespace WidgetsForSchool.Repository
{
    public class WidgetsRepository : IWidgetsRepository
    {
        private readonly DataContext _context;
        public WidgetsRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<Student> AddStudent(Student student, int classRoomId)
        {
            var result = await _context.Set<ClassRoom>().FindAsync(classRoomId);
            result.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Teacher> AddTeacher(Teacher teacher, int classRoomId)
        {
            var result = await _context.Set<ClassRoom>().FindAsync(classRoomId);
            result.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task<ClassRoom> AddClassRoom(ClassRoom classroom)
        {
            _context.Add(classroom);
            await _context.SaveChangesAsync();
            return classroom;
        }

        public async Task DeleteStudent(Student student)
        {
            _context.Remove(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTeacher(Teacher teacher)
        {
            _context.Remove(teacher);
            await _context.SaveChangesAsync();
        }

        public Task<ClassRoom[]> GetClassRoom()
        {
            return _context.Set<ClassRoom>()
                .Include(x => x.Teachers)
                .Include(x => x.Students)
                .ToArrayAsync();
        }

        public async Task UpdateStudent(Student student)
        {
            _context.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTeacher(Teacher teacher)
        {
            _context.Update(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateClassRom(ClassRoom classroom)
        {
            _context.Update(classroom);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteClassRoom(ClassRoom classroom)
        {
            _context.Remove(classroom);
            await _context.SaveChangesAsync();
        }
    }
}
