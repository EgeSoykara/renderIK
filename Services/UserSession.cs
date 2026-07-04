using IK.Web.Models;

namespace IK.Web.Services;

public class UserSession
{
    public StaticLoginUser? CurrentUser { get; private set; }
    public Employee? CurrentEmployee { get; private set; }

    public void Login(StaticLoginUser user, Employee employee)
    {
        CurrentUser = user;
        CurrentEmployee = employee;
    }

    public void Logout()
    {
        CurrentUser = null;
        CurrentEmployee = null;
    }
}
