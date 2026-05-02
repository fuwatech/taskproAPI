using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Supect.TaskPro.Infra.BackgroundJobs.Abstractions;

public interface IProcessUserRewardJob
{
    Task Execute(List<string> userIds);
}
