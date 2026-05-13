using Microsoft.EntityFrameworkCore;
using PracticeWork6.Models;
using System.ComponentModel;
using OwnerModel = PracticeWork6.Models.Owner;

namespace PracticeWork6
{
    public class RealEstateForm : Form
    {
        private BindingList<RealEstateObject> objects = new();
        private BindingSource bindingSource = new();

        private List<OwnerModel> owners = new();
        private List<RentalStatus> statuses = new();

        private ListBox listBoxObjects = new();
        private ComboBox comboBoxOwners = new();
        private ComboBox comboBoxStatuses = new();

        private TextBox textBoxAddress = new();
        private TextBox textBoxType = new();

        private NumericUpDown numericArea = new();
        private NumericUpDown numericPrice = new();

        private CheckBox checkBoxRented = new();

        private Button buttonAdd = new();
        private Button buttonEdit = new();
        private Button buttonDelete = new();

        private ListView listViewObjects = new();
        private DataGridView dataGridViewObjects = new();

        public RealEstateForm()
        {
            Text = "PracticeWork6 — Облік нерухомості";
            Width = 1100;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();

            Load += RealEstateForm_Load;
            bindingSource.CurrentChanged += BindingSource_CurrentChanged;
        }

        private void RealEstateForm_Load(object? sender, EventArgs e)
        {
            InitializeDatabase();
            LoadDictionaries();
            RefreshData();
        }

        private void BuildInterface()
        {
            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };

            TabPage tabPage1 = new TabPage("CRUD");
            TabPage tabPage2 = new TabPage("ListView");
            TabPage tabPage3 = new TabPage("DataGridView");

            BuildCrudTab(tabPage1);
            BuildListViewTab(tabPage2);
            BuildGridTab(tabPage3);

            tabControl.TabPages.Add(tabPage1);
            tabControl.TabPages.Add(tabPage2);
            tabControl.TabPages.Add(tabPage3);

            Controls.Add(tabControl);
        }

        private void BuildCrudTab(TabPage tabPage)
        {
            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            listBoxObjects = new ListBox
            {
                Dock = DockStyle.Left,
                Width = 430
            };

            listBoxObjects.SelectedIndexChanged += ListBoxObjects_SelectedIndexChanged;

            TableLayoutPanel panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 2,
                RowCount = 8
            };

            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            numericArea.Minimum = 1;
            numericArea.Maximum = 10000;
            numericArea.DecimalPlaces = 2;
            numericArea.Dock = DockStyle.Fill;

            numericPrice.Minimum = 0;
            numericPrice.Maximum = 10000000;
            numericPrice.DecimalPlaces = 2;
            numericPrice.Increment = 500;
            numericPrice.Dock = DockStyle.Fill;

            comboBoxOwners.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStatuses.DropDownStyle = ComboBoxStyle.DropDownList;

            checkBoxRented.Text = "Об’єкт здано в оренду";

            buttonAdd.Text = "Додати";
            buttonEdit.Text = "Редагувати";
            buttonDelete.Text = "Видалити";

            buttonAdd.Click += ButtonAdd_Click;
            buttonEdit.Click += ButtonEdit_Click;
            buttonDelete.Click += ButtonDelete_Click;

