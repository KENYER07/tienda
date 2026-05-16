
using AutoMapper;
using tienda.Application.DTOs.Producto;
using tienda.Application.DTOs.Usuario;
using tienda.Application.DTOs.Venta;
using tienda.Domain.Entities;

namespace tienda.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Mapeo de Producto

            CreateMap<Producto, ProductoDto>();
            CreateMap<ProductoCrearDto, Producto>();
            CreateMap<ProductoEditarDto, Producto>()
                .ForMember(dest => dest.ProductoId, opt => opt.Ignore())
               .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));


            #endregion

            #region Mapeo de Venta

            CreateMap<Venta, VentaDto>();

            CreateMap<DetalleVenta, DetalleVentaDto>();

            CreateMap<VentaCrearDto, Venta>()
                .ForMember(dest => dest.VentaId, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.Total, opt => opt.Ignore())
                .ForMember(dest => dest.Estado, opt => opt.Ignore())
                .ForMember(dest => dest.FechaVenta, opt => opt.Ignore())
                .ForMember(dest => dest.Detalles, opt => opt.Ignore());

            CreateMap<DetalleVentaCrearDto, DetalleVenta>()
                .ForMember(dest => dest.DetalleVentaId, opt => opt.Ignore())
                .ForMember(dest => dest.VentaId, opt => opt.Ignore())
                .ForMember(dest => dest.NombreProducto, opt => opt.Ignore())
                .ForMember(dest => dest.PrecioUnitario, opt => opt.Ignore())
                .ForMember(dest => dest.Subtotal, opt => opt.Ignore());

            #endregion

            #region Mapeo de Usuario

            CreateMap<ApplicationUser, UsuarioDto>();

            CreateMap<UsuarioRegistroDto, ApplicationUser>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Email));

            #endregion

        }
    }
}
