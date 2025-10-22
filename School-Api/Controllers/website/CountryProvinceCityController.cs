using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using Microsoft.Extensions.Caching.Memory;

namespace SchoolApi.Controllers.Website
{
    [ApiController]
    [Route("api/[controller]")]
    //RoutePrefix("api/CountryProvinceCity")]
    public class CountryProvinceCityController : BaseApiController<CountryProvinceCity>
    {
        private readonly IMemoryCache _cache;
        public CountryProvinceCityController(ICrudEntityService<CountryProvinceCity> tempService, ICrudEntityService<User> userService,  ICrudEntityService<BranchUser> branchService,ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchService, userService, logServiceService, httpContextAccessor, cache) 
        {
            _cache = cache;
        }

        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        public ActionResult GetSelectOptions(
              [FromServices] ICrudEntityService<CountryProvinceCity> provinceCityService
          )
        {
            const string cacheKey = "CountryProvinceCityOption";
            if (_cache.TryGetValue(cacheKey, out object cachedData))
            {
                return Ok(cachedData);
            }


            var provices = provinceCityService
                .Get(d => d.IsActive && d.Type == CountryProviceCityType.Provice, o => o.OrderBy(oo => oo.Priority), "").Select(s => new
                {
                    s.Id,
                    s.Title,
                    TitleRisk = $"{s.Title}(Risk:{(int)s.DangerLevel})",
                    s.Description,
                    s.ParentId,
                    s.IsActive,
                    s.DangerLevel,
                    s.Priority,
                    s.Type,
                })
                .ToList();
            var cities = provinceCityService
                .Get(d => d.IsActive && d.Type == CountryProviceCityType.City, o => o.OrderBy(oo => oo.Title), "")
                .ToList();
            var countries = provinceCityService
                .Get(d => d.IsActive && d.Type == CountryProviceCityType.Country, o => o.OrderBy(oo => oo.Title), "")
                .ToList();
            
            var result = new
            {
                Province = provices,
                City = cities,
                Country = countries,
            };

            cachedData = result;
            // تنظیمات کش
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5)); // کش برای ۵ دقیقه
            // ذخیره داده در کش
            _cache.Set(cacheKey, cachedData, cacheEntryOptions);
            return Ok(result);
        }



        [HttpGet]
        [Route("GetInclude"), ActionName("GetInclude")]
        public  ActionResult GetInclude()
        {
            var result = GetIncludeFilterOrderInclude(null, null, "");
            return Ok(result);
        }

        [HttpGet]
        [Route("getCountry"), ActionName("getCountry")]
        public  ActionResult getCountry()
        {
            Func<IQueryable<CountryProvinceCity>, IOrderedQueryable<CountryProvinceCity>> orderby = (d) => d.OrderBy(c => c.Priority);
            var result = GetIncludeFilterOrderInclude(d=>d.Type == CountryProviceCityType.Country && d.Id==1 && d.IsActive, orderby, "");
            return Ok(result);
        }

        [HttpGet]
        [Route("getProvince"), ActionName("getProvince")]
        public  ActionResult getProvince()
        {
            Func<IQueryable<CountryProvinceCity>, IOrderedQueryable<CountryProvinceCity>> orderby = (d) => d.OrderBy(c => c.Priority);
            var result = GetIncludeFilterOrderInclude(d=>d.Type == CountryProviceCityType.Provice && d.IsActive, orderby, "");
            return Ok(result);
        }


        [HttpGet]
        [Route("getZone"), ActionName("getZone")]
        public ActionResult getZone()
        {
            Func<IQueryable<CountryProvinceCity>, IOrderedQueryable<CountryProvinceCity>> orderby = (d) => d.OrderBy(c => c.Priority);
            var result = GetIncludeFilterOrderInclude(d => d.Type == CountryProviceCityType.Zone && d.IsActive, orderby, "");
            return Ok(result);
        }

        [HttpGet]
        [Route("getCity"), ActionName("getCity")]
        public  ActionResult getCity()
        {
            
            Func<IQueryable<CountryProvinceCity>, IOrderedQueryable<CountryProvinceCity>> orderby = (d) => d.OrderBy(c => c.Priority);
            var result = GetIncludeFilterOrderInclude(d=>d.Type == CountryProviceCityType.City && d.IsActive, orderby, "");
            return Ok(result);
        }
    }
}