using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using BusinessObjects;
using ServiceLayer;

namespace TaxiStationUI
{
    public partial class MainForm : Form
    {
        private readonly ITaxiService _service;

        public MainForm()
        {
            InitializeComponent();
            EnsureXmlFileExists(); 

            _service = new TaxiService();
            cmbType.Items.AddRange(new object[] { "Sedan", "Minivan", "Electric" });
            cmbType.SelectedIndex = 0;

            btnShowAll.Click -= btnShowAll_Click;
            btnShowAll.Click += btnShowAll_Click;

            btnSortFuel.Click -= btnSortFuel_Click;
            btnSortFuel.Click += btnSortFuel_Click;

            btnSearchSpeed.Click -= btnSearchSpeed_Click;
            btnSearchSpeed.Click += btnSearchSpeed_Click;

            btnAddCar.Click -= btnAddCar_Click;
            btnAddCar.Click += btnAddCar_Click;

            RefreshGrid(_service.GetFleet());
        }

        private void EnsureXmlFileExists()
        {
            if (!File.Exists("fleet.xml"))
            {
                string defaultXml =
@"<?xml version=""1.0"" encoding=""utf-8""?>
<Fleet>
  <Car Type=""Sedan"">
    <Brand>Toyota</Brand>
    <Model>Camry</Model>
    <Price>28000</Price>
    <FuelConsumption>7.8</FuelConsumption>
    <MaxSpeed>210</MaxSpeed>
    <ExtraParam>480</ExtraParam>
  </Car>
  <Car Type=""Minivan"">
    <Brand>Hyundai</Brand>
    <Model>Staria</Model>
    <Price>42000</Price>
    <FuelConsumption>9.5</FuelConsumption>
    <MaxSpeed>185</MaxSpeed>
    <ExtraParam>7</ExtraParam>
  </Car>
  <Car Type=""Electric"">
    <Brand>Tesla</Brand>
    <Model>Model 3</Model>
    <Price>39000</Price>
    <FuelConsumption>14.5</FuelConsumption>
    <MaxSpeed>225</MaxSpeed>
    <ExtraParam>560</ExtraParam>
  </Car>
</Fleet>";
                File.WriteAllText("fleet.xml", defaultXml);
            }
        }

        private void RefreshGrid(List<Car> cars)
        {
            dgvFleet.DataSource = null;
            dgvFleet.DataSource = cars.Select(c => new
            {
                Тип = c.CarType,
                Марка = c.Brand,
                Модель = c.Model,
                Цена = c.Price,
                Расход = c.FuelConsumption,
                МаксСкорость = c.MaxSpeed,
                Особенность = c.GetDetails()
            }).ToList();

            lblTotalCost.Text = $"Общая стоимость автопарка: {_service.CalculateTotalCost():F2}$";
        }

        private void btnShowAll_Click(object sender, EventArgs e) =>
            RefreshGrid(_service.GetFleet());

        private void btnSortFuel_Click(object sender, EventArgs e) =>
            RefreshGrid(_service.GetSortedByFuelConsumption());

        private void btnSearchSpeed_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMinSpeed.Text, out int min) && int.TryParse(txtMaxSpeed.Text, out int max))
            {
                var found = _service.FindBySpeedRange(min, max);
                if (found.Count == 0)
                    MessageBox.Show("Автомобили в заданном диапазоне не найдены.");
                RefreshGrid(found);
            }
            else
            {
                MessageBox.Show("Введите корректные целые числа для минимальной и максимальной скорости.");
            }
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            try
            {
                Car newCar;
                switch (cmbType.SelectedItem?.ToString())
                {
                    case "Sedan": newCar = new Sedan(); break;
                    case "Minivan": newCar = new Minivan(); break;
                    default: newCar = new ElectricCar(); break;
                }

                double price = double.Parse(txtPrice.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                double fuel = double.Parse(txtFuel.Text.Replace(',', '.'), CultureInfo.InvariantCulture);

                newCar.Brand = txtBrand.Text;
                newCar.Model = txtModel.Text;
                newCar.Price = price;
                newCar.FuelConsumption = fuel;
                newCar.MaxSpeed = int.Parse(txtSpeed.Text);
                newCar.ExtraParam = int.Parse(txtExtra.Text);

                _service.AddCar(newCar);
                RefreshGrid(_service.GetFleet());
                MessageBox.Show("Автомобиль успешно добавлен и сохранен в XML!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка валидации или ввода:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbType.SelectedItem?.ToString())
            {
                case "Sedan":
                    lblExtra.Text = "Объем багажника (л):";
                    break;
                case "Minivan":
                    lblExtra.Text = "Кол-во мест:";
                    break;
                case "Electric":
                    lblExtra.Text = "Запас хода (км):";
                    break;
            }
        }

        private void cmbType_SelectedIndexChanged_1(object sender, EventArgs e) => cmbType_SelectedIndexChanged(sender, e);
        private void btnShowAll_Click_1(object sender, EventArgs e) => btnShowAll_Click(sender, e);
        private void btnSortFuel_Click_1(object sender, EventArgs e) => btnSortFuel_Click(sender, e);
        private void btnSearchSpeed_Click_1(object sender, EventArgs e) => btnSearchSpeed_Click(sender, e);

        private void txtExtra_TextChanged(object sender, EventArgs e) { }
        private void txtMaxSpeed_TextChanged(object sender, EventArgs e) { }
        private void txtBrand_TextChanged(object sender, EventArgs e) { }
        private void txtModel_TextChanged(object sender, EventArgs e) { }
        private void txtMinSpeed_TextChanged(object sender, EventArgs e) { }
    }
}
