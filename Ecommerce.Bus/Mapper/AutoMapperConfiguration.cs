using AutoMapper;

namespace Ecommerce.Bus.Mapper
{
    public class AutoMapperConfiguration : Profile
    {
        public static IMapper RegisterMappings()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ViewModelToDomainProfile>();
                cfg.AddProfile<DomainToViewModelProfile>();
            });

            return config.CreateMapper();
        }
    }

}
