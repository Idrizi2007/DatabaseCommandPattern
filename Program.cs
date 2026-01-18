namespace DatabaseCommandPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            DbCommand dbcommand = new DbCommand(new SqlConnection("Server=localhost;Database=Test;"), "Open");
            dbcommand.Execute();
            
        }
    }
}