# AgriConnect

AgriConnect contains an ASP.NET Core API (`AgriConnect`) and an MVC web client (`AgriConnect.Web`) for farmer supply requests, officer verification, and supplier quotations.

## Sign-in and roles

The web client uses ASP.NET Core Identity with accounts and roles stored in the `AgriConnectDb` SQL Server LocalDB database. Its first startup applies the Identity migration and creates the four application roles. Passwords are hashed by Identity; no account passwords belong in source control. The web client and API share a protected authentication cookie and Data Protection key ring, so the API enforces the same roles as the UI. The web client forwards only that authentication cookie to the configured HTTPS API.

### Configure the first Administrator

Public registration is limited to Farmer and Supplier accounts. Set the initial Administrator credentials locally with .NET user secrets before starting the web client:

```powershell
cd AgriConnect.Web
dotnet user-secrets init
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com"
dotnet user-secrets set "BootstrapAdmin:Password" "Choose-a-unique-strong-password!"
```

Choose a unique password; do not use the example. Alternatively, configure `BootstrapAdmin__Email` and `BootstrapAdmin__Password` as environment variables in a trusted deployment environment. The bootstrap credentials are used to create the configured Administrator account and assign it the Administrator role; they are never stored in this repository. If no bootstrap credentials are configured, the application creates roles but no Administrator account. The web client and API must run as the same OS user locally so they can read the same Data Protection key ring. In deployments with separate hosts or containers, set `DataProtection__KeyRingPath` to a protected shared key-ring location and keep it consistent between both apps.

Start the API and web client from Visual Studio (or run each project). Browse to `https://localhost:7048/Account/Login` and sign in with the configured Administrator email and password. From **Create Staff Account**, the Administrator can create Officer and additional Administrator accounts and give each person their credentials securely.

### Create and switch users

- Use **Register** or `/Account/Register` to create a Farmer or Supplier account.
- Signing in redirects Farmer to `/Farmer/Index`, Supplier to `/Supplier/Index`, Officer to `/Officer/Verifications`, and Administrator to **Create Staff Account**.
- Use **Sign Out** in the top navigation before signing in as another role.
- The Farmer, Officer, Supplier, and staff-account pages require their corresponding role; their API operations enforce those roles as well. Farmer requests and supplier quotations are associated with the signed-in account rather than an ID entered in the form. An account cannot choose Officer or Administrator during public registration.

Each developer's local User Secrets are not shared by Git. To use the same local setup, each developer must configure their own bootstrap credentials. Account rows are database data and are not committed. Staff credentials should be sent to each colleague privately, never committed or shared in Git.

## Local endpoints

- Web client: `https://localhost:7048`
- Main API: `https://localhost:7283`
- Officer API: `https://localhost:7263`

The Officer API uses the shared AgriConnect database and authentication cookie. Officers and Administrators can review crop listings using:

- `GET /api/officer/croplistings/pending`
- `GET /api/officer/croplistings/{id}`
- `PUT /api/officer/croplistings/{id}/approve`
- `PUT /api/officer/croplistings/{id}/reject`

Apply the crop review status migration before running the Officer API:

```powershell
dotnet ef database update --context AgriConnectDbContext --project AgriConnect
```

The web client's API URL and SQL Server connection string can be overridden with ASP.NET Core configuration/environment variables. For example, `ApiSettings__BaseUrl` overrides the API base URL.
