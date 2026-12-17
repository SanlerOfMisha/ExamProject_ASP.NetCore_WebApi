using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using DLL.Context;
using DLL.Queries;
using Domain.Models;
using Microsoft.EntityFrameworkCore;


namespace DLL.Repository
{
    public class MovieRepository : IRepository<Movie, MovieFilter>
    {
        private readonly AppDbContext context;
        public MovieRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task CreateAsync(Movie entity) => await context.Movies.AddAsync(entity);
        public async Task CreateCommentAsync(MovieComment entity) => await context.MovieComments.AddAsync(entity);
        public void Delete(Movie entity) => context.Movies.Remove(entity);

        public async Task<IEnumerable<Movie>> GetAllAsync() => await context.Movies.ToListAsync();
        public async Task<IEnumerable<Movie>> GetAllPublishedAsync() => await context.Movies.Where(m => m.IsPublished == true).ToListAsync();
        public async Task<Movie?> GetByIdAsync(int id) => await context.Movies.FirstOrDefaultAsync(m => m.Id == id);

        public async Task SaveChangesAsync() => await context.SaveChangesAsync();

        public async Task UpdateAsync(Movie entity)
        {
            var existitingMovie = await context.Movies.FirstOrDefaultAsync(m => m.Id == entity.Id);
            if (existitingMovie != null)
            {
                context.Entry(existitingMovie)
                    .CurrentValues.SetValues(entity);
            }
        
        }

        public async Task<IEnumerable<Movie>> SearchAsync(MovieFilter movieFilter)
        {

        var query = context.Movies.Include(m => m.MovieComments).ThenInclude(u => u.User).AsQueryable();

            if (movieFilter.Id != null)
                query = query.Where(m => m.Id == movieFilter.Id);
            if (!string.IsNullOrWhiteSpace(movieFilter.Name))
                query = query.Where(m => string.Equals(m.Name.ToLower(), movieFilter.Name.ToLower()));
            if (!string.IsNullOrWhiteSpace(movieFilter.Genre))
                query = query.Where(m => string.Equals(m.Genre.ToLower(), movieFilter.Genre.ToLower()));
            if (movieFilter.Year != null)
                query = query.Where(m => m.ReleaseDate.Year == movieFilter.Year.Value);
            if (!string.IsNullOrWhiteSpace(movieFilter.Description))
                query = query.Where(m => string.Equals(m.Description.ToLower(), movieFilter.Description.ToLower()));
            if (!string.IsNullOrWhiteSpace(movieFilter.Country))
                query = query.Where(m => string.Equals(m.Country.ToLower(), movieFilter.Country.ToLower()));

            if (!string.IsNullOrWhiteSpace(movieFilter.Key))
                query = query.Where(m => m.Name.Contains(movieFilter.Key) 
                || m.Genre.Contains(movieFilter.Key) 
                || m.Description.Contains(movieFilter.Key) 
                || m.Country.Contains(movieFilter.Key));

            return await query.ToListAsync();
        }

       
        public async Task<IEnumerable<Movie>> SearchByConditionAsync(Expression<Func<Movie,bool>> predicate)
        {
            return await context.Movies.Where(predicate).ToListAsync();
        }
    }
}
