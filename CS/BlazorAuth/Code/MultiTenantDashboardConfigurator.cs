using DevExpress.DashboardWeb;
using DevExpress.DataAccess.Sql;
using DevExpress.DataAccess.Web;

namespace BlazorAuth {
    public class MultiTenantDashboardConfigurator : DashboardConfigurator {
        public MultiTenantDashboardConfigurator(
            IDashboardUserProvider dashboardUserProvider,
            IDataSourceWizardConnectionStringsProvider connectionStringsProvider,
            IDataSourceStorage dataSourceStorage,
            IEditableDashboardStorage dashboardStorage,
            IDBSchemaProviderEx dbSchemaProvider) {

            SetConnectionStringsProvider(connectionStringsProvider);
            SetDataSourceStorage(dataSourceStorage);
            SetDashboardStorage(dashboardStorage);
            SetDBSchemaProvider(dbSchemaProvider);

            // Restricts unauthorized users and guests: they cannot create, edit, or save dashboards on the server.
            // The handler reads the user name on each call, as do the custom storages and providers: the authentication state can change while the circuit is active.
            VerifyClientTrustLevel += (s, e) => {
                var userName = dashboardUserProvider.GetUserName();

                if (string.IsNullOrEmpty(userName) || userName == "guest")
                    e.ClientTrustLevel = ClientTrustLevel.Restricted;
            };
        }
    }
}