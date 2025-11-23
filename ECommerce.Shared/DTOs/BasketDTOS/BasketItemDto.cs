using System.ComponentModel.DataAnnotations;

namespace ECommerce.Shared.DTOs.BasketDTOS
{
    public record BasketItemDto(
        int id ,
        string ProductName , 
        string PictureUrl ,
        [Range(1,double.MaxValue)]
        decimal Price ,
        [Range(1,100)]
        int Quantity);
}