namespace BeautyBooking.Services.Data.Categories
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Services.Mapping.Mappers;
    using BeautyBooking.Web.ViewModels.Categories;
    using BeautyBooking.Web.ViewModels.Common.SelectLists;
    using BeautyBooking.Web.ViewModels.Home;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides data access operations for nail service categories.
    /// </summary>
    public class CategoriesService : ICategoriesService
    {
        private readonly IDeletableEntityRepository<Category> categoriesRepository;

        /// <summary>
        /// Initializes a new instance of <see cref="CategoriesService"/>.
        /// </summary>
        /// <param name="categoriesRepository">The repository used to access category data.</param>
        public CategoriesService(IDeletableEntityRepository<Category> categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CategoryViewModel>> GetAllAsync(int? count = null)
        {
            IQueryable<Category> query =
                this.categoriesRepository
                .All()
                .OrderBy(x => x.Id);
            if (count.HasValue)
            {
                query = query.Take(count.Value);
            }

            return await CategoryMapper.ProjectToViewModels(query).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CategorySimpleViewModel>> GetAllSimpleAsync() =>
            await CategoryMapper.ProjectToSimpleViewModels(
                this.categoriesRepository.All().OrderBy(x => x.Id)).ToListAsync();

        /// <inheritdoc/>
        public async Task<IEnumerable<IndexCategoryViewModel>> GetAllForIndexAsync(int? count = null)
        {
            IQueryable<Category> query =
                this.categoriesRepository
                .All()
                .OrderBy(x => x.Id);
            if (count.HasValue)
            {
                query = query.Take(count.Value);
            }

            return await CategoryMapper.ProjectToIndexViewModels(query).ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<CategorySelectListViewModel>> GetAllForSelectAsync() =>
            await CategoryMapper.ProjectToSelectViewModels(
                this.categoriesRepository.All().OrderBy(x => x.Id)).ToListAsync();

        /// <inheritdoc/>
        public async Task<CategorySimpleViewModel> GetByIdAsync(int id) =>
            await CategoryMapper.ProjectToSimpleViewModels(
                this.categoriesRepository.All().Where(x => x.Id == id)).FirstOrDefaultAsync();

        /// <inheritdoc/>
        public async Task AddAsync(string name, string description, string imageUrl)
        {
            await this.categoriesRepository.AddAsync(new Category
            {
                Name = name,
                Description = description,
                ImageUrl = imageUrl,
            });
            await this.categoriesRepository.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(int id)
        {
            var category =
                await this.categoriesRepository
                .AllAsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            this.categoriesRepository.Delete(category);
            await this.categoriesRepository.SaveChangesAsync();
        }
    }
}