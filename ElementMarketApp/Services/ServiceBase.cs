/*
 Author: Alessandra Mangune
Purpose: the base class of the services, it holds the database context they all use
 */

using ElementMarketApp.Data;

namespace ElementMarketApp.Services
{
    /// <summary>base class that holds the database context</summary>
    /// <param name="context">database context shared by the services that inherit from this class</param>
    public abstract class ServiceBase(AppDbContext context)
    {
        /// <summary>database context shared by derived services</summary>
        protected readonly AppDbContext _context = context;
    }
}
