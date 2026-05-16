public class RecordsLogs
{
    public ENUMUpdateType UpdateType { get; set; }
    public int? MemberID { get; set; }
    public DateTime Date { get; set; }
    public string? Info { get; set; }

    public enum ENUMUpdateType
    { //ENUM('UPDATE', 'REGISTERED', 'REMOVED', 'LOGIN', 'LOGOUT', 'RENEWAL', 'OTHERS', 'NONE')
        UPDATE,
        REGISTERED,
        REMOVED,
        RENEWAL,
        LOGIN,
        LOGOUT,
        OTHERS,
        NONE

    }

    public RecordsLogs()
    {
        UpdateType = ENUMUpdateType.NONE;
        MemberID = null;
        Date = DateTime.Now;
        Info = null;
    }

    public RecordsLogs(ENUMUpdateType UpdateType, int MemberID, string info)
    {   
        this.UpdateType = UpdateType;
        this.MemberID = MemberID;
        Date = DateTime.Now;
        this.Info = info;
    }

    public override string ToString()
    {
        return $"Records & Logs\n" +
               $"Update Type: {UpdateType}\n" +
               $"Member ID: {MemberID}\n" +
               $"Date & Time: {Date}\n" +
               $"Info: {Info}";
    }
}