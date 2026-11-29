using Microsoft.AspNetCore.Identity;

namespace AutenticacionSegura.Datos
{
    public static class InicializadorBD
    {
        public const string RolAdministrador = "Administrador";
        public const string RolCliente = "Cliente";

        public static async Task InicializarAsync(IServiceProvider servicios, IConfiguration configuracion)
        {
            var gestorRoles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
            var gestorUsuarios = servicios.GetRequiredService<UserManager<Usuario>>();

            // 1. Crear los roles si no existen
            foreach (var rol in new[] { RolAdministrador, RolCliente })
            {
                if (!await gestorRoles.RoleExistsAsync(rol))
                    await gestorRoles.CreateAsync(new IdentityRole(rol));
            }

            // 2. Leer los datos del admin desde User Secrets (no desde el código)
            var correo = configuracion["AdminInicial:Correo"];
            var contrasena = configuracion["AdminInicial:Contrasena"];
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
                return;

            // 3. Crear el admin solo si todavía no existe
            var admin = await gestorUsuarios.FindByEmailAsync(correo);
            if (admin == null)
            {
                admin = new Usuario
                {
                    UserName = correo,
                    Email = correo,
                    NombreCompleto = "Administrador del Taller",
                    EmailConfirmed = true,
                    Activo = true
                };

                var resultado = await gestorUsuarios.CreateAsync(admin, contrasena); // Identity guarda el hash, no la contraseña
                if (!resultado.Succeeded)
                    throw new Exception("No se pudo crear el admin: " +
                        string.Join(", ", resultado.Errors.Select(e => e.Description)));
            }

            // 4. Asignarle el rol Administrador
            if (!await gestorUsuarios.IsInRoleAsync(admin, RolAdministrador))
                await gestorUsuarios.AddToRoleAsync(admin, RolAdministrador);
        }
    }
}