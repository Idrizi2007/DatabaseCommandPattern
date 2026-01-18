namespace DatabaseCommandPattern
{
    public class SqlConnection : DbConnection
    {

        public SqlConnection(string connectionString) : base(connectionString)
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