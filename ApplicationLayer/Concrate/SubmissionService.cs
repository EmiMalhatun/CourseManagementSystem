using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;

namespace ApplicationLayer.Concrate;

public class SubmissionService : ISubmissionService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SubmissionService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<SubmissionDto> CreateAsync(SubmissionAddDto dto)
    {
        var submission = _mapper.Map<Submission>(dto);
        await _uow.Submissions.AddAsync(submission);
        await _uow.CommitAsync();
        return _mapper.Map<SubmissionDto>(submission);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _uow.Submissions.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException();
        _uow.Submissions.Remove(existing);
        await _uow.CommitAsync();
    }

    public async Task<IEnumerable<SubmissionDto>> GetAllAsync()
    {
        var submissions = await _uow.Submissions.GetAllAsync();
        return _mapper.Map<IEnumerable<SubmissionDto>>(submissions);
    }

    public async Task<SubmissionDto?> GetByIdAsync(int id)
    {
        var submission = await _uow.Submissions.GetByIdAsync(id);
        return submission == null ? null : _mapper.Map<SubmissionDto>(submission);
    }

    public async Task UpdateAsync(SubmissionUpdateDto dto)
    {
        var existing = await _uow.Submissions.GetByIdAsync(dto.Id);
        if (existing == null) throw new KeyNotFoundException();
        _mapper.Map(dto, existing);
        _uow.Submissions.Update(existing);
        await _uow.CommitAsync();
    }
}
