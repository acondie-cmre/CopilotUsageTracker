namespace CopilotUsageTracker;

public partial class EnterAuthTokenForm : Form
{
    public EnterAuthTokenForm(string username) {
        InitializeComponent();

        usernameTextBox.Text = username;
    }

    public string Username => usernameTextBox.Text;
    public string AuthToken => authTokenTextBox.Text;
}
