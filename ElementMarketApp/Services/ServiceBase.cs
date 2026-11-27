/*
 Author: Alessandra Mangune
Purpose: 
 */

using ElementMarketApp.Data;

namespace ElementMarketApp.Services
{
    /// <summary>base class that holds the database context</summary>
    /// <remarks>stores the context</remarks>
    public abstract class ServiceBase(AppDbContext context)
    {
        /// <summary>database context shared by derived services</summary>
        protected readonly AppDbContext _context = context;
    }
}
