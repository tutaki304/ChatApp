using System.Collections.Generic;

namespace ChatApp.Models.ViewModels
{
    public class CreateGroupRequest
    {
        public string GroupName { get; set; } = string.Empty;
        public List<int> MemberIds { get; set; } = new List<int>();
    }
}
