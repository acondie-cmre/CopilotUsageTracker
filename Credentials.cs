using Meziantou.Framework.Win32;
using System.DirectoryServices.AccountManagement;

namespace CopilotUsageTracker;

class Credentials
{
    private record Pair(string Username, string AccessToken);

    //-------------------------------------------------------------------------------------------------------------------------------------

    private static readonly string AppName = "CopilotUsageTracker";

    //-------------------------------------------------------------------------------------------------------------------------------------

    private string _username;

    //-------------------------------------------------------------------------------------------------------------------------------------

    public Credentials() {
        var creds = ReadCredentials();
        _username = creds?.Username ?? UserPrincipal.Current.EmailAddress;
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    public string Username => _username;
    public string? AccessToken => ReadCredentials()?.AccessToken;
    public bool HasAccessToken => ReadCredentials() != null;

    //-------------------------------------------------------------------------------------------------------------------------------------

    public bool Update(string username, string accessToken) {
        WriteCredentials(new Pair(username, accessToken));
        _username = username;
        return true;
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    public void Clear() {
        ClearCredentials();
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    private static Pair? ReadCredentials() {
        var creds = CredentialManager.ReadCredential(AppName, CredentialType.Generic);
        if (creds?.UserName == null || creds?.Password == null) {
            return null;
        }
        return new Pair(creds.UserName, creds.Password);
    }

    private void WriteCredentials(Pair credentials) {
        CredentialManager.WriteCredential(
            AppName,
            credentials.Username,
            credentials.AccessToken,
            CredentialPersistence.LocalMachine,
            CredentialType.Generic
        );
    }

    private static void ClearCredentials() {
        CredentialManager.TryDeleteCredential(AppName, CredentialType.Generic);
    }
}
