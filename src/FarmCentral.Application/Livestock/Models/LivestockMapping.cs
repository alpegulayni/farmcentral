using FarmCentral.Domain.Entities;
namespace FarmCentral.Application.Livestock.Models;
public static class LivestockMapping
{
 public static LivestockDto ToDto(Livestock a)=>new(a.Id,a.TagNumber,a.Name,a.Type.ToString(),a.Breed,a.Gender.ToString(),a.BirthDate,a.DateAcquired,a.PurchaseAmount,a.CurrentWeight,a.Status.ToString(),a.Notes);
}
