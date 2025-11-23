using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifications
{
    internal class ProductsWithTypeAndBrandSpecification : BaseSpecifications<Product, int>
    {
        // Ctor To Get Product By Id
        public ProductsWithTypeAndBrandSpecification(int id) : base(P => P.Id == id)
        {
            AddInclude(P => P.ProductType);
            AddInclude(P => P.ProductBrand);
        }

        // Ctor To Get All Products
        public ProductsWithTypeAndBrandSpecification(ProductQueryParams queryParams) :
            base(ProductSpecificationsHelper.GetProductCriteria(queryParams))
        {
            AddInclude(P => P.ProductType);
            AddInclude(P => P.ProductBrand);

            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NamDesc:
                    AddOrderByDesc(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDesc(p => p.Price);
                    break;
                default:
                    AddOrderBy(P => P.Id);
                    break;
            }

            ApplyPagination(queryParams.PageIndex, queryParams.PageSize);
        }
    }
}
