using System.Data;
using System.Data.SQLite;
using System.Security.Cryptography;

namespace CourseRegistrationSystem;
internal static class Database
{
    public static string PathName => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UniversityManagementPortfolio", "university.db");
    private static SQLiteConnection Open()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PathName)!);
        var c = new SQLiteConnection(new SQLiteConnectionStringBuilder { DataSource = PathName, Version = 3, ForeignKeys = true }.ToString());
        c.Open(); return c;
    }
    public static void Initialize()
    {
        using var stream = typeof(Database).Assembly.GetManifestResourceStream("University.schema.sql") ?? throw new InvalidOperationException("Missing schema.");
        using var reader = new StreamReader(stream); Execute(reader.ReadToEnd());
    }
    private static SQLiteCommand Command(SQLiteConnection c, string sql, (string Name, object? Value)[] args)
    {
        var cmd = new SQLiteCommand(sql, c);
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }
    public static int Execute(string sql, params (string, object?)[] args)
    { using var c = Open(); using var cmd = Command(c, sql, args); return cmd.ExecuteNonQuery(); }
    public static DataTable Query(string sql, params (string, object?)[] args)
    { using var c = Open(); using var cmd = Command(c, sql, args); using var a = new SQLiteDataAdapter(cmd); var t = new DataTable(); a.Fill(t); return t; }
    public static long Count(string table) => Convert.ToInt64(Query(table switch { "Students" => "SELECT COUNT(*) FROM Students", "Courses" => "SELECT COUNT(*) FROM Courses", "Registrations" => "SELECT COUNT(*) FROM Registrations", "Users" => "SELECT COUNT(*) FROM Users", _ => throw new ArgumentException() }).Rows[0][0]);
    private static byte[] Hash(string password, byte[] salt) => Rfc2898DeriveBytes.Pbkdf2(password, salt, 600_000, HashAlgorithmName.SHA256, 32);
    public static void CreateAdmin(string user, string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        int n = Execute("INSERT INTO Users(Username,Salt,PasswordHash) SELECT @u,@s,@h WHERE NOT EXISTS(SELECT 1 FROM Users)", ("@u",user), ("@s",Convert.ToBase64String(salt)), ("@h",Convert.ToBase64String(Hash(password,salt))));
        if (n != 1) throw new InvalidOperationException("An administrator already exists.");
    }
    public static bool Authenticate(string user, string password)
    {
        var t = Query("SELECT Salt,PasswordHash FROM Users WHERE Username=@u", ("@u",user));
        if (t.Rows.Count != 1) return false;
        var r = t.Rows[0];
        return CryptographicOperations.FixedTimeEquals(Hash(password,Convert.FromBase64String((string)r[0])),Convert.FromBase64String((string)r[1]));
    }
}
