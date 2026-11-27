using Npgsql;
using ShoeOrderApp.Data;
using ShoeOrderApp.Models;

namespace ShoeOrderApp.Forms;

internal sealed class LoginForm : Form
{
    private readonly StoreRepository _repository = new();
    private readonly TextBox _loginBox = new() { Width = 230, PlaceholderText = "Введите логин" };
    private readonly Button _loginButton = new() { Text = "Войти", Width = 110 };
    private readonly Label _statusLabel = new() { AutoSize = true, ForeColor = Color.Firebrick };

    public Employee? AuthenticatedEmployee { get; private set; }

    public LoginForm()
    {
        Text = "Авторизация — система оформления заказа обуви";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(390, 190);

        var title = new Label
        {
            Text = "Вход в систему",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 20)
        };
        var loginLabel = new Label { Text = "Логин сотрудника:", AutoSize = true, Location = new Point(26, 74) };
        _loginBox.Location = new Point(150, 70);
        _loginButton.Location = new Point(150, 112);
        _statusLabel.Location = new Point(26, 151);
        _loginButton.Click += LoginButton_Click;
        _loginBox.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; _loginButton.PerformClick(); } };
        Controls.AddRange([title, loginLabel, _loginBox, _loginButton, _statusLabel]);
    }

    private async void LoginButton_Click(object? sender, EventArgs e)
    {
        var login = _loginBox.Text.Trim();
        if (login.Length == 0)
        {
            _statusLabel.Text = "Введите логин.";
            return;
        }

        _loginButton.Enabled = false;
        _statusLabel.Text = "Проверка учётной записи...";
        try
        {
            var employee = await _repository.FindEmployeeByLoginAsync(login);
            if (employee is null)
            {
                _statusLabel.Text = "Активный сотрудник с таким логином не найден.";
                return;
            }

            AuthenticatedEmployee = employee;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (NpgsqlException ex)
        {
            _statusLabel.Text = "Не удалось подключиться к PostgreSQL.";
            MessageBox.Show(ex.Message, "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Ошибка авторизации.";
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _loginButton.Enabled = true;
        }
    }
}
