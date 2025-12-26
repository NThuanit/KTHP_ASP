using System.Web;
using System.Web.Mvc;

namespace NguyenBaThuan_2022603360
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
