using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolApi.dtoModel
{
    public class TokenModel
    {
        public string? accessToken { get; set; }
        public string? tokenType { get; set; }
        public int expireIn { get; set; }
        public string? refreshToken { get; set; }
        public string? userName { get; set; }
        public DateTime issuedDate { get; set; }
        public DateTime expireDate { get; set; }
    }
}