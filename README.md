<!-- default badges list -->
![](https://img.shields.io/endpoint?url=https://codecentral.devexpress.com/api/v1/VersionRange/390294928/26.2.2%2B)
[![](https://img.shields.io/badge/Open_in_DevExpress_Support_Center-FF7200?style=flat-square&logo=DevExpress&logoColor=white)](https://supportcenter.devexpress.com/ticket/details/T1017576)
[![](https://img.shields.io/badge/📖_How_to_use_DevExpress_Examples-e9f6fc?style=flat-square)](https://docs.devexpress.com/GeneralInformation/403183)
[![](https://img.shields.io/badge/💬_Leave_Feedback-feecdd?style=flat-square)](#does-this-example-address-your-development-requirementsobjectives)
<!-- default badges end -->
# Blazor BI Dashboard - Implement Multi-Tenant Dashboard Architecture using the ASP.NET Core's Identity Authentication System

This example configures the Dashboard component to work in a multi-user environment.

The Dashboard component [processes requests in the Blazor circuit](https://docs.devexpress.com/Dashboard/406269/web-dashboard/integrate-dashboard-component/dashboard-component-for-blazor/process-requests-in-blazor-circuit) (the SignalR connection between the browser and the server). The example uses ASP.NET Core Identity for authentication and Blazor [`AuthenticationStateProvider`](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/authentication-state) to determine the current user. Custom storages and providers rely on the user name to return user-specific dashboards, data sources, connection strings, and database schema.

![Blazor BI Dashboard](web-dashboard-blazor-auth.png)

## Launch the Application

This example is based on the **Blazor Server App** Visual Studio template with the *Authentication Type = 'Individual Accounts'* option (refer to [Secure ASP.NET Core server-side Blazor apps](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/server/)). The example uses the [ASP.NET Core Identity mechanism](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity) for authentication. Follow the steps below to initialize the Identity database and register required user accounts:

1) Run the following Package Manager Console command to apply the `00000000000000_CreateIdentitySchema` migration to the SQL Server LocalDB database (specified in the [appsettings.json](./CS/BlazorAuth/appsettings.json) file):

   ```
   PM> Update-Database
   ```

2) Run the application and register the following accounts (the **Register** link). After you register an account, click **Click here to confirm your account**:

   ```
   Email: admin@gmail.com
   Password: 1*234aB

   Email: user@gmail.com
   Password: 1*234aC

   Email: guest@gmail.com
   Password: 1*234aD
   ```

   The part of the email before `@` determines user rights (see the table below).

## Example Overview

In the [Program.cs](./CS/BlazorAuth/Program.cs) file, the application builder calls the [AddDevExpressBlazorDashboard](https://docs.devexpress.com/Dashboard/DevExpress.DashboardBlazor.StartupExtensions.AddDevExpressBlazorDashboard(Microsoft.Extensions.DependencyInjection.IServiceCollection)) method to allow the Dashboard component to process requests in the Blazor circuit. In this file, you can also find custom storage and provider registration (as scoped services).

The [DashboardUserProvider](./CS/BlazorAuth/Code/DashboardUserProvider.cs) service obtains the current user name from the `AuthenticationStateProvider` ([RevalidatingIdentityAuthenticationStateProvider.cs](./CS/BlazorAuth/Areas/Identity/RevalidatingIdentityAuthenticationStateProvider.cs)). The [MultiTenantDashboardConfigurator](./CS/BlazorAuth/Code/MultiTenantDashboardConfigurator.cs) class and each custom storage and provider obtain the user name from this service.

In [Dashboard.razor](./CS/BlazorAuth/Pages/Dashboard.razor), the `OnInitializedAsync` method specifies the working mode based on the user name.

When the application starts, it displays the [Index](./CS/BlazorAuth/Pages/Index.razor) page where you can select a user (the **Log in** link). The table below lists user IDs and their associated rights used in this example:

| Role  | Dashboard Storage | DataSource Storage | ConnectionString Provider | DBSchema Provider | Working Mode | Create/Edit |
| --- | --- | --- | --- | --- | --- | --- |
| Admin | dashboard1_admin, dashboard2_admin | SqlDataSource, JsonDataSource | Northwind, CarsXtraScheduling | All (Categories, Products, Cars,…) | Designer, Viewer | Yes |
| User | dashboard1_user | SqlDataSource | CarsXtraScheduling | Cars | Designer, Viewer | No |
| Guest | dashboard1_guest | - | - | - | ViewerOnly | - |
| Unauthorized | - | - | - | - | ViewerOnly | - |

## Implementation Details

### Dashboards

Custom dashboard storage allows you to specify which dashboards the user can access, edit, and save. 

**API**: [IEditableDashboardStorage Interface](https://docs.devexpress.com/Dashboard/DevExpress.DashboardWeb.IEditableDashboardStorage) 

**Files to review**: [CustomDashboardStorage.cs](./CS/BlazorAuth/Code/CustomDashboardStorage.cs)

### Data Sources

Custom data source storage allows you to specify which data sources are available to the user. 

**API**: [IDataSourceStorage Interface](https://docs.devexpress.com/Dashboard/DevExpress.DashboardWeb.IDataSourceStorage) 

**Files to review**: [CustomDataSourceStorage.cs](./CS/BlazorAuth/Code/CustomDataSourceStorage.cs)

### Data Source Schema

A custom data source schema provider allows you to filter the data source for different users to show only a part of the data source.

**API**: [DBSchemaProviderEx Class](https://docs.devexpress.com/CoreLibraries/DevExpress.DataAccess.Sql.DBSchemaProviderEx)

**Files to review**: [CustomDBSchemaProvider.cs](./CS/BlazorAuth/Code/CustomDBSchemaProvider.cs)

### Connection Strings

A custom connection string provider allows you to specify connection strings depending on the user's access rights.

**API**: [IDataSourceWizardConnectionStringsProvider Interface](https://docs.devexpress.com/CoreLibraries/DevExpress.DataAccess.Web.IDataSourceWizardConnectionStringsProvider) 

**Files to review**: [CustomConnectionStringProvider.cs](./CS/BlazorAuth/Code/CustomConnectionStringProvider.cs)

### Working Mode

Guests and unauthorized users view dashboards in `ViewerOnly` mode: [Dashboard.razor](./CS/BlazorAuth/Pages/Dashboard.razor) sets the `WorkingMode` property based on the user name. The [DashboardConfigurator.VerifyClientTrustLevel](https://docs.devexpress.com/Dashboard/DevExpress.DashboardWeb.DashboardConfigurator.VerifyClientTrustLevel) event handler in [MultiTenantDashboardConfigurator.cs](./CS/BlazorAuth/Code/MultiTenantDashboardConfigurator.cs) sets the `e.ClientTrustLevel` property to `Restricted` for these users, so they cannot create, edit, or save dashboards on the server. For additional information, refer to the following help sections:

- [Process Dashboard Requests in the Blazor Circuit - Security Considerations](https://docs.devexpress.com/Dashboard/406269/web-dashboard/integrate-dashboard-component/dashboard-component-for-blazor/process-requests-in-blazor-circuit#security-considerations)
- [Security Considerations - Working Mode Access Rights](https://docs.devexpress.com/Dashboard/118651/web-dashboard/general-information/security-considerations#working-mode-access-rights)

**API**: [DashboardConfigurator.VerifyClientTrustLevel Event](https://docs.devexpress.com/Dashboard/DevExpress.DashboardWeb.DashboardConfigurator.VerifyClientTrustLevel)

**Files to review**: [Dashboard.razor](./CS/BlazorAuth/Pages/Dashboard.razor) and [MultiTenantDashboardConfigurator.cs](./CS/BlazorAuth/Code/MultiTenantDashboardConfigurator.cs)

## Documentation

- [Process Dashboard Requests in the Blazor Circuit](https://docs.devexpress.com/Dashboard/406269/web-dashboard/integrate-dashboard-component/dashboard-component-for-blazor/process-requests-in-blazor-circuit)
- [Manage Multi-Tenancy](https://docs.devexpress.com/Dashboard/402924/web-dashboard/dashboard-backend/manage-multi-tenancy)
- [ASP.NET Core Blazor authentication and authorization](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/)

## More Examples

- [Dashboard for ASP.NET Core - How to implement multi-tenant Dashboard architecture](https://github.com/DevExpress-Examples/DashboardUserBasedAspNetCore)
- [Dashboard for ASP.NET Core - How to load different data based on the current user](https://github.com/DevExpress-Examples/DashboardDifferentUserDataAspNetCore)
- [Dashboard for ASP.NET Core - How to implement authentication](https://github.com/DevExpress-Examples/ASPNET-Core-Dashboard-Authentication)
- [Dashboard for MVC - How to implement multi-tenant Dashboard architecture](https://github.com/DevExpress-Examples/DashboardUserBasedMVC)
- [Dashboard for MVC - How to load and save dashboards from/to a database](https://github.com/DevExpress-Examples/mvc-dashboard-how-to-load-and-save-dashboards-from-to-a-database-t400693)
- [Dashboard for MVC - How to load different data based on the current user](https://github.com/DevExpress-Examples/DashboardDifferentUserDataMVC)
<!-- feedback -->
## Does This Example Address Your Development Requirements/Objectives?

[<img src="https://www.devexpress.com/support/examples/i/yes-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=dashboard-blazor-server-multi-tenancy&~~~was_helpful=yes) [<img src="https://www.devexpress.com/support/examples/i/no-button.svg"/>](https://www.devexpress.com/support/examples/survey.xml?utm_source=github&utm_campaign=dashboard-blazor-server-multi-tenancy&~~~was_helpful=no)

(you will be redirected to DevExpress.com to submit your response)
<!-- feedback end -->
