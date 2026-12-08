using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CV_Site.Service
{
    public class RepositoryInfo
    {
        public string Name { get; set; }
        public List<string> Languages { get; set; }
        public DateTimeOffset? LastCommitDate { get; set; }
        public string LastCommitMessage { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
        public string HtmlUrl { get; set; }  
        public string Homepage { get; set; }
    }
}
