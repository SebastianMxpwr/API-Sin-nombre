using AutoMapper;
using IRepositoryLayer.POCO_s;
using IServiceLayer.DTOS;
using OperationalManagement.ViewModels.Product;


namespace OperationalManagement.Mapper.Profiles
{
    public class ProductProfile : Profile
    {

        public ProductProfile() 
        {
            CreateMap<Products, Product>()
                .ForMember(dest => dest.IdProduct, opt => opt.MapFrom(src => src.IdProduct))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.PercentageDiscount, opt => opt.MapFrom(src => src.PercentageDiscount))
                .ForMember(dest => dest.NameProduct, opt => opt.MapFrom(src => src.NameProduct))
                .ForMember(dest => dest.DescriptionProduct, opt => opt.MapFrom(src => src.DescriptionProduct))
                .ForMember(dest => dest.ArrayPathPhotos, opt => opt.MapFrom(src => src.ArrayPathPhotos))
                .ReverseMap();

            CreateMap<ProductViewModel, Product>()
                .ForMember(dest => dest.IdProduct, opt => opt.MapFrom(src => src.IdProduct))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.PercentageDiscount, opt => opt.MapFrom(src => src.PercentageDiscount))
                .ForMember(dest => dest.NameProduct, opt => opt.MapFrom(src => src.NameProduct))
                .ForMember(dest => dest.DescriptionProduct, opt => opt.MapFrom(src => src.DescriptionProduct))
                .ForMember(dest => dest.ArrayPathPhotos, opt => opt.MapFrom(src => src.ArrayPathPhotos))
                .ForSourceMember(x => x.PriceAdjusted, y => y.DoNotValidate())
                .ReverseMap();

            CreateMap<ProductCreateViewModel, Product>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.PercentageDiscount, opt => opt.MapFrom(src => src.PercentageDiscount))
                .ForMember(dest => dest.NameProduct, opt => opt.MapFrom(src => src.NameProduct))
                .ForMember(dest => dest.DescriptionProduct, opt => opt.MapFrom(src => src.DescriptionProduct))
                .ForMember(dest => dest.ArrayPathPhotos, opt => opt.MapFrom(src => src.ArrayPathPhotos))
                .ReverseMap();

            CreateMap<ProductUpdateViewModel, Product>()
                .ForMember(dest => dest.IdProduct, opt => opt.MapFrom(src => src.IdProduct))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.PercentageDiscount, opt => opt.MapFrom(src => src.PercentageDiscount))
                .ForMember(dest => dest.NameProduct, opt => opt.MapFrom(src => src.NameProduct))
                .ForMember(dest => dest.DescriptionProduct, opt => opt.MapFrom(src => src.DescriptionProduct))
                .ForMember(dest => dest.ArrayPathPhotos, opt => opt.MapFrom(src => src.ArrayPathPhotos))
                .ReverseMap();
        }
    }
}
