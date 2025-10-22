using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolApi.dtoModel
{
    public class RefreshTokenModel
    {
        public string? refreshToken{ get; set; }
        public string? accessToken { get; set; }
        public string? userName { get; set; }
    }
}