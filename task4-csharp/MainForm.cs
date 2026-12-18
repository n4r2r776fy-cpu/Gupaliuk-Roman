using System.Globalization;

namespace Task4Csharp;

public sealed class MainForm : Form
{
    private readonly TextBox _aInput = CreateInput("Наприклад, 1");
    private readonly TextBox _bInput = CreateInput("Наприклад, -3");
    private readonly TextBox _cInput = CreateInput("Наприклад, 2");
    private readonly RichTextBox _result = new();
    private readonly Label _validationMessage = new();
    private readonly QuadraticSolver _solver = new();

    public MainForm()
    {
        Text = "Квадратне рівняння";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(620, 570);
        ClientSize = new Size(760, 650);
        BackColor = Color.FromArgb(246, 247, 251);
        Font = new Font("Segoe UI", 10F);

        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 24, 30, 24),
            ColumnCount = 1,
            RowCount = 4,
        };
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 166));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(page);

        var heading = new Panel { Dock = DockStyle.Fill };
        var title = new Label
        {
            AutoSize = true,
            Location = new Point(0, 0),
            Font = new Font("Segoe UI Semibold", 23F, FontStyle.Bold),
            ForeColor = Color.FromArgb(36, 39, 53),
            Text = "Розв’язувач рівнянь",
        };
        var subtitle = new Label
        {
            AutoSize = true,
            Location = new Point(3, 43),
            ForeColor = Color.FromArgb(119, 122, 137),
            Text = "Введіть коефіцієнти ax² + bx + c = 0",
        };
        heading.Controls.Add(title);
        heading.Controls.Add(subtitle);
        page.Controls.Add(heading, 0, 0);

        var inputCard = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18, 14, 18, 12),
            ColumnCount = 3,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 10),
        };
        inputCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        inputCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        inputCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        inputCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        inputCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        inputCard.Controls.Add(CreateCoefficientLabel("Коефіцієнт a"), 0, 0);
        inputCard.Controls.Add(CreateCoefficientLabel("Коефіцієнт b"), 1, 0);
        inputCard.Controls.Add(CreateCoefficientLabel("Коефіцієнт c"), 2, 0);
        inputCard.Controls.Add(_aInput, 0, 1);
        inputCard.Controls.Add(_bInput, 1, 1);
        inputCard.Controls.Add(_cInput, 2, 1);
        page.Controls.Add(inputCard, 0, 1);

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 1, 0, 8),
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var solveButton = new Button
        {
            Text = "Розв’язати",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(112, 100, 220),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0),
        };
        solveButton.FlatAppearance.BorderSize = 0;
        solveButton.Click += SolveEquation;

        var clearButton = new Button
        {
            Text = "Очистити",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(82, 85, 101),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0),
        };
        clearButton.FlatAppearance.BorderColor = Color.FromArgb(228, 228, 237);
        clearButton.Click += ClearForm;

        _validationMessage.Dock = DockStyle.Fill;
        _validationMessage.TextAlign = ContentAlignment.MiddleLeft;
        _validationMessage.ForeColor = Color.FromArgb(191, 72, 84);
        _validationMessage.Font = new Font("Segoe UI", 9F);
        actions.Controls.Add(solveButton, 0, 0);
        actions.Controls.Add(clearButton, 1, 0);
        actions.Controls.Add(_validationMessage, 2, 0);
        page.Controls.Add(actions, 0, 2);

        var resultPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18),
        };
        var resultTitle = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Text = "Хід розв’язання",
            ForeColor = Color.FromArgb(36, 39, 53),
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
        };
        _result.Dock = DockStyle.Fill;
        _result.BorderStyle = BorderStyle.None;
        _result.BackColor = Color.White;
        _result.ForeColor = Color.FromArgb(78, 81, 96);
        _result.Font = new Font("Segoe UI", 10F);
        _result.ReadOnly = true;
        _result.DetectUrls = false;
        _result.Text = "Результат і пояснення з’являться тут.";
        resultPanel.Controls.Add(_result);
        resultPanel.Controls.Add(resultTitle);
        page.Controls.Add(resultPanel, 0, 3);

        AcceptButton = solveButton;
        ActiveControl = _aInput;
    }

    private static TextBox CreateInput(string placeholder) => new()
    {
        Dock = DockStyle.Fill,
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.FromArgb(251, 251, 254),
        Font = new Font("Segoe UI", 11F),
        PlaceholderText = placeholder,
        Margin = new Padding(0, 3, 12, 0),
    };

    private static Label CreateCoefficientLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = Color.FromArgb(82, 85, 101),
        Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
    };

    private void SolveEquation(object? sender, EventArgs e)
    {
        _validationMessage.Text = string.Empty;

        if (!TryReadCoefficient(_aInput, "a", out var a) ||
            !TryReadCoefficient(_bInput, "b", out var b) ||
            !TryReadCoefficient(_cInput, "c", out var c))
        {
            return;
        }

        _result.Text = _solver.Solve(a, b, c);
    }

    private bool TryReadCoefficient(TextBox input, string name, out double value)
    {
        // Перевіряємо введення з урахуванням десяткового роздільника системної мови.
        var styles = NumberStyles.Float | NumberStyles.AllowThousands;
        if (!double.TryParse(input.Text, styles, CultureInfo.CurrentCulture, out value) ||
            !double.IsFinite(value))
        {
            _validationMessage.Text = $"Введіть коректне число для коефіцієнта {name}.";
            input.Focus();
            input.SelectAll();
            return false;
        }

        return true;
    }

    private void ClearForm(object? sender, EventArgs e)
    {
        _aInput.Clear();
        _bInput.Clear();
        _cInput.Clear();
        _validationMessage.Text = string.Empty;
        _result.Text = "Результат і пояснення з’являться тут.";
        _aInput.Focus();
    }
}
