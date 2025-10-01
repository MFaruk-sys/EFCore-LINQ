using AutoMapper;
using AutoMapper.QueryableExtensions;
using EFCoreLearning.Core.DTOs;
using EFCoreLearning.Core.Entities;
using EFCoreLearning.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCoreLearning.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly IRepository<Course> _courseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CourseService(
        IRepository<Course> courseRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CourseDto> GetCourseByIdAsync(int id)
    {
        var course = await _courseRepository.Query()
            .Include(c => c.EnrolledStudents)
            .FirstOrDefaultAsync(c => c.Id == id);
            
        return _mapper.Map<CourseDto>(course);
    }

    public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
    {
        return await _courseRepository.Query()
            .Include(c => c.EnrolledStudents)
            .ProjectTo<CourseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<IEnumerable<CourseDto>> GetPopularCoursesAsync(int count)
    {
        return await _courseRepository.Query()
            .Include(c => c.EnrolledStudents)
            .OrderByDescending(c => c.EnrolledStudents.Count)
            .Take(count)
            .ProjectTo<CourseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CourseDto> CreateCourseAsync(string name, string description, decimal price)
    {
        var course = new Course
        {
            Name = name,
            Description = description,
            Price = price
        };

        await _courseRepository.AddAsync(course);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<CourseDto>(course);
    }
}