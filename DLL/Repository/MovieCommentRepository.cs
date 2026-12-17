using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DLL.Repository
{
    public class MovieCommentRepository : ICommentRepository<MovieComment>
    {
        private readonly AppDbContext context;
        public MovieCommentRepository(AppDbContext appContext)
        {
            context = appContext;
        }

        public async Task CreateAsync(MovieComment entity) => await context.MovieComments.AddAsync(entity);

        public void Delete(MovieComment entity) => context.MovieComments.Remove(entity);

        public async Task<IEnumerable<MovieComment>> GetAllAsync() => await context.MovieComments.AsNoTracking().Include(mc=> mc.Movie).Include(mc=> mc.User).ToListAsync();

        public async Task<MovieComment?> GetByIdAsync(int id) => await context.MovieComments.Include(mc=> mc.Movie).Include(mc=>mc.User).FirstOrDefaultAsync(mc=>mc.Id==id);

        public async Task SaveChangesAsync() => await context.SaveChangesAsync();

        public async Task UpdateAsync(MovieComment entity)
        {
            var existingMovieComment = await context.MovieComments.FirstOrDefaultAsync(mc => mc.Id == entity.Id);
            if (existingMovieComment != null)
            {
                context.Entry(existingMovieComment)
                    .CurrentValues.SetValues(entity);
            }

        }
        public async Task<MovieComment?> GetByIdForUpdateAsync(int id) => await context.MovieComments.FirstOrDefaultAsync(mc => mc.Id == id);
    }
}
