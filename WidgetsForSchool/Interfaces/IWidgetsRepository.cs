using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WidgetsForSchool.Models;

namespace WidgetsForSchool.Interfaces
{
    public interface IWidgetsRepository
    {
        Task<Student> AddStudent(Student student, int classRoomId);
        Task<Teacher> AddTeacher(Teacher teacher, int classRoomId);
        Task<ClassRoom> AddClassRoom(ClassRoom classroom);
        Task UpdateStudent(Student student);
        Task UpdateTeacher(Teacher teacher);
        Task UpdateClassRom(ClassRoom classroom);
        Task DeleteStudent(Student student);
        Task DeleteTeacher(Teacher teacher);
        Task DeleteClassRoom(ClassRoom classroom);
        Task<ClassRoom[]> GetClassRoom();
    }
}
