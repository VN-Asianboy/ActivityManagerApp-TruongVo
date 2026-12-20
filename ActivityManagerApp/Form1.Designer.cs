namespace ActivityManagerApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvActivities = new DataGridView();
            btnAddActivity = new Button();
            pnlHeader = new Panel();
            lblTitle = new Label();
            txtTitle = new TextBox();
            dtpAddActivityDateTime = new DateTimePicker();
            txtCost = new TextBox();
            lblDateTime = new Label();
            lblTitl = new Label();
            lblCost = new Label();
            rdoFitness = new RadioButton();
            txtLocation = new TextBox();
            rdoEntertainment = new RadioButton();
            txtMinParticipants = new TextBox();
            groupBox1 = new GroupBox();
            roundedPanel1 = new ActivityManagerApp.Controls.RoundedPanel();
            dtpSearchDate = new DateTimePicker();
            cmbActivityType = new ComboBox();
            btnExportActivities = new Button();
            btnLoadActivities = new Button();
            cmbSearchCondition = new ComboBox();
            btnSearchDate = new Button();
            roundedPanel2 = new ActivityManagerApp.Controls.RoundedPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvActivities).BeginInit();
            pnlHeader.SuspendLayout();
            roundedPanel1.SuspendLayout();
            roundedPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvActivities
            // 
            dgvActivities.AccessibleName = "dgvActivities";
            dgvActivities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivities.Location = new Point(12, 419);
            dgvActivities.Name = "dgvActivities";
            dgvActivities.Size = new Size(1060, 230);
            dgvActivities.TabIndex = 4;
            // 
            // btnAddActivity
            // 
            btnAddActivity.AccessibleName = "btnAddActivity";
            btnAddActivity.Location = new Point(23, 201);
            btnAddActivity.Name = "btnAddActivity";
            btnAddActivity.Size = new Size(277, 33);
            btnAddActivity.TabIndex = 5;
            btnAddActivity.Text = "Add Activity";
            btnAddActivity.UseVisualStyleBackColor = true;
            btnAddActivity.Click += AddActivity_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.AliceBlue;
            pnlHeader.BorderStyle = BorderStyle.Fixed3D;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1084, 75);
            pnlHeader.TabIndex = 10;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(370, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(382, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ACTIVITY MANAGER";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(166, 44);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(196, 23);
            txtTitle.TabIndex = 12;
            // 
            // dtpAddActivityDateTime
            // 
            dtpAddActivityDateTime.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpAddActivityDateTime.Format = DateTimePickerFormat.Custom;
            dtpAddActivityDateTime.Location = new Point(166, 7);
            dtpAddActivityDateTime.Name = "dtpAddActivityDateTime";
            dtpAddActivityDateTime.Size = new Size(200, 23);
            dtpAddActivityDateTime.TabIndex = 15;
            // 
            // txtCost
            // 
            txtCost.Location = new Point(166, 82);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(196, 23);
            txtCost.TabIndex = 16;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Microsoft Sans Serif", 12F);
            lblDateTime.Location = new Point(23, 10);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(113, 20);
            lblDateTime.TabIndex = 17;
            lblDateTime.Text = "Date and Time";
            lblDateTime.Click += lblDateTime_Click;
            // 
            // lblTitl
            // 
            lblTitl.AutoSize = true;
            lblTitl.Font = new Font("Microsoft Sans Serif", 12F);
            lblTitl.Location = new Point(23, 47);
            lblTitl.Name = "lblTitl";
            lblTitl.Size = new Size(38, 20);
            lblTitl.TabIndex = 18;
            lblTitl.Text = "Title";
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.Font = new Font("Microsoft Sans Serif", 12F);
            lblCost.Location = new Point(23, 82);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(65, 20);
            lblCost.TabIndex = 19;
            lblCost.Text = "Cost ($)";
            // 
            // rdoFitness
            // 
            rdoFitness.AutoSize = true;
            rdoFitness.Location = new Point(27, 126);
            rdoFitness.Name = "rdoFitness";
            rdoFitness.Size = new Size(61, 19);
            rdoFitness.TabIndex = 20;
            rdoFitness.TabStop = true;
            rdoFitness.Text = "Fitness";
            rdoFitness.UseVisualStyleBackColor = true;
            rdoFitness.CheckedChanged += ActivityType_CheckedChanged;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(27, 160);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(273, 23);
            txtLocation.TabIndex = 21;
            txtLocation.Text = "Locations";
            txtLocation.TextChanged += txtLocation_TextChanged;
            // 
            // rdoEntertainment
            // 
            rdoEntertainment.AutoSize = true;
            rdoEntertainment.Location = new Point(262, 126);
            rdoEntertainment.Name = "rdoEntertainment";
            rdoEntertainment.Size = new Size(100, 19);
            rdoEntertainment.TabIndex = 23;
            rdoEntertainment.TabStop = true;
            rdoEntertainment.Text = "Entertainment";
            rdoEntertainment.UseVisualStyleBackColor = true;
            rdoEntertainment.CheckedChanged += ActivityType_CheckedChanged;
            // 
            // txtMinParticipants
            // 
            txtMinParticipants.Location = new Point(27, 160);
            txtMinParticipants.Name = "txtMinParticipants";
            txtMinParticipants.Size = new Size(196, 23);
            txtMinParticipants.TabIndex = 24;
            txtMinParticipants.Text = "MinParticipate";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, 384);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1084, 280);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Text = "Activities Overview";
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.Gainsboro;
            roundedPanel1.BorderColor = Color.LightGray;
            roundedPanel1.BorderSize = 1;
            roundedPanel1.Controls.Add(label3);
            roundedPanel1.Controls.Add(label2);
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Controls.Add(dtpSearchDate);
            roundedPanel1.Controls.Add(cmbActivityType);
            roundedPanel1.Controls.Add(btnExportActivities);
            roundedPanel1.Controls.Add(btnLoadActivities);
            roundedPanel1.Controls.Add(cmbSearchCondition);
            roundedPanel1.Controls.Add(btnSearchDate);
            roundedPanel1.CornerRadius = 15;
            roundedPanel1.Location = new Point(12, 94);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(508, 253);
            roundedPanel1.TabIndex = 27;
            // 
            // dtpSearchDate
            // 
            dtpSearchDate.Location = new Point(237, 12);
            dtpSearchDate.Name = "dtpSearchDate";
            dtpSearchDate.Size = new Size(200, 23);
            dtpSearchDate.TabIndex = 7;
            dtpSearchDate.ValueChanged += dtpSearchDate_ValueChanged;
            // 
            // cmbActivityType
            // 
            cmbActivityType.AccessibleName = "Activities Type";
            cmbActivityType.FormattingEnabled = true;
            cmbActivityType.Location = new Point(237, 85);
            cmbActivityType.Name = "cmbActivityType";
            cmbActivityType.Size = new Size(154, 23);
            cmbActivityType.TabIndex = 0;
            // 
            // btnExportActivities
            // 
            btnExportActivities.Location = new Point(32, 185);
            btnExportActivities.Name = "btnExportActivities";
            btnExportActivities.Size = new Size(147, 49);
            btnExportActivities.TabIndex = 9;
            btnExportActivities.Text = "Export Activities";
            btnExportActivities.UseVisualStyleBackColor = true;
            btnExportActivities.Click += btnExportActivities_Click;
            // 
            // btnLoadActivities
            // 
            btnLoadActivities.AccessibleName = "btnLoadActivities";
            btnLoadActivities.Location = new Point(32, 126);
            btnLoadActivities.Name = "btnLoadActivities";
            btnLoadActivities.Size = new Size(149, 39);
            btnLoadActivities.TabIndex = 1;
            btnLoadActivities.Text = "Load Activities";
            btnLoadActivities.UseVisualStyleBackColor = true;
            btnLoadActivities.Click += LoadActivities_Click;
            // 
            // cmbSearchCondition
            // 
            cmbSearchCondition.FormattingEnabled = true;
            cmbSearchCondition.Location = new Point(237, 50);
            cmbSearchCondition.Name = "cmbSearchCondition";
            cmbSearchCondition.Size = new Size(154, 23);
            cmbSearchCondition.TabIndex = 8;
            cmbSearchCondition.Text = "Search Criteria";
            // 
            // btnSearchDate
            // 
            btnSearchDate.AccessibleName = "btnSearchDate";
            btnSearchDate.Location = new Point(237, 126);
            btnSearchDate.Name = "btnSearchDate";
            btnSearchDate.Size = new Size(149, 39);
            btnSearchDate.TabIndex = 6;
            btnSearchDate.Text = "Search by Date";
            btnSearchDate.UseVisualStyleBackColor = true;
            btnSearchDate.Click += SearchDate_Click;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.Gainsboro;
            roundedPanel2.BorderColor = Color.LightGray;
            roundedPanel2.BorderSize = 1;
            roundedPanel2.Controls.Add(lblDateTime);
            roundedPanel2.Controls.Add(btnAddActivity);
            roundedPanel2.Controls.Add(txtMinParticipants);
            roundedPanel2.Controls.Add(txtTitle);
            roundedPanel2.Controls.Add(rdoEntertainment);
            roundedPanel2.Controls.Add(dtpAddActivityDateTime);
            roundedPanel2.Controls.Add(txtLocation);
            roundedPanel2.Controls.Add(txtCost);
            roundedPanel2.Controls.Add(rdoFitness);
            roundedPanel2.Controls.Add(lblTitl);
            roundedPanel2.Controls.Add(lblCost);
            roundedPanel2.CornerRadius = 15;
            roundedPanel2.Location = new Point(556, 94);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Size = new Size(508, 253);
            roundedPanel2.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F);
            label1.Location = new Point(28, 12);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 18;
            label1.Text = "Search Date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F);
            label2.Location = new Point(28, 50);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 19;
            label2.Text = "Search Criteria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.Location = new Point(28, 86);
            label3.Name = "label3";
            label3.Size = new Size(151, 20);
            label3.TabIndex = 20;
            label3.Text = "Search Activity Type";
            // 
            // Form1
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1084, 661);
            Controls.Add(roundedPanel2);
            Controls.Add(roundedPanel1);
            Controls.Add(pnlHeader);
            Controls.Add(dgvActivities);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Activity Manager";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActivities).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            roundedPanel2.ResumeLayout(false);
            roundedPanel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private DataGridView dgvActivities;
        private Button btnAddActivity;
        private Panel pnlHeader;
        private Label lblTitle;
        private TextBox txtTitle;
        private DateTimePicker dtpAddActivityDateTime;
        private TextBox txtCost;
        private Label lblDateTime;
        private Label lblTitl;
        private Label lblCost;
        private RadioButton rdoFitness;
        private TextBox txtLocation;
        private RadioButton rdoEntertainment;
        private TextBox txtMinParticipants;
        private GroupBox groupBox1;
        private Controls.RoundedPanel roundedPanel1;
        private DateTimePicker dtpSearchDate;
        private ComboBox cmbActivityType;
        private Button btnExportActivities;
        private Button btnLoadActivities;
        private ComboBox cmbSearchCondition;
        private Button btnSearchDate;
        private Controls.RoundedPanel roundedPanel2;
        private Label label2;
        private Label label1;
        private Label label3;
    }
}
