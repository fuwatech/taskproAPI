using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supect.TaskPro.Infra.BackgroundJobs.Abstractions;

public interface IUserBatchDispatcherJob
{
    Task Execute();
}
