public class Login
{
    public int LoginID { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public ENUMRole Role { get; set; }

    public Login(int id, string userName, string password, ENUMRole role)
    {
        LoginID = id;
        UserName = userName;
        Password = password;
        Role = role;
    }

    public override string ToString()
    {
        return $"LoginID: {LoginID}, UserName: {UserName}, Password: {Password}, Role {Role}";
    }

    public enum ENUMRole
    {
        Admin,
        Staff
    }
}