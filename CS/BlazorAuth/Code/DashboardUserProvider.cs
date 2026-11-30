using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAuth {
    public interface IDashboardUserProvider {
        Task<string?> GetUserNameAsync();
        string? GetUserName();
    }

    // Obtains the current user name from the AuthenticationStateProvider.
    public class DashboardUserProvider : IDashboardUserProvider {
        readonly AuthenticationStateProvider authProvider;

        public DashboardUserProvider(AuthenticationStateProvider provider) {
            this.authProvider = provider;
        }

        // Dashboard storage and provider methods are synchronous.
        // This method reads the authentication state only if it is already available and does not block the circuit.
        public string? GetUserName() {
            var stateTask = authProvider.GetAuthenticationStateAsync();
            if(!stateTask.IsCompletedSuccessfully)
                throw new InvalidOperationException("Authentication state is not ready.");

            return ReadName(stateTask.Result);
        }

        public async Task<string?> GetUserNameAsync() {
            var state = await authProvider.GetAuthenticationStateAsync();

            return ReadName(state);
        }

        // Identity user names are email addresses: "admin@gmail.com" -> "admin".
        static string? ReadName(AuthenticationState state) {
            var identity = state.User.Identity;
            return identity?.IsAuthenticated == true ? identity.Name?.Split('@')[0] : null;
        }
    }
}