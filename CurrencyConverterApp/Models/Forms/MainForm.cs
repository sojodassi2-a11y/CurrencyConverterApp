using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private Panel sidePanel;
        private Panel contentPanel;
        private bool menuOpen = true;

        private JsonRateService rateService = new JsonRateService();
        private CurrencyConverterService converterService = new CurrencyConverterService();
        private FavoritesManager favoritesManager = new FavoritesManager();

        public MainForm()
        {
            InitializeComponent();
            BuildLayout();
            LoadInitialRates();
            ShowRatesScreen();
        }

        private void BuildLayout()
        {
            this.Text = "Currency Converter";
            this.Size = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.No;
            this.RightToLeftLayout = false;

            sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Right;
            sidePanel.Width = 200;
            sidePanel.BackColor = Color.FromArgb(240, 244, 248);

            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.White;

            Button btnToggle = new Button();
            btnToggle.Text = "Menu";
            btnToggle.Dock = DockStyle.Top;
            btnToggle.Height = 45;
            btnToggle.Click += OnToggleMenu;

            Button btnRates = MakeMenuButton("Rates", 60);
            Button btnConvert = MakeMenuButton("Converter", 110);
            Button btnFavorites = MakeMenuButton("Favorites", 160);
            Button btnHistory = MakeMenuButton("History", 210);

            btnRates.Click += OnShowRates;
            btnConvert.Click += OnShowConvert;
            btnFavorites.Click += OnShowFavorites;
            btnHistory.Click += OnShowHistory;

            sidePanel.Controls.Add(btnHistory);
            sidePanel.Controls.Add(btnFavorites);
            sidePanel.Controls.Add(btnConvert);
            sidePanel.Controls.Add(btnRates);
            sidePanel.Controls.Add(btnToggle);

            this.Controls.Add(contentPanel);
            this.Controls.Add(sidePanel);
        }

        private void OnToggleMenu(object sender, EventArgs e)
        {
            menuOpen = !menuOpen;
            sidePanel.Width = menuOpen ? 200 : 55;
        }

        private void OnShowRates(object sender, EventArgs e)
        {
            ShowRatesScreen();
        }

        private void OnShowConvert(object sender, EventArgs e)
        {
            ShowConvertScreen();
        }

        private void OnShowFavorites(object sender, EventArgs e)
        {
            ShowFavoritesScreen();
        }

        private void OnShowHistory(object sender, EventArgs e)
        {
            ShowHistoryScreen();
        }

        private Button MakeMenuButton(string text, int top)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Top = top;
            btn.Left = 10;
            btn.Width = 175;
            btn.Height = 40;
            btn.TextAlign = ContentAlignment.MiddleRight;
            return btn;
        }

        private void LoadInitialRates()
        {
            List<string> errors = new List<string>();
            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            rateService.LoadFolder(dataFolder, errors);
        }

        private void ShowRatesScreen()
        {
            contentPanel.Controls.Clear();

            Label lblCount = new Label();
            lblCount.Text = "Days loaded: " + rateService.RatesByDate.Count;
            lblCount.Font = new Font("Tahoma", 11, FontStyle.Bold);
            lblCount.Location = new Point(25, 20);
            lblCount.AutoSize = true;

            Button btnImport = new Button();
            btnImport.Text = "Import JSON";
            btnImport.Location = new Point(230, 15);
            btnImport.Size = new Size(165, 34);
            btnImport.Click += OnImportJson;

            DataGridView grid = new DataGridView();
            grid.Location = new Point(25, 65);
            grid.Size = new Size(710, 470);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.Add("Currency", "Currency");
            grid.Columns.Add("Rate", "Rate vs USD");
            grid.Columns.Add("Date", "Date");

            DailyRateRecord latest = rateService.GetLatest();
            if (latest != null && latest.Rates != null)
            {
                foreach (KeyValuePair<string, decimal> item in latest.Rates)
                {
                    string formattedRate = item.Value.ToString("0.0000", CultureInfo.InvariantCulture);
                    grid.Rows.Add(item.Key, formattedRate, latest.Date);
                }
            }

            contentPanel.Controls.Add(lblCount);
            contentPanel.Controls.Add(btnImport);
            contentPanel.Controls.Add(grid);
        }

        private void OnImportJson(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "JSON Files (*.json)|*.json";
            dlg.Multiselect = true;

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            List<string> errors = new List<string>();
            int imported = rateService.ImportFiles(dlg.FileNames, errors);

            ShowRatesScreen();

            string msg = "Imported " + imported + " file(s).";
            if (errors.Count > 0)
                msg += Environment.NewLine + "Errors:" + Environment.NewLine + string.Join(Environment.NewLine, errors);

            MessageBox.Show(msg, "Import Result");
        }

        private void ShowConvertScreen()
        {
            contentPanel.Controls.Clear();

            DailyRateRecord latest = rateService.GetLatest();
            if (latest == null || latest.Rates == null || latest.Rates.Count == 0)
            {
                Label lblEmpty = new Label();
                lblEmpty.Text = "Import JSON files first from the Rates screen.";
                lblEmpty.Font = new Font("Tahoma", 11, FontStyle.Bold);
                lblEmpty.Location = new Point(25, 30);
                lblEmpty.AutoSize = true;
                contentPanel.Controls.Add(lblEmpty);
                return;
            }

            List<string> currencies = new List<string>(latest.Rates.Keys);
            currencies.Sort();

            Label lblAmount = new Label();
            lblAmount.Text = "Amount:";
            lblAmount.Location = new Point(30, 30);
            lblAmount.AutoSize = true;

            TextBox txtAmount = new TextBox();
            txtAmount.Name = "txtAmount";
            txtAmount.Location = new Point(120, 27);
            txtAmount.Size = new Size(160, 26);
            txtAmount.Text = "100";

            Label lblFrom = new Label();
            lblFrom.Text = "From:";
            lblFrom.Location = new Point(30, 75);
            lblFrom.AutoSize = true;

            ComboBox cmbFrom = new ComboBox();
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Location = new Point(120, 72);
            cmbFrom.Size = new Size(160, 26);
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = 0; i < currencies.Count; i++)
                cmbFrom.Items.Add(currencies[i]);
            if (cmbFrom.Items.Count > 0)
                cmbFrom.SelectedIndex = 0;

            Label lblTo = new Label();
            lblTo.Text = "To:";
            lblTo.Location = new Point(30, 120);
            lblTo.AutoSize = true;

            ComboBox cmbTo = new ComboBox();
            cmbTo.Name = "cmbTo";
            cmbTo.Location = new Point(120, 117);
            cmbTo.Size = new Size(160, 26);
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = 0; i < currencies.Count; i++)
                cmbTo.Items.Add(currencies[i]);
            if (cmbTo.Items.Count > 1)
                cmbTo.SelectedIndex = 1;
            else if (cmbTo.Items.Count > 0)
                cmbTo.SelectedIndex = 0;

            Button btnConvert = new Button();
            btnConvert.Text = "Convert";
            btnConvert.Location = new Point(120, 165);
            btnConvert.Size = new Size(110, 36);
            btnConvert.Click += OnConvertClick;

            Button btnFav = new Button();
            btnFav.Text = "Add Favorite";
            btnFav.Location = new Point(240, 165);
            btnFav.Size = new Size(130, 36);
            btnFav.Click += OnAddFavoriteClick;

            Label lblResult = new Label();
            lblResult.Name = "lblResult";
            lblResult.Font = new Font("Tahoma", 12, FontStyle.Bold);
            lblResult.Location = new Point(30, 225);
            lblResult.Size = new Size(620, 35);

            contentPanel.Controls.Add(lblAmount);
            contentPanel.Controls.Add(txtAmount);
            contentPanel.Controls.Add(lblFrom);
            contentPanel.Controls.Add(cmbFrom);
            contentPanel.Controls.Add(lblTo);
            contentPanel.Controls.Add(cmbTo);
            contentPanel.Controls.Add(btnConvert);
            contentPanel.Controls.Add(btnFav);
            contentPanel.Controls.Add(lblResult);
        }

        private void OnConvertClick(object sender, EventArgs e)
        {
            TextBox txtAmount = contentPanel.Controls["txtAmount"] as TextBox;
            ComboBox cmbFrom = contentPanel.Controls["cmbFrom"] as ComboBox;
            ComboBox cmbTo = contentPanel.Controls["cmbTo"] as ComboBox;
            Label lblResult = contentPanel.Controls["lblResult"] as Label;

            if (txtAmount == null || cmbFrom == null || cmbTo == null || lblResult == null)
                return;
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string rawAmount = txtAmount.Text.Trim().Replace(',', '.');
            decimal amount;
            if (!decimal.TryParse(rawAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
            {
                lblResult.Text = "Enter a valid number.";
                return;
            }

            DailyRateRecord latest = rateService.GetLatest();
            decimal result;
            string error;
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (converterService.Convert(latest, from, to, amount, out result, out error))
            {
                string formatted = result.ToString("0.0000", CultureInfo.InvariantCulture);
                lblResult.Text = "Result: " + formatted + " " + to;
            }
            else
            {
                lblResult.Text = error;
            }
        }

        private void OnAddFavoriteClick(object sender, EventArgs e)
        {
            ComboBox cmbFrom = contentPanel.Controls["cmbFrom"] as ComboBox;
            ComboBox cmbTo = contentPanel.Controls["cmbTo"] as ComboBox;

            if (cmbFrom == null || cmbTo == null)
                return;
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            if (favoritesManager.AddPair(from, to))
                MessageBox.Show("Added to favorites.");
            else
                MessageBox.Show("Pair already exists or is invalid.");
        }

        private void ShowFavoritesScreen()
        {
            contentPanel.Controls.Clear();

            ListBox lst = new ListBox();
            lst.Name = "lstFavorites";
            lst.Location = new Point(25, 25);
            lst.Size = new Size(320, 340);

            foreach (string pair in favoritesManager.Pairs)
                lst.Items.Add(pair);

            Button btnRemove = new Button();
            btnRemove.Text = "Remove Selected";
            btnRemove.Location = new Point(25, 380);
            btnRemove.Size = new Size(140, 35);
            btnRemove.Click += OnRemoveFavoriteClick;

            contentPanel.Controls.Add(lst);
            contentPanel.Controls.Add(btnRemove);
        }

        private void OnRemoveFavoriteClick(object sender, EventArgs e)
        {
            ListBox lst = contentPanel.Controls["lstFavorites"] as ListBox;
            if (lst != null && lst.SelectedIndex >= 0)
            {
                favoritesManager.RemoveAt(lst.SelectedIndex);
                ShowFavoritesScreen();
            }
        }

        private void ShowHistoryScreen()
        {
            contentPanel.Controls.Clear();

            DataGridView grid = new DataGridView();
            grid.Location = new Point(25, 25);
            grid.Size = new Size(710, 470);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.Add("Date", "Date");
            grid.Columns.Add("CurrenciesCount", "Currencies");

            foreach (KeyValuePair<DateTime, DailyRateRecord> pair in rateService.RatesByDate)
            {
                int count = pair.Value.Rates != null ? pair.Value.Rates.Count : 0;
                grid.Rows.Add(pair.Key.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), count);
            }

            contentPanel.Controls.Add(grid);
        }
    }
}