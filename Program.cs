using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartConverterDeluxe
{
    public class ConverterForm : Form
    {
        private ComboBox cmbCategory, cmbFrom, cmbTo;
        private TextBox txtInput;
        private Label lblResult;
        private Button btnConvert, btnClear, btnSwap, btnTheme;
        private ListBox lstHistory;
        private bool darkMode = false;

        private Dictionary<string, Dictionary<string, double>> units;

        public ConverterForm()
        {
            InitializeComponent();
            InitializeUnits();
        }

        private void InitializeComponent()
        {
            
            this.Text = "🔷 Smart Converter Deluxe";
            this.Size = new Size(820, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            
            Label lblTitle = new Label()
            {
                Text = "Smart Converter Deluxe ⚙️",
                Font = new Font("Segoe UI Semibold", 18),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(40, 60, 100),
                Dock = DockStyle.Top,
                Height = 70
            };
            this.Controls.Add(lblTitle);

            
            Label lblCategory = new Label()
            {
                Text = "Категория:",
                Location = new Point(40, 90),
                AutoSize = true
            };
            this.Controls.Add(lblCategory);

            cmbCategory = new ComboBox()
            {
                Location = new Point(160, 86),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.AddRange(new string[]
            {
                "Расстояние", "Масса", "Температура", "Скорость", "Время",
                "Объём", "Энергия", "Площадь", "Давление", "Данные"
            });
            cmbCategory.SelectedIndexChanged += (s, e) => PopulateUnits();
            this.Controls.Add(cmbCategory);

            
            Label lblFrom = new Label()
            {
                Text = "Из:",
                Location = new Point(40, 140),
                AutoSize = true
            };
            this.Controls.Add(lblFrom);

            cmbFrom = new ComboBox()
            {
                Location = new Point(160, 136),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbFrom);

            
            Label lblTo = new Label()
            {
                Text = "В:",
                Location = new Point(40, 190),
                AutoSize = true
            };
            this.Controls.Add(lblTo);

            cmbTo = new ComboBox()
            {
                Location = new Point(160, 186),
                Size = new Size(250, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            this.Controls.Add(cmbTo);

            
            btnSwap = new Button()
            {
                Text = "🔁",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(420, 156),
                Size = new Size(50, 50),
                BackColor = Color.FromArgb(70, 130, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSwap.Click += (s, e) => SwapUnits();
            this.Controls.Add(btnSwap);

            
            Label lblValue = new Label()
            {
                Text = "Значение:",
                Location = new Point(40, 240),
                AutoSize = true
            };
            this.Controls.Add(lblValue);

            txtInput = new TextBox()
            {
                Location = new Point(160, 236),
                Size = new Size(250, 30)
            };
            this.Controls.Add(txtInput);

            
            btnConvert = new Button()
            {
                Text = "Преобразовать 🚀",
                Location = new Point(160, 290),
                Size = new Size(250, 38),
                BackColor = Color.FromArgb(70, 130, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConvert.Click += (s, e) => ConvertUnits();
            this.Controls.Add(btnConvert);

            
            btnClear = new Button()
            {
                Text = "Очистить ❌",
                Location = new Point(160, 340),
                Size = new Size(250, 38),
                BackColor = Color.FromArgb(200, 70, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClear.Click += (s, e) => ClearAll();
            this.Controls.Add(btnClear);

            
            btnTheme = new Button()
            {
                Text = "🌓 Тема",
                Location = new Point(680, 25),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(230, 230, 230),
                FlatStyle = FlatStyle.Flat
            };
            btnTheme.Click += (s, e) => ToggleTheme();
            this.Controls.Add(btnTheme);

            
            lblResult = new Label()
            {
                Text = "Введите данные и нажмите Преобразовать",
                Location = new Point(40, 410),
                Size = new Size(720, 60),
                Font = new Font("Consolas", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 80, 20)
            };
            this.Controls.Add(lblResult);

            
            Label lblHistory = new Label()
            {
                Text = "История:",
                Location = new Point(500, 90),
                AutoSize = true
            };
            this.Controls.Add(lblHistory);

            lstHistory = new ListBox()
            {
                Location = new Point(500, 120),
                Size = new Size(280, 380),
                BackColor = Color.FromArgb(245, 245, 250)
            };
            this.Controls.Add(lstHistory);
        }

        private void InitializeUnits()
        {
            units = new Dictionary<string, Dictionary<string, double>>
            {
                { "Расстояние", new Dictionary<string, double> {
                    {"м", 1}, {"км", 1000}, {"см", 0.01}, {"мм", 0.001}, {"мили", 1609.34}, {"ярды", 0.9144}, {"дюймы", 0.0254}
                }},
                { "Масса", new Dictionary<string, double> {
                    {"кг", 1}, {"г", 0.001}, {"мг", 1e-6}, {"фунты", 0.453592}, {"унции", 0.0283495}
                }},
                { "Скорость", new Dictionary<string, double> {
                    {"м/с", 1}, {"км/ч", 0.277778}, {"мили/ч", 0.44704}
                }},
                { "Время", new Dictionary<string, double> {
                    {"сек", 1}, {"мин", 60}, {"час", 3600}, {"день", 86400}
                }},
                { "Объём", new Dictionary<string, double> {
                    {"л", 1}, {"м³", 1000}, {"мл", 0.001}, {"галлон", 3.785}, {"пинта", 0.473}
                }},
                { "Энергия", new Dictionary<string, double> {
                    {"Дж", 1}, {"кДж", 1000}, {"кал", 4.184}, {"Вт⋅ч", 3600}
                }},
                { "Площадь", new Dictionary<string, double> {
                    {"м²", 1}, {"см²", 0.0001}, {"км²", 1_000_000}, {"га", 10_000}, {"акр", 4046.86}
                }},
                { "Давление", new Dictionary<string, double> {
                    {"Па", 1}, {"кПа", 1000}, {"бар", 100000}, {"атм", 101325}, {"мм рт. ст.", 133.322}
                }},
                { "Данные", new Dictionary<string, double> {
                    {"бит", 1}, {"байт", 8}, {"КБ", 8192}, {"МБ", 8_388_608}, {"ГБ", 8_589_934_592}
                }}
            };
        }

        private void PopulateUnits()
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (cmbCategory.SelectedItem == null) return;
            string cat = cmbCategory.SelectedItem.ToString();

            if (cat == "Температура")
            {
                string[] temps = { "°C", "°F", "K" };
                cmbFrom.Items.AddRange(temps);
                cmbTo.Items.AddRange(temps);
            }
            else if (units.ContainsKey(cat))
            {
                foreach (var key in units[cat].Keys)
                {
                    cmbFrom.Items.Add(key);
                    cmbTo.Items.Add(key);
                }
            }

            cmbFrom.SelectedIndex = 0;
            cmbTo.SelectedIndex = Math.Min(1, cmbTo.Items.Count - 1);
        }

        private void ConvertUnits()
        {
            if (!double.TryParse(txtInput.Text, out double input))
            {
                lblResult.Text = "⚠️ Введите корректное число!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            if (cmbCategory.SelectedItem == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                lblResult.Text = "⚠️ Выберите категорию и единицы!";
                return;
            }

            string cat = cmbCategory.SelectedItem.ToString();
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            double result;

            if (cat == "Температура")
                result = ConvertTemperature(input, from, to);
            else
                result = input * units[cat][from] / units[cat][to];

            string text = $"{input} {from} = {result:F4} {to}";
            lblResult.Text = text;
            lblResult.ForeColor = Color.FromArgb(0, 100, 0);
            lstHistory.Items.Insert(0, text);
            if (lstHistory.Items.Count > 12)
                lstHistory.Items.RemoveAt(lstHistory.Items.Count - 1);
        }

        private double ConvertTemperature(double val, string from, string to)
        {
            double c = from switch
            {
                "°C" => val,
                "°F" => (val - 32) * 5 / 9,
                "K" => val - 273.15,
                _ => throw new ArgumentException()
            };

            return to switch
            {
                "°C" => c,
                "°F" => c * 9 / 5 + 32,
                "K" => c + 273.15,
                _ => throw new ArgumentException()
            };
        }

        private void ClearAll()
        {
            txtInput.Text = "";
            lblResult.Text = "";
            lstHistory.Items.Clear();
        }

        private void SwapUnits()
        {
            if (cmbFrom.SelectedItem != null && cmbTo.SelectedItem != null)
            {
                var temp = cmbFrom.SelectedItem;
                cmbFrom.SelectedItem = cmbTo.SelectedItem;
                cmbTo.SelectedItem = temp;
            }
        }

        private void ToggleTheme()
        {
            darkMode = !darkMode;
            this.BackColor = darkMode ? Color.FromArgb(30, 30, 40) : Color.FromArgb(245, 247, 250);
            Color textColor = darkMode ? Color.WhiteSmoke : Color.Black;
            foreach (Control c in this.Controls)
                c.ForeColor = textColor;
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new ConverterForm());
        }
    }
}
