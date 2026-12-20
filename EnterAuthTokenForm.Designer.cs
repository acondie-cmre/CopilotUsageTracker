namespace CopilotUsageTracker;

partial class EnterAuthTokenForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        authTokenLabel = new Label();
        authTokenTextBox = new TextBox();
        cancelButton = new Button();
        okButton = new Button();
        usernameLabel = new Label();
        usernameTextBox = new TextBox();
        SuspendLayout();
        // 
        // authTokenLabel
        // 
        authTokenLabel.AutoSize = true;
        authTokenLabel.Location = new Point(12, 50);
        authTokenLabel.Name = "authTokenLabel";
        authTokenLabel.Size = new Size(174, 25);
        authTokenLabel.TabIndex = 0;
        authTokenLabel.Text = "Github Access Token";
        // 
        // authTokenTextBox
        // 
        authTokenTextBox.Location = new Point(192, 47);
        authTokenTextBox.Name = "authTokenTextBox";
        authTokenTextBox.Size = new Size(580, 31);
        authTokenTextBox.TabIndex = 1;
        authTokenTextBox.UseSystemPasswordChar = true;
        // 
        // cancelButton
        // 
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(638, 89);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(134, 35);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "&Cancel";
        cancelButton.UseVisualStyleBackColor = true;
        // 
        // okButton
        // 
        okButton.DialogResult = DialogResult.OK;
        okButton.Location = new Point(498, 89);
        okButton.Name = "okButton";
        okButton.Size = new Size(134, 35);
        okButton.TabIndex = 3;
        okButton.Text = "&OK";
        okButton.UseVisualStyleBackColor = true;
        // 
        // usernameLabel
        // 
        usernameLabel.AutoSize = true;
        usernameLabel.Location = new Point(95, 9);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Size = new Size(91, 25);
        usernameLabel.TabIndex = 4;
        usernameLabel.Text = "Username";
        // 
        // usernameTextBox
        // 
        usernameTextBox.Location = new Point(192, 6);
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.Size = new Size(580, 31);
        usernameTextBox.TabIndex = 5;
        // 
        // EnterAuthTokenForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 132);
        Controls.Add(usernameTextBox);
        Controls.Add(usernameLabel);
        Controls.Add(okButton);
        Controls.Add(cancelButton);
        Controls.Add(authTokenTextBox);
        Controls.Add(authTokenLabel);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EnterAuthTokenForm";
        Text = "Github Credentials";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label authTokenLabel;
    private TextBox authTokenTextBox;
    private Button cancelButton;
    private Button okButton;
    private Label usernameLabel;
    private TextBox usernameTextBox;
}