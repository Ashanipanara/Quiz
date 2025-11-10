namespace Quiz
{

    public class CommonVariable
    {
        private static IHttpContextAccessor httpContextAccessor;

        static CommonVariable()
        {
            httpContextAccessor = new HttpContextAccessor();
        }
        public static int? UserID()
        {
            int? UserID = null;

            if (httpContextAccessor.HttpContext.Session.GetString("UserID") != null)
            {
                UserID = Convert.ToInt32(httpContextAccessor.HttpContext.Session.GetString("UserID").ToString());
            }

            return UserID;
        }

        public static string? UserName()
        {
            string? UserName = null;

            if (httpContextAccessor.HttpContext.Session.GetString("UserName") != null)
            {
                UserName = httpContextAccessor.HttpContext.Session.GetString("UserName").ToString();
            }
            return UserName;
        }


    }
}
