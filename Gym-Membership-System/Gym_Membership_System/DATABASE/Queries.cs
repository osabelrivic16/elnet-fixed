    using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using MySql.Data.MySqlClient;
using Mysqlx.Notice;

public class Queries{

    private SQLConnect conn;

    public Queries(){
        conn = new SQLConnect();
    }

    public List<MemberInfo> ReadMemberInfo(){ /*This is for showing what is in the database*/  
        using MySqlConnection Connection = conn.connectSql(); //.open() is already called in connectSql()
        List<MemberInfo> members = new List<MemberInfo>();
        
        try{

            string Query = "SELECT * FROM memberdb"; //Creating a query to select all data from the table
            using MySqlCommand Cmd = new MySqlCommand(Query, Connection); //Creating a command to execute the query
            using MySqlDataReader Reader = Cmd.ExecuteReader(); //Executing the command and storing the result in a reader

            if(!Reader.HasRows){
                Console.WriteLine("❌ No data found! (Personal Info)");
            } else {
                while(Reader.Read()){
                    MemberInfo member = new MemberInfo
                    (
                        Convert.ToInt32(Reader["MemberID"]),
                        Reader["FirstName"].ToString(),
                        Reader["MiddleName"].ToString(),
                        Reader["LastName"].ToString(),
                        Enum.Parse<MemberInfo.EnumGender>(Reader["Gender"].ToString()),
                        Convert.ToDateTime(Reader["BirthDate"]),
                        Reader["ContactNum"].ToString(),
                        Reader["EmailAdd"].ToString(),
                        Reader["MedCondition"].ToString(),
                        Reader["FitnessGoal"].ToString(),
                        Reader["WorkoutType"].ToString(),
                        Enum.Parse<MemberInfo.ENUMMembershipType>(Reader["MembershipType"].ToString()),
                        Enum.Parse<MemberInfo.ENUMMembershipPlan>(Reader["MembershipPlan"].ToString())
                    );
                    members.Add(member);
                }
            }
            
            return members;

        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            return null; // Return null in case of error
        } finally {
            Connection.Dispose(); // Ensure the connection is closed
        }

    }

    public List<RecordsLogs> ReadLogs(){ //Reads the Logs in database and returns them as a list
        using MySqlConnection Connection = conn.connectSql(); //.open() is already called in connectSql()
        List<RecordsLogs> logs = new List<RecordsLogs>();
        
        try{

            string Query = "SELECT * FROM logs"; //Creating a query to select all data from the table
            using MySqlCommand Cmd = new MySqlCommand(Query, Connection); //Creating a command to execute the query
            using MySqlDataReader Reader = Cmd.ExecuteReader(); //Executing the command and storing the result in a reader

            if(!Reader.HasRows){
                Console.WriteLine("❌ No data found! (Logs)");
            } else {
                while(Reader.Read()){
                    RecordsLogs log = new RecordsLogs
                    {
                        UpdateType = Enum.Parse<RecordsLogs.ENUMUpdateType>(Reader["UpdateType"].ToString()),
                        MemberID = Convert.ToInt32(Reader["MemberID"]),
                        Date = Convert.ToDateTime(Reader["Date"]),
                        Info = Reader["Info"].ToString()
                    };
                    logs.Add(log);
                }
            }

        return logs; // Return the list of logs
        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            return null; // Return null in case of error
        } finally {
            Connection.Dispose(); // Ensure the connection is closed
        }

    }

    public List<Login> ShowLogin(){
        using MySqlConnection Connection = conn.connectSql();
        List<Login> logins = new List<Login>();

        try{
            string Query = "SELECT * FROM login";
            using MySqlCommand Cmd = new MySqlCommand(Query, Connection); //Creating a command to execute the query
            using MySqlDataReader Reader = Cmd.ExecuteReader(); //Executing the command and storing the result in a reader

            if(!Reader.HasRows){
                Console.WriteLine("❌ No data found! (Login)");
            } else {
                while(Reader.Read()){
                    Login login = new Login(
                        Convert.ToInt32(Reader["LoginID"]),
                        Reader["UserName"].ToString(),
                        Reader["Password"].ToString(),
                        Enum.Parse<Login.ENUMRole>(Reader["Role"].ToString())
                    );
                    logins.Add(login);
                }
            }

        return logins; // Return the list of logins

        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            return null; // Return null in case of error    
        } finally {
            Connection.Dispose(); // Ensure the connection is closed
        }

    }

