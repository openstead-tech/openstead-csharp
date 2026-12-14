# Connect .NET and C# to Openstead Studio

Copy the **Project URL** and **publishable or anon key** from Studio’s Connect dialog. Use the project gateway URL, with no `/rest/v1` suffix. Keep service-role keys out of browser, mobile, and agent configurations.

Local preview gateway URLs only work on the Studio host. Use a host-side client during local development and a reachable HTTPS project URL for remote devices or deployed apps. Local browser apps may use loopback development origins.

Install the `Supabase` NuGet package.

```csharp
var client = new Supabase.Client(projectUrl, publishableKey);
await client.InitializeAsync();
```

Replace `example` in sample queries with a table your project exposes and permits through RLS.

## Local smoke check

Load the [disposable test fixture](https://github.com/openstead-tech/studio-mcp/blob/studio-local-connect-smoke/openstead/sdk-smoke-fixture.sql) in Studio. Set `OPENSTEAD_URL` and `OPENSTEAD_PUBLISHABLE_KEY` (the legacy anon key is also supported) to that project's Connect values. From the `openstead` directory run:

```sh
dotnet run --project smoke
```

The check reads one synthetic row through the project gateway under the anonymous role.
