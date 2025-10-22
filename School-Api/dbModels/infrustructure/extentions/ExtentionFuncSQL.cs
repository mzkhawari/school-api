
namespace SchoolApi.dbModels.infrustructure.extentions
{
    public static class ExtentionFuncSQL
    {
        public static Exception InnerExceptionHandle(this Exception exception)
        {
            if (exception.InnerException != null)
                return InnerExceptionHandle(exception.InnerException);
            else
            {
                return exception;
            }
        }

        public static Exception TranslateExceptionHandle(this Exception exception)
        {
            var message = exception.Message;

            try
            {
                throw (exception);
            }
            catch (Exception exSql)
            {
                // switch (exSql.)
                // {
                //     case 2627:
                //         message = UniqueIndexError(exSql);
                //         break;
                //     case 547:
                //         message = ForeignKeyError(exSql);  // Constraint check violation
                //         break;
                //     case 2601:
                //         message = UniqueIndexError(exSql);
                //         break;                            
                //     default:
                //         message = exSql.Message;
                //         break;
                // }
                return exSql;
            }
            
            //return new Exception(message);
        }


        private static string UniqueIndexError(Exception exSql)
        {
            var message = "";
            // for (int i = 0; i < exSql.Count; i++)
            // {
            //     if (exSql.Message.Contains("IX_Person_DeviceCodeId"))
            //         message = "مقدار کد در دستگاه برای پرسنل نمی تواند تکراری باشد";
            //     if (exSql.Message.Contains("IX_Person_Email"))
            //         message = "مقدار ایمیل برای پرسنل نمی تواند تکراری باشد";
            //     if (exSql.Message.Contains("IX_Person_NationalCode"))
            //         message = "مقدار کد ملی برای پرسنل نمی تواند تکراری باشد";
            //     if (exSql.Message.Contains("IX_Person_PersonCode"))
            //         message = "مقدار کد پرسنلی برای پرسنل نمی تواند تکراری باشد";
            //     if (exSql.Message.Contains("IX_Person_UserName"))
            //         message = "مقدار نام عبور برای پرسنل نمی تواند تکراری باشد";


            //     if (exSql.Message.Contains("IX_Device_IP"))
            //         message = "مقدار آی پی، نمی تواند تکراری باشد";

            //     if (exSql.Message.Contains("IX_DataRecord_DeviceDataRaw"))
            //         message = "مقدار رکورد نمی تواند تکراری باشد";

            //     if (exSql.Message.Contains("IX_PersonGroup_Code"))
            //         message = "مقدار کد گروه نمی تواند تکراری باشد";

            //     if (exSql.Message.Contains("IX_Shift_Code"))
            //         message = "مقدار کد شیفت نمی تواند تکراری باشد";

            // }
            return message;
        }

        private static string ForeignKeyError(Exception exSql)
        {
            var message = "این رکورد بخاطر ارتباط با سایر بخش ها امکان حذف وجود ندارد";
            
            return message;
        }

        private static string DuplicatedError(Exception exSql)
        {
            var message = "امکان ثبت رکورد  تکراری وجود ندارد";
            return message;
        }

    }
}
