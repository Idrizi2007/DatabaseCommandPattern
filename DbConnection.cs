namespace DatabaseCommandPattern
{
    public abstract class DbConnection
    {
        public string ConnectionString{ get; set; }
        public TimeSpan TimeOut { get; set; }


        public DbConnection(string connecttostring)
        {
            if (connecttostring == null)
                throw new OperationCanceledException("Connection is null");
            ConnectionString = connecttostring;
        }

        public abstract void Open();

        public abstract void Close();
    }
}