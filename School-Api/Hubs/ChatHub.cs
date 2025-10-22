using SchoolApi.dbModels.application;
using Microsoft.AspNetCore.SignalR;

namespace exchange_app.Hubs;

public class ChatHub: Hub
{

    private readonly IHttpUserContext _httpUserContext;

    public ChatHub(IHttpUserContext httpUserContext)
    {
        _httpUserContext = httpUserContext;
    }


    //public async Task IAmTyping(Guid chatGroupId)
    //{
    //    var myPhoto = _httpUserContext.GetCurrentUserPhoto();
    //    if (_chatgroup.IsExistForMe(chatGroupId, out var targetExistedChatGroupForMe))
    //    {
    //        if (targetExistedChatGroupForMe.IsPrivateChat)
    //        {
    //            await Clients.OthersInGroup(targetExistedChatGroupForMe.GroupUniqueId).SendAsync("ShowTyping", chatGroupId, myPhoto);
    //        }
    //    }
    //}

    //public async Task ImNotTyping(Guid chatGroupId)
    //{
    //    if (_chatgroup.IsExistForMe(chatGroupId, out var targetExistedChatGroupForMe))
    //    {
    //        if (targetExistedChatGroupForMe.IsPrivateChat)
    //        {
    //            await Clients.OthersInGroup(targetExistedChatGroupForMe.GroupUniqueId).SendAsync("HideTyping");
    //        }
    //    }

    //}


}
