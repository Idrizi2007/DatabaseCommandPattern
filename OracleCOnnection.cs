namespace DatabaseCommandPattern
{
    public class OracleConnection : DbConnection 
    {
        public OracleConnection(string connectionstring) :base(connectionstring)
        {
            
        }

        public override void Open()
        {
            Console.WriteLine("Open to: " + ConnectionString);
        }

        public override void Close()
        {
            Console.WriteLine("Close to: " + ConnectionString);
        }
    }

}