  using System.Threading.Tasks;  
namespace SchoolApi.signalR.Models  
{  
    public interface IHubClient  
    {  
        Task BroadcastMessage();  
    }  
}  