using System.Web;
using System.Web.Mvc;

namespace QuanLy_CLBSinhVienCNTT
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
