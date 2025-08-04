using ApplicationLayer.Abstract;
using ApplicationLayer.DTO;
using AutoMapper;
using CourseManagementSystem.DomainLayer;
using CourseManagementSystem.DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Concrate
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<CategoryDto> CreateAsync(CategoryAddDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            await _uow.Categories.AddAsync(category);
            await _uow.CommitAsync();
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _uow.Categories.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException();
            _uow.Categories.Remove(existing);
            await _uow.CommitAsync();
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _uow.Categories.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _uow.Categories.GetByIdAsync(id);
            return category == null ? null : _mapper.Map<CategoryDto>(category);
        }

        public async Task UpdateAsync(CategoryUpdateDto dto)
        {
            var existing = await _uow.Categories.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException();
            _mapper.Map(dto, existing);
            _uow.Categories.Update(existing);
            await _uow.CommitAsync();
        }
    }
}
