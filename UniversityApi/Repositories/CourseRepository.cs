using Microsoft.EntityFrameworkCore;
using UniversityApi.Data;
using UniversityApi.Models.Domain;
using UniversityApi.Services;

namespace UniversityApi.Repositories
{
    public class CourseRepository :  ICourseRepository
    {
        private readonly UniversityDbContext _context;
        private readonly ILoggerService _logger;

        public CourseRepository(UniversityDbContext context, ILoggerService logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(List<Course> Courses, int Total)> GetPagedCoursesAsync(int page, int pageSize, string? search = null)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 10;       // fallback default
            if (pageSize > 100) pageSize = 100;     // optional: max cap to avoid heavy queries
            var query = _context.Courses.Include("Students").AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.CourseName.Contains(search));
                _logger.Log($"Filtering courses with search term: {search}");
            }

            var total = await query.CountAsync();
            var courses = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (courses, total);
        }
        public async Task<Course?> GetCourseWithStudentsAsync(int id)
        {
            _logger.Log($"Fetching course by Id: {id} with students");
            var course = await _context.Courses.Include("Students").FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null)
            {
                return null;
            }
            return course;
        }
        public async Task<Course> CreateCourseAsync(Course course)
        {
            _logger.Log($"Creating new course: {course.CourseName}");

            course.CreatedDate = DateTime.UtcNow;

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

            return course;
        }

        public async Task<Course?> UpdateCourseAsync(int id, Course updatedCourse)
        {
            _logger.Log($"Updating course with Id: {id}");

            var existing = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
            if (existing == null)
            {
                _logger.Log($"Course with Id {id} not found");
                return null;
            }

            // update fields
            existing.CourseName = updatedCourse.CourseName;
            existing.Description = updatedCourse.Description;
            existing.CreatedDate = existing.CreatedDate; // keep original created date

            await _context.SaveChangesAsync();
            return existing;
        }
        public async Task<Course?> DeleteCourseAsync(int id)
        {
            _logger.Log($"Attempting to delete course with Id: {id}");

            var course = await _context.Courses
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                _logger.Log($"Course with Id {id} not found");
                return null;
            }

            // Soft delete students
            if (course.Students.Any())
            {
                foreach (var student in course.Students)
                {
                    student.IsDeleted = true;
                }
                _logger.Log($"Soft-deleted {course.Students.Count} students from course Id: {id}");
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            _logger.Log($"Course with Id {id} deleted successfully");
            return course;
        }

        public async Task<Course?> PatchCourseAsync(int id, Dictionary<string, object> updates)
        {
            _logger.Log($"Patching course with Id: {id}");

            var existing = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
            if (existing == null) return null;

            foreach (var update in updates)
            {
                switch (update.Key.ToLower())
                {
                    case "coursename":
                        existing.CourseName = update.Value?.ToString();
                        break;
                    case "description":
                        existing.Description = update.Value?.ToString();
                        break;
                    // optional: patch created date (not usually recommended)
                    case "createddate":
                        if (DateTime.TryParse(update.Value?.ToString(), out var parsedDate))
                            existing.CreatedDate = parsedDate;
                        break;
                    default:
                        _logger.Log($"Unknown property {update.Key} in patch request");
                        break;
                }
            }

            await _context.SaveChangesAsync();
            _logger.Log($"Course with Id {id} patched successfully");

            return existing;
        }

    }
}
