#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using BOOKLAT.Core.Manage;

namespace BOOKLAT.UI.Manage
{
    public sealed class ucAddAdmin : UserControl
    {
        private readonly TextBox _username = new();
        private readonly TextBox _firstName = new();
        private readonly TextBox _lastName = new();
        private readonly TextBox _email = new();
        private readonly TextBox _password = new();
        private readonly ComboBox _role = new();
        private readonly Label _message = new();
        private readonly Button _save = new();
        private readonly Button _cancel = new();
        private readonly Panel _card = new();

        public event EventHandler<AdminStaffCommand>? StaffAdded;
        public event EventHandler? BackRequested;

        public ucAddAdmin()
        {
            BackColor = Color.FromArgb(250, 246, 238);
            BuildForm();
        }

        public void SetLibrarianAccess(bool allowed)
        {
            _card.Visible = allowed;
            if (!allowed)
            {
                _message.Text = "Only a signed-in librarian can create admin accounts. Sign out and sign in with a librarian account to continue.";
                _message.ForeColor = Color.FromArgb(182, 54, 42);
                _message.Visible = true;
                Controls.Add(_message);
                _message.Dock = DockStyle.Top;
                _message.Padding = new Padding(28, 24, 28, 0);
                _message.Height = 64;
            }
            else
            {
                Controls.Remove(_message);
                if (_message.Parent != _card)
                {
                    _message.Dock = DockStyle.None;
                    _message.Padding = Padding.Empty;
                    _message.Location = new Point(24, 364);
                    _message.Size = new Size(556, 36);
                    _card.Controls.Add(_message);
                }
                _message.Visible = false;
            }
        }

        public void ResetForm()
        {
            _username.Clear();
            _firstName.Clear();
            _lastName.Clear();
            _email.Clear();
            _password.Clear();
            _role.SelectedIndex = 0;
            _message.Text = string.Empty;
            _message.Visible = false;
        }

        private void BuildForm()
        {
            _card.BackColor = Color.White;
            _card.BorderStyle = BorderStyle.FixedSingle;
            _card.Size = new Size(620, 480);
            _card.Location = new Point(24, 16);
            _card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(_card);

            var accent = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = Color.FromArgb(16, 35, 72) };
            var title = new Label
            {
                Text = "Add admin account",
                Font = new Font("Georgia", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 35, 72),
                Location = new Point(24, 22),
                AutoSize = true
            };
            var subtitle = new Label
            {
                Text = "Create a librarian or student assistant account. Only a librarian may submit this form.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(95, 108, 128),
                Location = new Point(24, 56),
                AutoSize = true
            };
            _card.Controls.AddRange(new Control[] { accent, title, subtitle });

            AddField("USERNAME", _username, 24, 102, 270);
            AddField("ADMIN ROLE", _role, 310, 102, 270);
            _role.DropDownStyle = ComboBoxStyle.DropDownList;
            _role.Items.AddRange(new object[] { "Student Assistant", "Librarian" });
            _role.SelectedIndex = 0;
            AddField("FIRST NAME", _firstName, 24, 174, 270);
            AddField("LAST NAME", _lastName, 310, 174, 270);
            AddField("EMAIL ADDRESS", _email, 24, 246, 556);
            AddField("TEMPORARY PASSWORD", _password, 24, 318, 556);
            _password.UseSystemPasswordChar = true;
            _password.PlaceholderText = "At least 10 characters";

            _message.Location = new Point(24, 364);
            _message.Size = new Size(556, 36);
            _message.Font = new Font("Segoe UI", 8.5F);
            _message.ForeColor = Color.FromArgb(182, 54, 42);
            _card.Controls.Add(_message);

            _save.Text = "Create admin";
            _save.Location = new Point(24, 414);
            _save.Size = new Size(170, 38);
            _save.BackColor = Color.FromArgb(16, 35, 72);
            _save.ForeColor = Color.White;
            _save.FlatStyle = FlatStyle.Flat;
            _save.FlatAppearance.BorderSize = 0;
            _save.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _save.Click += (_, _) => SaveAdmin();
            _card.Controls.Add(_save);

            _cancel.Text = "Cancel";
            _cancel.Location = new Point(206, 414);
            _cancel.Size = new Size(110, 38);
            _cancel.BackColor = Color.White;
            _cancel.ForeColor = Color.FromArgb(16, 35, 72);
            _cancel.FlatStyle = FlatStyle.Flat;
            _cancel.FlatAppearance.BorderColor = Color.FromArgb(16, 35, 72);
            _cancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _cancel.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
            _card.Controls.Add(_cancel);

            Resize += (_, _) =>
            {
                _card.Width = Math.Max(560, Math.Min(760, ClientSize.Width - 48));
                _card.Left = Math.Max(24, (ClientSize.Width - _card.Width) / 2);
            };
        }

        private void AddField(string caption, Control input, int x, int y, int width)
        {
            var label = new Label
            {
                Text = caption,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(95, 108, 128)
            };
            input.Location = new Point(x, y + 20);
            input.Size = new Size(width, 32);
            input.Font = new Font("Segoe UI", 9.5F);
            if (input is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            _card.Controls.Add(label);
            _card.Controls.Add(input);
        }

        private void SaveAdmin()
        {
            _message.Visible = true;
            _message.ForeColor = Color.FromArgb(182, 54, 42);
            _message.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(_username.Text) ||
                string.IsNullOrWhiteSpace(_firstName.Text) ||
                string.IsNullOrWhiteSpace(_lastName.Text) ||
                string.IsNullOrWhiteSpace(_email.Text) ||
                string.IsNullOrWhiteSpace(_password.Text) ||
                _role.SelectedItem == null)
            {
                _message.Text = "Complete all fields before creating the account.";
                return;
            }
            if (_password.Text.Length < 10)
            {
                _message.Text = "Use a temporary password with at least 10 characters.";
                return;
            }

            StaffAdded?.Invoke(this, new AdminStaffCommand(
                _username.Text.Trim(),
                _firstName.Text.Trim(),
                _lastName.Text.Trim(),
                _email.Text.Trim(),
                _role.SelectedItem.ToString()!,
                _password.Text));
        }
    }
}
