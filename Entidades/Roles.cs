namespace Restaurante.Entidades;

   public static class Roles
    {
        public const string Administrador = "Administrador";
        public const string Mesero = "Mesero";
        public const string Cocina = "Cocina";
        public const string Cliente = "Cliente";   // se crea solo con /auth/registro-cliente

        public static readonly string[] Todos =
            [Administrador, Mesero, Cocina];
    }

