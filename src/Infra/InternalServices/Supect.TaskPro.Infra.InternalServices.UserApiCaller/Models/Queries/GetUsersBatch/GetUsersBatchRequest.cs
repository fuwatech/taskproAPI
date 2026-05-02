using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersBatch;

public class GetUsersBatchRequest
{
    public int page { get; set; } = 0;
    public string Path => $"api/Auth/by-mobile/{page}";
}
