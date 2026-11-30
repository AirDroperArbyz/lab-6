namespace TaxiStationUI
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnSortFuel = new System.Windows.Forms.Button();
            this.btnSearchSpeed = new System.Windows.Forms.Button();
            this.btnAddCar = new System.Windows.Forms.Button();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.txtMinSpeed = new System.Windows.Forms.TextBox();
            this.txtMaxSpeed = new System.Windows.Forms.TextBox();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtFuel = new System.Windows.Forms.TextBox();
            this.txtSpeed = new System.Windows.Forms.TextBox();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.dgvFleet = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblExtra = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFleet)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbType
            // 
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(28, 555);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(121, 21);
            this.cmbType.TabIndex = 0;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged_1);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(807, 68);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(75, 23);
            this.btnShowAll.TabIndex = 1;
            this.btnShowAll.Text = "Весь парк";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnSortFuel
            // 
            this.btnSortFuel.Location = new System.Drawing.Point(807, 97);
            this.btnSortFuel.Name = "btnSortFuel";
            this.btnSortFuel.Size = new System.Drawing.Size(149, 23);
            this.btnSortFuel.TabIndex = 2;
            this.btnSortFuel.Text = "Сортировать по расходу\n";
            this.btnSortFuel.UseVisualStyleBackColor = true;
            this.btnSortFuel.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnSearchSpeed
            // 
            this.btnSearchSpeed.Location = new System.Drawing.Point(28, 212);
            this.btnSearchSpeed.Name = "btnSearchSpeed";
            this.btnSearchSpeed.Size = new System.Drawing.Size(190, 23);
            this.btnSearchSpeed.TabIndex = 3;
            this.btnSearchSpeed.Text = "Найти по скорости";
            this.btnSearchSpeed.UseVisualStyleBackColor = true;
            this.btnSearchSpeed.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnAddCar
            // 
            this.btnAddCar.Location = new System.Drawing.Point(28, 526);
            this.btnAddCar.Name = "btnAddCar";
            this.btnAddCar.Size = new System.Drawing.Size(121, 23);
            this.btnAddCar.TabIndex = 4;
            this.btnAddCar.Text = "Добавить авто";
            this.btnAddCar.UseVisualStyleBackColor = true;
            this.btnAddCar.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Location = new System.Drawing.Point(25, 165);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(102, 13);
            this.lblTotalCost.TabIndex = 5;
            this.lblTotalCost.Text = "Общая стоимость:";
            // 
            // txtMinSpeed
            // 
            this.txtMinSpeed.Location = new System.Drawing.Point(224, 212);
            this.txtMinSpeed.Name = "txtMinSpeed";
            this.txtMinSpeed.Size = new System.Drawing.Size(130, 20);
            this.txtMinSpeed.TabIndex = 6;
            this.txtMinSpeed.TextChanged += new System.EventHandler(this.txtMinSpeed_TextChanged);
            // 
            // txtMaxSpeed
            // 
            this.txtMaxSpeed.Location = new System.Drawing.Point(367, 212);
            this.txtMaxSpeed.Name = "txtMaxSpeed";
            this.txtMaxSpeed.Size = new System.Drawing.Size(130, 20);
            this.txtMaxSpeed.TabIndex = 7;
            this.txtMaxSpeed.TextChanged += new System.EventHandler(this.txtMaxSpeed_TextChanged);
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(185, 555);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(100, 20);
            this.txtBrand.TabIndex = 8;
            this.txtBrand.TextChanged += new System.EventHandler(this.txtBrand_TextChanged);
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(291, 555);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(100, 20);
            this.txtModel.TabIndex = 9;
            this.txtModel.TextChanged += new System.EventHandler(this.txtModel_TextChanged);
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(397, 555);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(100, 20);
            this.txtPrice.TabIndex = 10;
            // 
            // txtFuel
            // 
            this.txtFuel.Location = new System.Drawing.Point(503, 555);
            this.txtFuel.Name = "txtFuel";
            this.txtFuel.Size = new System.Drawing.Size(100, 20);
            this.txtFuel.TabIndex = 11;
            // 
            // txtSpeed
            // 
            this.txtSpeed.Location = new System.Drawing.Point(609, 555);
            this.txtSpeed.Name = "txtSpeed";
            this.txtSpeed.Size = new System.Drawing.Size(100, 20);
            this.txtSpeed.TabIndex = 12;
            // 
            // txtExtra
            // 
            this.txtExtra.Location = new System.Drawing.Point(715, 555);
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.Size = new System.Drawing.Size(100, 20);
            this.txtExtra.TabIndex = 13;
            this.txtExtra.TextChanged += new System.EventHandler(this.txtExtra_TextChanged);
            // 
            // dgvFleet
            // 
            this.dgvFleet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFleet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFleet.Location = new System.Drawing.Point(28, 31);
            this.dgvFleet.Name = "dgvFleet";
            this.dgvFleet.Size = new System.Drawing.Size(744, 111);
            this.dgvFleet.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(182, 526);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "Марка";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(500, 526);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Расход";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(394, 526);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "Цена";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(288, 526);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "Модель";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(606, 526);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Макс скорость";
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Location = new System.Drawing.Point(712, 526);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(78, 13);
            this.lblExtra.TabIndex = 20;
            this.lblExtra.Text = "Доп свойство";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(221, 196);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 13);
            this.label7.TabIndex = 21;
            this.label7.Text = "Мин скорость";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(364, 196);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 13);
            this.label8.TabIndex = 22;
            this.label8.Text = "Макс скорость";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1374, 614);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvFleet);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.txtSpeed);
            this.Controls.Add(this.txtFuel);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.txtBrand);
            this.Controls.Add(this.txtMaxSpeed);
            this.Controls.Add(this.txtMinSpeed);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.btnAddCar);
            this.Controls.Add(this.btnSearchSpeed);
            this.Controls.Add(this.btnSortFuel);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.cmbType);
            this.Name = "MainForm";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFleet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnSearchSpeed;
        private System.Windows.Forms.Button btnAddCar;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.TextBox txtMinSpeed;
        private System.Windows.Forms.TextBox txtMaxSpeed;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtFuel;
        private System.Windows.Forms.TextBox txtSpeed;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.DataGridView dgvFleet;
        protected System.Windows.Forms.Button btnSortFuel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}

