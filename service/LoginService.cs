class LoginService
{
    public bool Login(User user)
    {
        if(user.username != "" && user.password != "")
        {
            return true;
        } else
        {
            return false;
        }
    }
}