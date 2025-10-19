using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace UnitConverterGUI_VSCode
{
    public partial class Form1 : Form
    {
        
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblFrom;
        private ComboBox cmbFromUnit;
        private Label lblTo;
        private ComboBox cmbToUnit;
        private Label lblValue;
        private TextBox txtValue;
        private Button btnConvert;
        private Button btnSwap;
        private Button btnAddFavorite;
        private Button btnShowHistory;
        private Label lblResult;
        private Label lblFunFact;
        private CheckBox chkScientificMode;
        private CheckBox chkRealTimeConversion;
        
        
        private List<ConversionHistory> conversionHistory;
        private Dictionary<string, List<string>> favoriteConversions;
        private System.Windows.Forms.Timer realTimeTimer;
        private Random random;
        
        public Form1()
        {
            InitializeComponentManual();
            InitializeConverterLogic();
        }

        private void InitializeComponentManual()
        {
            
            this.Text = "🌟 Умный Конвертер Единиц Pro 🌟";
            this.Size = new Size(600, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Lavender;

            
            conversionHistory = new List<ConversionHistory>();
            favoriteConversions = new Dictionary<string, List<string>>();
            random = new Random();

            
            lblCategory = CreateLabel("Категория:", 20, 20);

            
            cmbCategory = new ComboBox();
            cmbCategory.Location = new Point(140, 17);
            cmbCategory.Size = new Size(320, 24);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.SelectedIndexChanged += new EventHandler(this.cmbCategory_SelectedIndexChanged);
            this.Controls.Add(cmbCategory);

            
            chkScientificMode = new CheckBox();
            chkScientificMode.Text = "🔬 Научный режим";
            chkScientificMode.Location = new Point(470, 17);
            chkScientificMode.Size = new Size(120, 20);
            chkScientificMode.CheckedChanged += new EventHandler(this.chkScientificMode_CheckedChanged);
            this.Controls.Add(chkScientificMode);

            
            lblFrom = CreateLabel("Из:", 20, 60);

            
            cmbFromUnit = new ComboBox();
            cmbFromUnit.Location = new Point(140, 57);
            cmbFromUnit.Size = new Size(200, 24);
            cmbFromUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cmbFromUnit);

            
            btnSwap = new Button();
            btnSwap.Text = "⇄";
            btnSwap.Location = new Point(350, 57);
            btnSwap.Size = new Size(40, 24);
            btnSwap.Click += new EventHandler(this.btnSwap_Click);
            this.Controls.Add(btnSwap);

            
            lblTo = CreateLabel("В:", 20, 100);

            
            cmbToUnit = new ComboBox();
            cmbToUnit.Location = new Point(140, 97);
            cmbToUnit.Size = new Size(250, 24);
            cmbToUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cmbToUnit);

            
            btnAddFavorite = new Button();
            btnAddFavorite.Text = "⭐";
            btnAddFavorite.Location = new Point(400, 97);
            btnAddFavorite.Size = new Size(40, 24);
            btnAddFavorite.Click += new EventHandler(this.btnAddFavorite_Click);
            this.Controls.Add(btnAddFavorite);

            
            lblValue = CreateLabel("Значение:", 20, 140);

            
            txtValue = new TextBox();
            txtValue.Location = new Point(140, 137);
            txtValue.Size = new Size(320, 22);
            txtValue.TextChanged += new EventHandler(this.txtValue_TextChanged);
            this.Controls.Add(txtValue);

            
            chkRealTimeConversion = new CheckBox();
            chkRealTimeConversion.Text = "⚡ В реальном времени";
            chkRealTimeConversion.Location = new Point(470, 137);
            chkRealTimeConversion.Size = new Size(120, 20);
            this.Controls.Add(chkRealTimeConversion);

            
            btnConvert = new Button();
            btnConvert.Text = "🧮 Конвертировать";
            btnConvert.Location = new Point(140, 180);
            btnConvert.Size = new Size(150, 30);
            btnConvert.BackColor = Color.LightSkyBlue;
            btnConvert.Click += new EventHandler(this.btnConvert_Click);
            this.Controls.Add(btnConvert);

            
            btnShowHistory = new Button();
            btnShowHistory.Text = "📊 История";
            btnShowHistory.Location = new Point(300, 180);
            btnShowHistory.Size = new Size(160, 30);
            btnShowHistory.BackColor = Color.LightGreen;
            btnShowHistory.Click += new EventHandler(this.btnShowHistory_Click);
            this.Controls.Add(btnShowHistory);

            
            lblResult = new Label();
            lblResult.Text = "";
            lblResult.Location = new Point(20, 230);
            lblResult.AutoSize = false;
            lblResult.Size = new Size(560, 40);
            lblResult.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblResult.ForeColor = Color.DarkBlue;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblResult);

            
            lblFunFact = new Label();
            lblFunFact.Text = "";
            lblFunFact.Location = new Point(20, 280);
            lblFunFact.AutoSize = false;
            lblFunFact.Size = new Size(560, 60);
            lblFunFact.Font = new Font("Segoe UI", 9, FontStyle.Italic);
            lblFunFact.ForeColor = Color.DarkSlateGray;
            lblFunFact.TextAlign = ContentAlignment.TopCenter;
            this.Controls.Add(lblFunFact);

            
            realTimeTimer = new System.Windows.Forms.Timer();
            realTimeTimer.Interval = 500;
            realTimeTimer.Tick += new EventHandler(this.realTimeTimer_Tick);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            var label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.Controls.Add(label);
            return label;
        }

        private void InitializeConverterLogic()
        {
            cmbCategory.Items.AddRange(new string[] { 
                "Расстояние", "Температура", "Масса", "Время", "Данные", "Энергия" 
            });
            cmbCategory.SelectedIndex = 0;
        }

        
        private class ConversionHistory
        {
            public DateTime Timestamp { get; set; }
            public string Category { get; set; } = string.Empty;
            public double InputValue { get; set; }
            public string FromUnit { get; set; } = string.Empty;
            public double OutputValue { get; set; }
            public string ToUnit { get; set; } = string.Empty;
        }

        

        private void chkScientificMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateUnitLists();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFromUnit.SelectedItem != null && cmbToUnit.SelectedItem != null)
            {
                var temp = cmbFromUnit.SelectedItem;
                cmbFromUnit.SelectedItem = cmbToUnit.SelectedItem;
                cmbToUnit.SelectedItem = temp;
                
                if (!string.IsNullOrWhiteSpace(txtValue.Text) && double.TryParse(txtValue.Text, out double value))
                {
                    PerformConversion();
                }
            }
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem != null && cmbFromUnit.SelectedItem != null && cmbToUnit.SelectedItem != null)
            {
                string key = $"{cmbFromUnit.SelectedItem} → {cmbToUnit.SelectedItem}";
                string category = cmbCategory.SelectedItem.ToString() ?? "";
                
                if (!favoriteConversions.ContainsKey(category))
                    favoriteConversions[category] = new List<string>();
                
                if (!favoriteConversions[category].Contains(key))
                {
                    favoriteConversions[category].Add(key);
                    MessageBox.Show($"Добавлено в избранное: {key}", "Избранное", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnShowHistory_Click(object sender, EventArgs e)
        {
            if (conversionHistory.Count == 0)
            {
                MessageBox.Show("История конвертаций пуста", "История", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string historyText = "Последние конвертации:\n\n";
            var recentHistory = conversionHistory.TakeLast(10).Reverse();
            
            foreach (var item in recentHistory)
            {
                historyText += $"{item.Timestamp:HH:mm:ss} - {item.InputValue} {item.FromUnit} = {item.OutputValue:F4} {item.ToUnit}\n";
            }

            MessageBox.Show(historyText, "История конвертаций", 
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtValue_TextChanged(object sender, EventArgs e)
        {
            if (chkRealTimeConversion.Checked && !string.IsNullOrWhiteSpace(txtValue.Text))
            {
                realTimeTimer.Stop();
                realTimeTimer.Start();
            }
        }

        private void realTimeTimer_Tick(object sender, EventArgs e)
        {
            realTimeTimer.Stop();
            if (chkRealTimeConversion.Checked)
            {
                PerformConversion();
            }
        }

        private void UpdateUnitLists()
        {
            if (cmbCategory.SelectedItem == null) return;

            string selectedCategory = cmbCategory.SelectedItem.ToString() ?? "";
            bool scientificMode = chkScientificMode.Checked;

            cmbFromUnit.Items.Clear();
            cmbToUnit.Items.Clear();

            switch (selectedCategory)
            {
                case "Расстояние":
                    var distanceUnits = new List<string> { "км", "м", "мили", "световые года", "см", "дюймы" };
                    if (scientificMode) distanceUnits.AddRange(new[] { "парсеки", "астрономические единицы", "нанометры" });
                    cmbFromUnit.Items.AddRange(distanceUnits.ToArray());
                    cmbToUnit.Items.AddRange(distanceUnits.ToArray());
                    break;

                case "Температура":
                    cmbFromUnit.Items.AddRange(new string[] { "°C", "°F", "К" });
                    cmbToUnit.Items.AddRange(new string[] { "°C", "°F", "К" });
                    break;

                case "Масса":
                    var massUnits = new List<string> { "кг", "фунты", "г", "унции" };
                    if (scientificMode) massUnits.AddRange(new[] { "тонны", "караты", "миллиграммы" });
                    cmbFromUnit.Items.AddRange(massUnits.ToArray());
                    cmbToUnit.Items.AddRange(massUnits.ToArray());
                    break;

                case "Время":
                    var timeUnits = new List<string> { "секунды", "минуты", "часы", "дни" };
                    if (scientificMode) timeUnits.AddRange(new[] { "миллисекунды", "недели", "месяцы", "годы" });
                    cmbFromUnit.Items.AddRange(timeUnits.ToArray());
                    cmbToUnit.Items.AddRange(timeUnits.ToArray());
                    break;

                case "Данные":
                    var dataUnits = new List<string> { "байты", "КБ", "МБ", "ГБ" };
                    if (scientificMode) dataUnits.AddRange(new[] { "биты", "ТБ", "ПБ" });
                    cmbFromUnit.Items.AddRange(dataUnits.ToArray());
                    cmbToUnit.Items.AddRange(dataUnits.ToArray());
                    break;

                case "Энергия":
                    var energyUnits = new List<string> { "джоули", "калории", "кВт·ч" };
                    if (scientificMode) energyUnits.AddRange(new[] { "электронвольты", "БТЕ", "эрги" });
                    cmbFromUnit.Items.AddRange(energyUnits.ToArray());
                    cmbToUnit.Items.AddRange(energyUnits.ToArray());
                    break;
            }

            if (cmbFromUnit.Items.Count > 0)
            {
                cmbFromUnit.SelectedIndex = 0;
                cmbToUnit.SelectedIndex = Math.Min(1, cmbToUnit.Items.Count - 1);
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUnitLists();
            ShowRandomFunFact();
        }

        private void ShowRandomFunFact()
        {
            if (cmbCategory.SelectedItem == null) return;

            string category = cmbCategory.SelectedItem.ToString() ?? "";
            var facts = new Dictionary<string, string[]>
            {
                ["Расстояние"] = new[] {
                    "Свет от Солнца до Земли идет около 8 минут!",
                    "Самое большое расстояние, которое преодолел человек - до Луны (384,400 км)",
                    "В одном световом году примерно 9.46 триллионов километров!"
                },
                ["Температура"] = new[] {
                    "Абсолютный ноль (-273.15°C) - самая низкая возможная температура!",
                    "Температура поверхности Солнца около 5500°C",
                    "Самая высокая температура, созданная человеком - 5.5 триллионов °C"
                },
                ["Масса"] = new[] {
                    "Самый тяжелый живой организм - грибница в Орегоне, весом 600 тонн!",
                    "Масса Земли примерно 5.97 × 10^24 килограммов",
                    "Человеческое тело содержит около 0.2 мг золота"
                },
                ["Время"] = new[] {
                    "Самые точные атомные часы ошибаются на 1 секунду за 15 миллиардов лет!",
                    "Один день на Венере длится дольше, чем один год на Венере!",
                    "За всю жизнь человек проводит около 25 лет во сне"
                },
                ["Данные"] = new[] {
                    "Весь интернет весит примерно 50 миллиардов гигабайт!",
                    "Мозг человека может хранить около 2.5 петабайт информации",
                    "5 экзабайт - это все слова, сказанные человечеством за всю историю"
                },
                ["Энергия"] = new[] {
                    "Молния может содержать достаточно энергии для питания дома в течение недели!",
                    "Солнце производит за 1 секунду больше энергии, чем человечество за год",
                    "Человек за день вырабатывает около 100 ватт тепловой энергии"
                }
            };

            if (facts.ContainsKey(category))
            {
                var categoryFacts = facts[category];
                string randomFact = categoryFacts[random.Next(categoryFacts.Length)];
                lblFunFact.Text = $"💡 Интересный факт: {randomFact}";
            }
            else
            {
                lblFunFact.Text = "💡 Выберите категорию для интересных фактов!";
            }
        }

        private void PerformConversion()
        {
            if (string.IsNullOrWhiteSpace(txtValue.Text)) return;

            if (!double.TryParse(txtValue.Text, out double inputValue))
            {
                lblResult.Text = "❌ Неверный формат числа";
                return;
            }

            if (cmbFromUnit.SelectedItem == null || cmbToUnit.SelectedItem == null || cmbCategory.SelectedItem == null)
            {
                lblResult.Text = "⚠️ Выберите все параметры конвертации";
                return;
            }

            string fromUnit = cmbFromUnit.SelectedItem.ToString() ?? "";
            string toUnit = cmbToUnit.SelectedItem.ToString() ?? "";
            string category = cmbCategory.SelectedItem.ToString() ?? "";
            double result = 0;

            try
            {
                switch (category)
                {
                    case "Расстояние": result = ConvertDistance(inputValue, fromUnit, toUnit); break;
                    case "Температура": result = ConvertTemperature(inputValue, fromUnit, toUnit); break;
                    case "Масса": result = ConvertMass(inputValue, fromUnit, toUnit); break;
                    case "Время": result = ConvertTime(inputValue, fromUnit, toUnit); break;
                    case "Данные": result = ConvertData(inputValue, fromUnit, toUnit); break;
                    case "Энергия": result = ConvertEnergy(inputValue, fromUnit, toUnit); break;
                }

                
                conversionHistory.Add(new ConversionHistory
                {
                    Timestamp = DateTime.Now,
                    Category = category,
                    InputValue = inputValue,
                    FromUnit = fromUnit,
                    OutputValue = result,
                    ToUnit = toUnit
                });

                
                string formattedResult = (Math.Abs(result) < 0.0001 || Math.Abs(result) > 1000000) 
                    ? result.ToString("E4") 
                    : result.ToString("F6");

                lblResult.Text = $"🎯 {inputValue} {fromUnit} = {formattedResult} {toUnit}";
                
                
                if (random.NextDouble() < 0.3)
                {
                    ShowRandomFunFact();
                }
            }
            catch (ArgumentException ex)
            {
                lblResult.Text = $"❌ {ex.Message}";
            }
            catch (Exception ex)
            {
                lblResult.Text = $"💥 Ошибка: {ex.Message}";
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            PerformConversion();
        }

        

        private double ConvertTime(double value, string fromUnit, string toUnit)
        {
            double valueInSeconds;

            switch (fromUnit)
            {
                case "секунды": valueInSeconds = value; break;
                case "минуты": valueInSeconds = value * 60; break;
                case "часы": valueInSeconds = value * 3600; break;
                case "дни": valueInSeconds = value * 86400; break;
                case "миллисекунды": valueInSeconds = value / 1000; break;
                case "недели": valueInSeconds = value * 604800; break;
                case "месяцы": valueInSeconds = value * 2592000; break; 
                case "годы": valueInSeconds = value * 31536000; break; 
                default: throw new ArgumentException($"Неизвестная единица времени: {fromUnit}");
            }

            switch (toUnit)
            {
                case "секунды": return valueInSeconds;
                case "минуты": return valueInSeconds / 60;
                case "часы": return valueInSeconds / 3600;
                case "дни": return valueInSeconds / 86400;
                case "миллисекунды": return valueInSeconds * 1000;
                case "недели": return valueInSeconds / 604800;
                case "месяцы": return valueInSeconds / 2592000;
                case "годы": return valueInSeconds / 31536000;
                default: throw new ArgumentException($"Неизвестная единица времени: {toUnit}");
            }
        }

        private double ConvertData(double value, string fromUnit, string toUnit)
        {
            double valueInBytes;

            switch (fromUnit)
            {
                case "биты": valueInBytes = value / 8; break;
                case "байты": valueInBytes = value; break;
                case "КБ": valueInBytes = value * 1024; break;
                case "МБ": valueInBytes = value * 1024 * 1024; break;
                case "ГБ": valueInBytes = value * 1024 * 1024 * 1024; break;
                case "ТБ": valueInBytes = value * 1024L * 1024 * 1024 * 1024; break;
                case "ПБ": valueInBytes = value * 1024L * 1024 * 1024 * 1024 * 1024; break;
                default: throw new ArgumentException($"Неизвестная единица данных: {fromUnit}");
            }

            switch (toUnit)
            {
                case "биты": return valueInBytes * 8;
                case "байты": return valueInBytes;
                case "КБ": return valueInBytes / 1024;
                case "МБ": return valueInBytes / (1024 * 1024);
                case "ГБ": return valueInBytes / (1024 * 1024 * 1024);
                case "ТБ": return valueInBytes / (1024L * 1024 * 1024 * 1024);
                case "ПБ": return valueInBytes / (1024L * 1024 * 1024 * 1024 * 1024);
                default: throw new ArgumentException($"Неизвестная единица данных: {toUnit}");
            }
        }

        private double ConvertEnergy(double value, string fromUnit, string toUnit)
        {
            double valueInJoules;

            switch (fromUnit)
            {
                case "джоули": valueInJoules = value; break;
                case "калории": valueInJoules = value * 4.184; break;
                case "кВт·ч": valueInJoules = value * 3.6e6; break;
                case "электронвольты": valueInJoules = value * 1.602e-19; break;
                case "БТЕ": valueInJoules = value * 1055.06; break;
                case "эрги": valueInJoules = value * 1e-7; break;
                default: throw new ArgumentException($"Неизвестная единица энергии: {fromUnit}");
            }

            switch (toUnit)
            {
                case "джоули": return valueInJoules;
                case "калории": return valueInJoules / 4.184;
                case "кВт·ч": return valueInJoules / 3.6e6;
                case "электронвольты": return valueInJoules / 1.602e-19;
                case "БТЕ": return valueInJoules / 1055.06;
                case "эрги": return valueInJoules / 1e-7;
                default: throw new ArgumentException($"Неизвестная единица энергии: {toUnit}");
            }
        }

        

        private double ConvertDistance(double value, string fromUnit, string toUnit)
        {
            double valueInMeters;

            switch (fromUnit)
            {
                case "км": valueInMeters = value * 1000; break;
                case "м": valueInMeters = value; break;
                case "мили": valueInMeters = value * 1609.34; break;
                case "световые года": valueInMeters = value * 9.461e15; break;
                case "см": valueInMeters = value / 100; break;
                case "дюймы": valueInMeters = value * 0.0254; break;
                case "парсеки": valueInMeters = value * 3.086e16; break;
                case "астрономические единицы": valueInMeters = value * 1.496e11; break;
                case "нанометры": valueInMeters = value * 1e-9; break;
                default: throw new ArgumentException($"Неизвестная единица дистанции: {fromUnit}");
            }

            switch (toUnit)
            {
                case "км": return valueInMeters / 1000;
                case "м": return valueInMeters;
                case "мили": return valueInMeters / 1609.34;
                case "световые года": return valueInMeters / 9.461e15;
                case "см": return valueInMeters * 100;
                case "дюймы": return valueInMeters / 0.0254;
                case "парсеки": return valueInMeters / 3.086e16;
                case "астрономические единицы": return valueInMeters / 1.496e11;
                case "нанометры": return valueInMeters / 1e-9;
                default: throw new ArgumentException($"Неизвестная единица дистанции: {toUnit}");
            }
        }

        private double ConvertTemperature(double value, string fromUnit, string toUnit)
        {
            double valueInCelsius;

            switch (fromUnit)
            {
                case "°C": valueInCelsius = value; break;
                case "°F": valueInCelsius = (value - 32) * 5 / 9; break;
                case "К": valueInCelsius = value - 273.15; break;
                default: throw new ArgumentException($"Неизвестная единица температуры: {fromUnit}");
            }

            switch (toUnit)
            {
                case "°C": return valueInCelsius;
                case "°F": return (valueInCelsius * 9 / 5) + 32;
                case "К": return valueInCelsius + 273.15;
                default: throw new ArgumentException($"Неизвестная единица температуры: {toUnit}");
            }
        }

        private double ConvertMass(double value, string fromUnit, string toUnit)
        {
            double valueInKilograms;

            switch (fromUnit)
            {
                case "кг": valueInKilograms = value; break;
                case "фунты": valueInKilograms = value * 0.453592; break;
                case "г": valueInKilograms = value / 1000; break;
                case "унции": valueInKilograms = value * 0.0283495; break;
                case "тонны": valueInKilograms = value * 1000; break;
                case "караты": valueInKilograms = value * 0.0002; break;
                case "миллиграммы": valueInKilograms = value / 1e6; break;
                default: throw new ArgumentException($"Неизвестная единица массы: {fromUnit}");
            }

            switch (toUnit)
            {
                case "кг": return valueInKilograms;
                case "фунты": return valueInKilograms / 0.453592;
                case "г": return valueInKilograms * 1000;
                case "унции": return valueInKilograms / 0.0283495;
                case "тонны": return valueInKilograms / 1000;
                case "караты": return valueInKilograms / 0.0002;
                case "миллиграммы": return valueInKilograms * 1e6;
                default: throw new ArgumentException($"Неизвестная единица массы: {toUnit}");
            }
        }
    }
}