
namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersBatch;

public  class GetUsersBatchResponse
{
  
    public List<string> UserIds { get; set; } 
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
