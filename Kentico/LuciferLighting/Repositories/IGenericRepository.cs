using CMS.DocumentEngine.Types.Lucifer;

namespace LuciferLighting.Repositories
{
    /// <summary>
    /// Represents a contract for a landing page.
    /// </summary>
    public interface IGenericRepository : IRepository
    {
        /// <summary>
        /// Returns an object representing the landing page.
        /// <param name="pageAlias">Landing page node alias.</param>
        /// </summary>
        GenericContent GetLandingPage(string pageAlias);
    }
}
