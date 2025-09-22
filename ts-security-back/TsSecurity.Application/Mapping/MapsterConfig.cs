namespace TsSecurity.Application.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            EmpresaMapping.Configure();
            AplicacionMapping.Configure();
            RolMapping.Configure();

        }
    }
}