            AddRow(panel, "Адреса:", textBoxAddress, 0);
            AddRow(panel, "Тип об’єкта:", textBoxType, 1);
            AddRow(panel, "Площа:", numericArea, 2);
            AddRow(panel, "Ціна за місяць:", numericPrice, 3);
            AddRow(panel, "Власник:", comboBoxOwners, 4);
            AddRow(panel, "Статус:", comboBoxStatuses, 5);
            AddRow(panel, "Оренда:", checkBoxRented, 6);

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill
            };

            buttonsPanel.Controls.Add(buttonAdd);
            buttonsPanel.Controls.Add(buttonEdit);
            buttonsPanel.Controls.Add(buttonDelete);

            panel.Controls.Add(new Label { Text = "Операції:", AutoSize = true }, 0, 7);
            panel.Controls.Add(buttonsPanel, 1, 7);

            mainPanel.Controls.Add(panel);
            mainPanel.Controls.Add(listBoxObjects);

            tabPage.Controls.Add(mainPanel);
        }

        private void BuildListViewTab(TabPage tabPage)
        {
            listViewObjects = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };

            listViewObjects.Columns.Add("ID", 50);
            listViewObjects.Columns.Add("Адреса", 250);
            listViewObjects.Columns.Add("Тип", 130);
            listViewObjects.Columns.Add("Площа", 90);
            listViewObjects.Columns.Add("Ціна", 120);
            listViewObjects.Columns.Add("Власник", 180);
            listViewObjects.Columns.Add("Статус", 130);

            tabPage.Controls.Add(listViewObjects);
        }

        private void BuildGridTab(TabPage tabPage)
        {
            dataGridViewObjects = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            tabPage.Controls.Add(dataGridViewObjects);
        }

        private void AddRow(TableLayoutPanel panel, string labelText, Control control, int row)
        {
            Label label = new Label
            {
                Text = labelText,
                AutoSize = true,
                Anchor = AnchorStyles.Left
            };

            control.Dock = DockStyle.Fill;

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            panel.Controls.Add(label, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void InitializeDatabase()
        {
            using AppDbContext db = new AppDbContext();

            db.Database.EnsureCreated();

            if (!db.Owners.Any())
            {
                OwnerModel owner1 = new OwnerModel
                {
                    FullName = "Іваненко Олег Петрович",
                    Phone = "+380501112233",
                    Email = "ivanenko@example.com"
                };

                OwnerModel owner2 = new OwnerModel
                {
                    FullName = "Петренко Марія Іванівна",
                    Phone = "+380672223344",
                    Email = "petrenko@example.com"
                };

                RentalStatus status1 = new RentalStatus { Name = "Вільний" };
                RentalStatus status2 = new RentalStatus { Name = "Орендовано" };
                RentalStatus status3 = new RentalStatus { Name = "Зарезервовано" };

                db.Owners.AddRange(owner1, owner2);
                db.RentalStatuses.AddRange(status1, status2, status3);

                db.RealEstateObjects.AddRange(
                    new RealEstateObject
                    {
                        Address = "м. Київ, вул. Хрещатик, 12",
                        PropertyType = "Квартира",
                        Area = 48.5m,
                        MonthlyPrice = 18000m,
                        IsRented = false,
                        Owner = owner1,
                        RentalStatus = status1
                    },
                    new RealEstateObject
                    {
                        Address = "м. Львів, просп. Свободи, 25",
                        PropertyType = "Офіс",
                        Area = 75m,
                        MonthlyPrice = 32000m,
                        IsRented = true,
                        Owner = owner2,
                        RentalStatus = status2
                    }
                );

                db.SaveChanges();
            }
        }

        private void LoadDictionaries()
        {
            using AppDbContext db = new AppDbContext();

            owners = db.Owners.OrderBy(x => x.FullName).ToList();
            statuses = db.RentalStatuses.OrderBy(x => x.Name).ToList();

            comboBoxOwners.DataSource = owners;
            comboBoxOwners.DisplayMember = nameof(OwnerModel.FullName);
            comboBoxOwners.ValueMember = nameof(OwnerModel.OwnerId);

            comboBoxStatuses.DataSource = statuses;
            comboBoxStatuses.DisplayMember = nameof(RentalStatus.Name);
            comboBoxStatuses.ValueMember = nameof(RentalStatus.RentalStatusId);
        }

        private void RefreshData()
        {
            using AppDbContext db = new AppDbContext();

            List<RealEstateObject> data = db.RealEstateObjects
                .Include(x => x.Owner)
                .Include(x => x.RentalStatus)
                .OrderBy(x => x.RealEstateObjectId)
                .ToList();

            objects = new BindingList<RealEstateObject>(data);
            bindingSource.DataSource = objects;

            listBoxObjects.DataSource = bindingSource;
            listBoxObjects.DisplayMember = nameof(RealEstateObject.ShortInfo);

            dataGridViewObjects.DataSource = bindingSource;

            RefreshListView();

            if (objects.Count > 0)
            {
                bindingSource.Position = 0;
            }
        }

        private void RefreshListView()
        {
            listViewObjects.Items.Clear();

            foreach (RealEstateObject obj in objects)
            {
                ListViewItem item = new ListViewItem(obj.RealEstateObjectId.ToString());

                item.SubItems.Add(obj.Address);
                item.SubItems.Add(obj.PropertyType);
                item.SubItems.Add(obj.Area.ToString("0.00"));
                item.SubItems.Add(obj.MonthlyPrice.ToString("0.00"));
                item.SubItems.Add(obj.OwnerName);
                item.SubItems.Add(obj.StatusName);

                listViewObjects.Items.Add(item);
            }
        }

        private void BindingSource_CurrentChanged(object? sender, EventArgs e)
        {
            FillFormFromSelectedObject();
        }

        private void ListBoxObjects_SelectedIndexChanged(object? sender, EventArgs e)
        {
            FillFormFromSelectedObject();
        }

        private void FillFormFromSelectedObject()
        {
            if (bindingSource.Current is not RealEstateObject selected)
            {
                return;
            }

            textBoxAddress.Text = selected.Address;
            textBoxType.Text = selected.PropertyType;
            numericArea.Value = selected.Area;
            numericPrice.Value = selected.MonthlyPrice;
            checkBoxRented.Checked = selected.IsRented;

            comboBoxOwners.SelectedValue = selected.OwnerId;
            comboBoxStatuses.SelectedValue = selected.RentalStatusId;
        }

        private void ButtonAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            using AppDbContext db = new AppDbContext();

            RealEstateObject obj = new RealEstateObject
            {
                Address = textBoxAddress.Text.Trim(),
                PropertyType = textBoxType.Text.Trim(),
                Area = numericArea.Value,
                MonthlyPrice = numericPrice.Value,
                IsRented = checkBoxRented.Checked,
                OwnerId = (int)comboBoxOwners.SelectedValue,
                RentalStatusId = (int)comboBoxStatuses.SelectedValue
            };

            db.RealEstateObjects.Add(obj);
            db.SaveChanges();

            RefreshData();
        }

        private void ButtonEdit_Click(object? sender, EventArgs e)
        {
            if (bindingSource.Current is not RealEstateObject selected)
            {
                MessageBox.Show("Оберіть об’єкт для редагування.");
                return;
            }

            if (!ValidateForm())
            {
                return;
            }

            using AppDbContext db = new AppDbContext();

            RealEstateObject? obj = db.RealEstateObjects
                .FirstOrDefault(x => x.RealEstateObjectId == selected.RealEstateObjectId);

            if (obj == null)
            {
                MessageBox.Show("Об’єкт не знайдено.");
                return;
            }

            obj.Address = textBoxAddress.Text.Trim();
            obj.PropertyType = textBoxType.Text.Trim();
            obj.Area = numericArea.Value;
            obj.MonthlyPrice = numericPrice.Value;
            obj.IsRented = checkBoxRented.Checked;
            obj.OwnerId = (int)comboBoxOwners.SelectedValue;
            obj.RentalStatusId = (int)comboBoxStatuses.SelectedValue;

            db.SaveChanges();

            RefreshData();
        }

        private void ButtonDelete_Click(object? sender, EventArgs e)
        {
            if (bindingSource.Current is not RealEstateObject selected)
            {
                MessageBox.Show("Оберіть об’єкт для видалення.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Видалити обраний об’єкт?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            using AppDbContext db = new AppDbContext();

            RealEstateObject? obj = db.RealEstateObjects
                .FirstOrDefault(x => x.RealEstateObjectId == selected.RealEstateObjectId);

            if (obj != null)
            {
                db.RealEstateObjects.Remove(obj);
                db.SaveChanges();
            }

            RefreshData();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxAddress.Text))
            {
                MessageBox.Show("Введіть адресу.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxType.Text))
            {
                MessageBox.Show("Введіть тип нерухомості.");
                return false;
            }

            if (comboBoxOwners.SelectedValue == null)
            {
                MessageBox.Show("Оберіть власника.");
                return false;
            }

            if (comboBoxStatuses.SelectedValue == null)
            {
                MessageBox.Show("Оберіть статус.");
                return false;
            }

            return true;
        }
    }
}