    public Boolean RegisterStaff(Login info){ ///This is for registering a new staff to the database using the personal info, health fitness info, and membership details
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction();// Start a transaction
        
        try{

            string query = @"INSERT INTO login(
                                            UserName, Password, Role) 
                                         VALUES (
                                            @UserName, @Password, @Role)";

            using MySqlCommand cmd = new MySqlCommand(query, connection, transaction);
            cmd.Parameters.AddWithValue("@UserName", info.UserName);
            cmd.Parameters.AddWithValue("@Password", info.Password);
            cmd.Parameters.AddWithValue("@Role", info.Role.ToString());
            cmd.ExecuteNonQuery();

            transaction.Commit(); // Commit the transaction
            return true;

        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Dispose(); // Ensure the connection is closed
        }
    }
    
    public Boolean Register(MemberInfo info){///This is for registering a new member to the database using the personal info, health fitness info, and membership details  
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction();// Start a transaction
        
        try{

            string query = @"INSERT INTO memberdb(
                                FirstName, MiddleName, LastName, Gender, BirthDate, 
                                ContactNum, EmailAdd, MedCondition, FitnessGoal, 
                                WorkoutType, MembershipType, MembershipPlan) 
                             VALUES (
                                @FirstName, @MiddleName, @LastName, @Gender, @BirthDate, 
                                @ContactNum, @EmailAdd, @MedCondition, @FitnessGoal, 
                                @WorkoutType, @MembershipType, @MembershipPlan)";

            using MySqlCommand cmd = new MySqlCommand(query, connection, transaction);
            cmd.Parameters.AddWithValue("@FirstName", info.FirstName);
            cmd.Parameters.AddWithValue("@MiddleName", info.MiddleName);
            cmd.Parameters.AddWithValue("@LastName", info.LastName);
            cmd.Parameters.AddWithValue("@Gender", info.Gender.ToString());
            cmd.Parameters.AddWithValue("@BirthDate", info.BirthDate);
            cmd.Parameters.AddWithValue("@ContactNum", info.ContactNumber);
            cmd.Parameters.AddWithValue("@EmailAdd", info.EmailAddress);
            cmd.Parameters.AddWithValue("@MedCondition", info.MedicalConditions);
            cmd.Parameters.AddWithValue("@FitnessGoal", info.FitnessGoals);
            cmd.Parameters.AddWithValue("@WorkoutType", info.PreferredWorkoutType);
            cmd.Parameters.AddWithValue("@MembershipType", info.MembershipType.ToString());
            cmd.Parameters.AddWithValue("@MembershipPlan", info.MembershipPlan.ToString());
            cmd.ExecuteNonQuery();

            Logs(new RecordsLogs(RecordsLogs.ENUMUpdateType.REGISTERED, 0, info.MedicalConditions != null?"Has Med Condition":""));
            transaction.Commit(); // Commit the transaction
            return true;

        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine("StackTrace: " + ex.StackTrace);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Dispose(); // Ensure the connection is closed
        }
    }

    public Boolean Delete(int memberID){ ///This is for deleting a member from the database using the member ID (integer)
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction(); // Start a transaction
        
        try{

            string query = "DELETE FROM memberdb WHERE MemberID = @MemberID";
            using MySqlCommand cmd = new MySqlCommand(query, connection, transaction);
            cmd.Parameters.AddWithValue("@MemberID", memberID);
            int rowsAffected = cmd.ExecuteNonQuery();

            if(rowsAffected > 0){
                transaction.Commit(); // Commit the transaction
                Console.WriteLine("✅ Member deleted successfully!");
                Logs(new RecordsLogs(RecordsLogs.ENUMUpdateType.REMOVED, memberID, "Removed a member"));    
                return true;
            }

            Console.WriteLine("❌ Member not found!");
            transaction.Rollback(); // Rollback the transaction if no rows are affected
            return false;

        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Dispose(); // Ensure the connection is closed
        }
    }

    public Boolean Update(int memberID, MemberInfo info){//Update only ContactNum, EmailAdd, MedCondition, FitnessGoal, WorkoutType, MembershipType, MembershipPlan 
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction(); // Start a transaction

        try{

            string msg = "";
            List<string> updateFields = new List<string>();

            using MySqlConnection connct = conn.connectSql();
            string Query = $"SELECT * FROM memberdb WHere MemberID = {memberID}";   
            using MySqlCommand Cmd = new MySqlCommand(Query, connct);
            using MySqlDataReader Reader = Cmd.ExecuteReader(); 
            Reader.Read();

            if (!string.IsNullOrEmpty(info.ContactNumber) && !info.ContactNumber.Equals(Reader["ContactNum"])){ 
                updateFields.Add("ContactNum = @ContactNum");
                    msg += $"update Contact Number from {Reader["ContactNum"]} to {info.ContactNumber},";
            }

            if (!string.IsNullOrEmpty(info.EmailAddress) && !info.EmailAddress.Equals(Reader["EmailAdd"])){
                updateFields.Add("EmailAdd = @EmailAdd");
                    msg += $"update Email Addess from {Reader["EmailAdd"]} to {info.EmailAddress},";
            }

            if (!string.IsNullOrEmpty(info.MedicalConditions) && !info.MedicalConditions.Equals(Reader["MedCondition"])){ 
                updateFields.Add("MedCondition = @MedCondition");
                    msg += $"update Medical Condition from {Reader["MedCondition"]} to {info.MedicalConditions},";
            }

            if (!string.IsNullOrEmpty(info.FitnessGoals) && !info.FitnessGoals.Equals(Reader["FitnessGoal"])){
                updateFields.Add("FitnessGoal = @FitnessGoal");
                    msg += $"update Fitness Goals from {Reader["FitnessGoal"]} to {info.FitnessGoals},"; 
            }

            if (!string.IsNullOrEmpty(info.PreferredWorkoutType) && !info.PreferredWorkoutType.Equals(Reader["WorkoutType"])){
                updateFields.Add("WorkoutType = @WorkoutType");
                    msg += $"update Workout Type from {Reader["WorkoutType"]} to {info.PreferredWorkoutType},";
            }

            if (info.MembershipType != null && !info.MembershipType.Equals(Reader["MembershipType"])){
                updateFields.Add("MembershipType = @MembershipType");
                    msg += $"update Membership Type from {Reader["MembershipType"]} to {info.MembershipType},";
            }

            if (info.MembershipPlan != null && !info.MembershipPlan.Equals(Reader["MembershipPlan"])){ 
                updateFields.Add("MembershipPlan = @MembershipPlan");
                    msg += $"update memberhip Plan from {Reader["MembershipPlan"]} to {info.MembershipPlan},";
            }

            connct.Close();

            if (updateFields.Count == 0){
                Console.WriteLine("❌ No fields to update!");
                return false;
            }

            string query = $"UPDATE memberdb SET {string.Join(", ", updateFields)} WHERE MemberID = @MemberID";

            using MySqlCommand cmd = new MySqlCommand(query, connection, transaction);
            if (!string.IsNullOrEmpty(info.ContactNumber)) cmd.Parameters.AddWithValue("@ContactNum", info.ContactNumber);
            if (!string.IsNullOrEmpty(info.EmailAddress)) cmd.Parameters.AddWithValue("@EmailAdd", info.EmailAddress);
            if (!string.IsNullOrEmpty(info.MedicalConditions)) cmd.Parameters.AddWithValue("@MedCondition", info.MedicalConditions);
            if (info.FitnessGoals != null) cmd.Parameters.AddWithValue("@FitnessGoal", info.FitnessGoals.ToString());
            if (info.PreferredWorkoutType != null) cmd.Parameters.AddWithValue("@WorkoutType", info.PreferredWorkoutType.ToString());
            if (info.MembershipType != null) cmd.Parameters.AddWithValue("@MembershipType", info.MembershipType.ToString());
            if (info.MembershipPlan != null) cmd.Parameters.AddWithValue("@MembershipPlan", info.MembershipPlan.ToString());
            cmd.Parameters.AddWithValue("@MemberID", memberID);

            int rowsAffected = cmd.ExecuteNonQuery();
            if (rowsAffected > 0){
                transaction.Commit(); // Commit the transaction
                Console.WriteLine("✅ Member updated successfully!");
            } else{
                Console.WriteLine("❌ Member not found!");
                transaction.Rollback(); // Rollback the transaction if no rows are affected
            }
            Logs(new RecordsLogs(RecordsLogs.ENUMUpdateType.UPDATE, memberID, msg));
            return true; // Placeholder for update logic

        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Dispose();
        }
    }

    public Boolean LogIn(int memberID){//Di pa SURE sa feature
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction(); // Start a transaction

        try{
            
            string query = "SELECT MemberID FROM memberdb";
            using MySqlCommand Cmd = new MySqlCommand(query, connection, transaction);
            using MySqlDataReader Reader = Cmd.ExecuteReader(); 
            while(Reader.Read()){
                if(memberID.Equals(Reader["MemberID"])){
                    Console.WriteLine("Member login successfully!");
                    Logs(new(RecordsLogs.ENUMUpdateType.LOGIN, memberID, "Member is loged in!"));
                    transaction.Commit();
                    return true;
                }
            }

            Console.WriteLine("MemberID not found!");
            return false;

        } catch (Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Dispose();
        }
    }

    public Boolean Logs(RecordsLogs rec){//Metho for recording the logs for data gathering purposes
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction();// Start a transaction

        try{

            string quesry = "SELECT MAX(MemberID) FROM memberdb";
            using MySqlCommand cmd = new MySqlCommand(quesry, connection, transaction);
            int ID = Convert.ToInt32(cmd.ExecuteScalar());

            if(rec.MemberID != 0) ID = (int)rec.MemberID;

            string LogsQuery = @"INSERT INTO logs(UpdateType, MemberID, Date, Info)
                                VALUES (
                                @UpdateType, @MemberID, @Date, @Info)";

            using MySqlCommand Logscmd = new MySqlCommand(LogsQuery, connection, transaction);
            Logscmd.Parameters.AddWithValue("@UpdateType", rec.UpdateType.ToString());
            Logscmd.Parameters.AddWithValue(@"MemberID", ID); //asa mani kwaon nako?
            Logscmd.Parameters.AddWithValue(@"Date", rec.Date);
            Logscmd.Parameters.AddWithValue(@"Info", rec.Info);
            Logscmd.ExecuteNonQuery();

            transaction.Commit();
            return true;
        } catch(Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Dispose(); // Ensure the connection is closed
        }
    }

    //!!!!!!! Wipes all records from the memberdb table. !!!!!!!!!
    public Boolean GoodBye(){
        using MySqlConnection connection = conn.connectSql(); //.open() is already called in connectSql()
        using MySqlTransaction transaction = connection.BeginTransaction(); // Start a transaction

        try{

            string query = "DELETE FROM memberdb";
            using MySqlCommand cmd = new MySqlCommand(query, connection, transaction);
            int memrowsAffected = cmd.ExecuteNonQuery();

            string log = "DELETE FROM logs";
            using MySqlCommand com = new MySqlCommand(log, connection, transaction);
            int logrowsAffected = com.ExecuteNonQuery();

            if (memrowsAffected > 0 && logrowsAffected > 0){
                transaction.Commit(); // Commit the transaction
                Console.WriteLine($"✅ All records deleted successfully! Member DB Rows affected: {memrowsAffected}, Logs Rows affected: {logrowsAffected}");
                return true;
            } else{
                Console.WriteLine("❌ No records found to delete!");
                transaction.Rollback(); // Rollback the transaction if no rows are affected
                return false;
            }

        } catch (Exception ex){
            Console.WriteLine("Error: " + ex.Message);
            transaction.Rollback(); // Rollback the transaction in case of error
            return false;
        } finally {
            connection.Close(); // Ensure the connection is closed
        }
    }
}