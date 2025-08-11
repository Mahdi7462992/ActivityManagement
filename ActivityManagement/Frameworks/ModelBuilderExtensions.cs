using System.Reflection.Emit;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace ActivityManagement.Frameworks
{
    public static class ModelBuilderExtensions
    {
        public static void RegisterAllEntities<IDbsetEntity>(this ModelBuilder modelBuilder, params Assembly[] assemblies)
        {
            IEnumerable<Type> types = assemblies.SelectMany(a => a.GetExportedTypes()).Where(c => c.IsClass && !c.IsAbstract && c.IsPublic &&
                typeof(IDbsetEntity).IsAssignableFrom(c));
            foreach (Type type in types)
                modelBuilder.Entity(type);
        }
    }
}
