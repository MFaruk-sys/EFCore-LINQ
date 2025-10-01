using AutoMapper;
using AutoMapper.QueryableExtensions;
using EFCoreLearning.Core.DTOs;
using EFCoreLearning.Core.Entities;
using EFCoreLearning.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCoreLearning.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserService(
        IRepository<User> userRepository,
        IRepository<Course> courseRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _courseRepository = courseRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserDto> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.Query()
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == id);
            
        return _mapper.Map<UserDto>(user);
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        return await _userRepository.Query()
            .Include(u => u.Profile)
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<UserDto> CreateUserAsync(string username, string email)
    {
        var user = new User
        {
            Username = username,
            Email = email
        };

        await _userRepository.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task UpdateUserProfileAsync(int userId, string firstName, string lastName, DateTime dateOfBirth)
    {
        var user = await _userRepository.Query()
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new ArgumentException("User not found");

        if (user.Profile == null)
        {
            user.Profile = new UserProfile();
        }

        user.Profile.FirstName = firstName;
        user.Profile.LastName = lastName;
        user.Profile.DateOfBirth = dateOfBirth;

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task EnrollUserInCourseAsync(int userId, int courseId)
    {
        var user = await _userRepository.Query()
            .Include(u => u.EnrolledCourses)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new ArgumentException("User not found");

        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course == null)
            throw new ArgumentException("Course not found");

        if (!user.EnrolledCourses.Any(c => c.Id == courseId))
        {
            user.EnrolledCourses.Add(course);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}