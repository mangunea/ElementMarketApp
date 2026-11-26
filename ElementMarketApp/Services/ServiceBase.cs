/*
 Author: Alessandra Mangune
Purpose: 
 */

using ElementMarketApp.Data;

namespace ElementMarketApp.Services
{
    /// <summary>base class that holds the database context</summary>
    public abstract class ServiceBase
    {
        /// <summary>database context shared by derived services</summary>
        protected readonly AppDbContext _context;

        /// <summary>stores the context</summary>
        protected ServiceBase(AppDbContext context)
        {
            _context = context;
        }
    }
}
