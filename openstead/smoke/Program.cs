using Supabase;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

var client = new Client(
    Environment.GetEnvironmentVariable("OPENSTEAD_URL")!,
    Environment.GetEnvironmentVariable("OPENSTEAD_PUBLISHABLE_KEY")!);
await client.InitializeAsync();
var reply = await client.From<Fixture>().Limit(2).Get();
if (reply.Models.Count != 1 || reply.Models[0].Id != 27 ||
    reply.Models[0].Marker != "studio-sdk-isolated")
{
    throw new InvalidOperationException("Unexpected Openstead Studio fixture");
}

Console.WriteLine(".NET SDK read the expected Openstead Studio fixture");

[Table("openstead_connect_sdk_probe")]
public class Fixture : BaseModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("marker")]
    public string Marker { get; set; } = "";
}
