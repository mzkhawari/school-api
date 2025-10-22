using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolApi.dtoModel
{
    public class IdTitleModel<T>
    {
        public T Id { get; set; }
        public required string Title { get; set; }
    }

    public class IdTitleDangerLevelModel<T>
    {
        public T Id { get; set; }
        public required string Title { get; set; }
        public int DangerLevel{get;set;}
    }
}