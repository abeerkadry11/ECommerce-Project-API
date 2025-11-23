using AutoMapper;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Shared.DTOs.ProductDTOs;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ECommerce.Services.MappingProfiles
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
    {
        private readonly IConfiguration configuration;

        public ProductPictureUrlResolver(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;

            if (source.PictureUrl.StartsWith("http"))
                return source.PictureUrl;

            //var PicUrl = $"{https://localhost:7281}/{source.PictureUrl}";
            var BaseUrl = configuration.GetSection("URLs")["BaseUrl"];
            if (string.IsNullOrEmpty(BaseUrl)) return string.Empty;


            var PicUrl = $"{BaseUrl}{source.PictureUrl}";
            return PicUrl;

        }
    }
}
