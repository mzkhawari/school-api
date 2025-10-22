using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolApi.dtoModel
{
    public class AccessItem
    {
        public int Id { get; set; }
        public string? UrlRequest { get; set; }
        public string? Key { get; set; }
        public bool IsShow { get; set; }
        public bool IsEdit { get; set; }
        public bool IsAdd { get; set; }
        public bool IsDelete { get; set; }
    }
}