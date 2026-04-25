using AutoMapper;
using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Domain;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;
        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task CreateAsync(CategoryDTO dto, Guid userId)
            => await _categoryRepository.CreateAsync(dto, userId);
        public async Task<List<tblCategory>> GetAllAsync(Guid userId)
            => await _categoryRepository.GetAllAsync(userId);
    }
}
