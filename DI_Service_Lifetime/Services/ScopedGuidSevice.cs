namespace DI_Service_Lifetime.Services
{
    public class ScopedGuidSevice : IScopedGuidService
    {
        private readonly Guid Id;
        public ScopedGuidSevice()
        {
            Id = Guid.NewGuid();
        }
        public string GetGuid()
        {
            return Id.ToString();
        }
    }
}
