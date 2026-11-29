using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutenticacionSegura.Datos
{
    public class ContextoBD : IdentityDbContext<Usuario>
    {
        public ContextoBD(DbContextOptions<ContextoBD> opciones)
            : base(opciones) { }

        protected override void OnModelCreating(ModelBuilder modelo)
        {
            base.OnModelCreating(modelo); // primero la configuración de Identity

            // Nombres de tablas en español
            modelo.Entity<Usuario>().ToTable("Usuarios");
            modelo.Entity<IdentityRole>().ToTable("Roles");
            modelo.Entity<IdentityUserRole<string>>().ToTable("UsuariosRoles");
            modelo.Entity<IdentityUserClaim<string>>().ToTable("UsuariosClaims");
            modelo.Entity<IdentityRoleClaim<string>>().ToTable("RolesClaims");
            modelo.Entity<IdentityUserLogin<string>>().ToTable("UsuariosLoginsExternos");
            modelo.Entity<IdentityUserToken<string>>().ToTable("UsuariosTokens");
        }
    }
}