using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.dbModels.infrustructure.extentions;

namespace SchoolApi.dtoModel
{
    public class ReportSearchTreasury
    {

        public string? dateFromStr { get; set; }
        public string? dateToStr { get; set; }
        public int BranchId{get;set;}
        private DateTime? _dateFrom;
        private DateTime? _dateTo;
        public int? YearId{get;set;}
        public int CurrencyFromId { get; set; }
        public int? FinanceYearId{get;set;}
        public ReportTypePeriod PartYearId{get;set;} //0 = By date ,1,2,3,4,5,6,7,8,9,10,11,12 = Mounths ,  21,22,23,24= seaeons, 31,32 =semi year , 41 = full Year 
        public string PartYearType{
            get{ 
                if((int)PartYearId >0 && (int)PartYearId <=12)
                    return "ماهوار";
                else if((int)PartYearId >20 && (int)PartYearId <=24)
                    return "ربع وار";
                else if((int)PartYearId >30 && (int)PartYearId <=32)
                    return "نیم سال وار";
                else if(PartYearId == ReportTypePeriod.YearFullth)
                    return "سالانه";
                else    
                    return "براساس تاریخ";
             }
            set{}
        }

        public DateTime? DateFromPrev{get{       
            if(DateFrom != null && DateTo != null){
                var days = (DateTo.Value - DateFrom.Value).TotalDays + 1;
                return DateFrom.Value.AddDays(-days);
                //return new DateTime(2024,1,1);
            }
                return null;
        }}
        public DateTime? DateToPrev{get{ return DateFrom !=null ? DateFrom.Value.AddDays(-1) : null; } }

        public DateTime? DateFrom{
            get{
                switch(PartYearId){
                    case ReportTypePeriod.Mounth1th:
                        return $"{YearId}/01/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth2th:
                        return $"{YearId}/02/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth3th:
                        return $"{YearId}/03/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth4th:
                        return $"{YearId}/04/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth5th:
                        return $"{YearId}/05/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth6th:
                        return $"{YearId}/06/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth7th:
                        return $"{YearId}/07/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth8th:
                        return $"{YearId}/08/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth9th:
                        return $"{YearId}/09/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth10th:
                        return $"{YearId}/10/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth11th:
                        return $"{YearId}/11/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth12th:
                        return $"{YearId}/12/01".ConvertPersianToGorgian();

                    case ReportTypePeriod.Season1th:
                        return $"{YearId}/01/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Season2th:
                        return $"{YearId}/04/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Season3th:
                        return $"{YearId}/07/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Season4th:
                        return $"{YearId}/10/01".ConvertPersianToGorgian();

                    case ReportTypePeriod.Semi1th:
                        return $"{YearId}/01/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.Semi2th:
                        return $"{YearId}/07/01".ConvertPersianToGorgian();
                    case ReportTypePeriod.YearFullth:
                        return $"{YearId}/01/01".ConvertPersianToGorgian();
                    default:
                        return _dateFrom;
                }
            }
            set{
                _dateFrom = value;
            }
        }
        public DateTime? DateTo{get{
                switch(PartYearId){
                    case ReportTypePeriod.Mounth1th:
                        return $"{YearId}/01/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth2th:
                        return $"{YearId}/02/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth3th:
                        return $"{YearId}/03/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth4th:
                        return $"{YearId}/04/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth5th:
                        return $"{YearId}/05/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth6th:
                        return $"{YearId}/06/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth7th:
                        return $"{YearId}/07/30".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth8th:
                        return $"{YearId}/08/30".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth9th:
                        return $"{YearId}/09/30".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth10th:
                        return $"{YearId}/10/30".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth11th:
                        return $"{YearId}/11/30".ConvertPersianToGorgian();
                    case ReportTypePeriod.Mounth12th:
                        return $"{YearId}/12/29".ConvertPersianToGorgian();

                    case ReportTypePeriod.Season1th:
                        return $"{YearId}/03/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Season2th:
                        return $"{YearId}/06/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Season3th:
                        return $"{YearId}/09/30".ConvertPersianToGorgian();
                    case ReportTypePeriod.Season4th:
                        return $"{YearId}/12/29".ConvertPersianToGorgian();

                    case ReportTypePeriod.Semi1th:
                        return $"{YearId}/06/31".ConvertPersianToGorgian();
                    case ReportTypePeriod.Semi2th:
                        return $"{YearId}/12/29".ConvertPersianToGorgian();
                    case ReportTypePeriod.YearFullth:
                        return $"{YearId}/12/29".ConvertPersianToGorgian();
                    default:
                        return _dateTo;
                }
            }
            set{
                _dateTo = value;
            }
        }

    }
}