namespace DatabaseCommandPattern
{
    public class DbCommand
    {
        private readonly DbConnection _connection;

        public string Instruction { get; }


        public DbCommand(DbConnection connection, string instruction)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));
            if (string.IsNullOrWhiteSpace(instruction))
                throw new ArgumentNullException(nameof(instruction));

            _connection = connection;
            Instruction = instruction;


        }


        public void Execute()
        {
            _connection.Open();
            Console.WriteLine(Instruction);
            _connection.Close();
        }
    }
}