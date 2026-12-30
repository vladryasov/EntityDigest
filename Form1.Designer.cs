namespace EntityDigest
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnSave = new Button();
            btnDelDigest = new Button();
            btnAddDigest = new Button();
            dataGridView1 = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            digestNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            isActiveDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            digestBindingSource = new BindingSource(components);
            btnRead = new Button();
            menuStrip1 = new MenuStrip();
            toolStripTextBox1 = new ToolStripTextBox();
            tabPage2 = new TabPage();
            btnDelSlide = new Button();
            progressBar1 = new ProgressBar();
            btnAuto = new Button();
            btnAddSlide = new Button();
            dataGridView2 = new DataGridView();
            bindingSource1 = new BindingSource(components);
            openFileDialog1 = new OpenFileDialog();
            idDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            pictureNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pictureBinDataGridViewImageColumn = new DataGridViewImageColumn();
            IdDigest = new DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)digestBindingSource).BeginInit();
            menuStrip1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(784, 561);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnSave);
            tabPage1.Controls.Add(btnDelDigest);
            tabPage1.Controls.Add(btnAddDigest);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(btnRead);
            tabPage1.Controls.Add(menuStrip1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(776, 533);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Дайджесты";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(671, 6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelDigest
            // 
            btnDelDigest.Location = new Point(168, 6);
            btnDelDigest.Name = "btnDelDigest";
            btnDelDigest.Size = new Size(75, 23);
            btnDelDigest.TabIndex = 3;
            btnDelDigest.Text = "Удалить";
            btnDelDigest.UseVisualStyleBackColor = true;
            btnDelDigest.Click += btnDelDigest_Click;
            // 
            // btnAddDigest
            // 
            btnAddDigest.Location = new Point(87, 6);
            btnAddDigest.Name = "btnAddDigest";
            btnAddDigest.Size = new Size(75, 23);
            btnAddDigest.TabIndex = 2;
            btnAddDigest.Text = "Добавить";
            btnAddDigest.UseVisualStyleBackColor = true;
            btnAddDigest.Click += btnAddDigest_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, digestNameDataGridViewTextBoxColumn, isActiveDataGridViewCheckBoxColumn });
            dataGridView1.DataSource = digestBindingSource;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(3, 35);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(770, 495);
            dataGridView1.TabIndex = 1;
            dataGridView1.RowEnter += dataGridView1_RowEnter;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            idDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.ReadOnly = true;
            idDataGridViewTextBoxColumn.Width = 42;
            // 
            // digestNameDataGridViewTextBoxColumn
            // 
            digestNameDataGridViewTextBoxColumn.DataPropertyName = "DigestName";
            digestNameDataGridViewTextBoxColumn.HeaderText = "Имя дайджеста";
            digestNameDataGridViewTextBoxColumn.Name = "digestNameDataGridViewTextBoxColumn";
            digestNameDataGridViewTextBoxColumn.Width = 200;
            // 
            // isActiveDataGridViewCheckBoxColumn
            // 
            isActiveDataGridViewCheckBoxColumn.DataPropertyName = "IsActive";
            isActiveDataGridViewCheckBoxColumn.HeaderText = "Признак активности";
            isActiveDataGridViewCheckBoxColumn.Name = "isActiveDataGridViewCheckBoxColumn";
            isActiveDataGridViewCheckBoxColumn.Width = 80;
            // 
            // digestBindingSource
            // 
            digestBindingSource.DataSource = typeof(Digest);
            // 
            // btnRead
            // 
            btnRead.Location = new Point(6, 6);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(75, 23);
            btnRead.TabIndex = 0;
            btnRead.Text = "Чтение";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripTextBox1 });
            menuStrip1.Location = new Point(3, 3);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(770, 27);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "Изменить слайд";
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.Size = new Size(100, 23);
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnDelSlide);
            tabPage2.Controls.Add(progressBar1);
            tabPage2.Controls.Add(btnAuto);
            tabPage2.Controls.Add(btnAddSlide);
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(776, 533);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Слайды";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnDelSlide
            // 
            btnDelSlide.Location = new Point(89, 6);
            btnDelSlide.Name = "btnDelSlide";
            btnDelSlide.Size = new Size(75, 23);
            btnDelSlide.TabIndex = 4;
            btnDelSlide.Text = "- Слайд";
            btnDelSlide.UseVisualStyleBackColor = true;
            btnDelSlide.Click += btnDelSlide_Click;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(216, 235);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(300, 40);
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 3;
            progressBar1.Visible = false;
            // 
            // btnAuto
            // 
            btnAuto.Location = new Point(170, 6);
            btnAuto.Name = "btnAuto";
            btnAuto.Size = new Size(75, 23);
            btnAuto.TabIndex = 2;
            btnAuto.Text = "Auto";
            btnAuto.UseVisualStyleBackColor = true;
            btnAuto.Click += btnAuto_Click;
            // 
            // btnAddSlide
            // 
            btnAddSlide.Location = new Point(8, 6);
            btnAddSlide.Name = "btnAddSlide";
            btnAddSlide.Size = new Size(75, 23);
            btnAddSlide.TabIndex = 1;
            btnAddSlide.Text = "+ Слайд";
            btnAddSlide.UseVisualStyleBackColor = true;
            btnAddSlide.Click += btnAddSlide_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.AutoGenerateColumns = false;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn1, pictureNameDataGridViewTextBoxColumn, pictureBinDataGridViewImageColumn, IdDigest });
            dataGridView2.DataSource = bindingSource1;
            dataGridView2.Location = new Point(3, 34);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowTemplate.Height = 100;
            dataGridView2.Size = new Size(765, 463);
            dataGridView2.TabIndex = 0;
            // 
            // bindingSource1
            // 
            bindingSource1.DataSource = typeof(ImageGallery);
            // 
            // openFileDialog1
            // 
            openFileDialog1.InitialDirectory = "d:\\\\";
            // 
            // idDataGridViewTextBoxColumn1
            // 
            idDataGridViewTextBoxColumn1.DataPropertyName = "Id";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            idDataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle4;
            idDataGridViewTextBoxColumn1.Frozen = true;
            idDataGridViewTextBoxColumn1.HeaderText = "Id";
            idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            idDataGridViewTextBoxColumn1.ReadOnly = true;
            idDataGridViewTextBoxColumn1.SortMode = DataGridViewColumnSortMode.NotSortable;
            idDataGridViewTextBoxColumn1.Width = 50;
            // 
            // pictureNameDataGridViewTextBoxColumn
            // 
            pictureNameDataGridViewTextBoxColumn.DataPropertyName = "PictureName";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            pictureNameDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle5;
            pictureNameDataGridViewTextBoxColumn.Frozen = true;
            pictureNameDataGridViewTextBoxColumn.HeaderText = "Имя слайда";
            pictureNameDataGridViewTextBoxColumn.Name = "pictureNameDataGridViewTextBoxColumn";
            pictureNameDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pictureBinDataGridViewImageColumn
            // 
            pictureBinDataGridViewImageColumn.DataPropertyName = "PictureBin";
            pictureBinDataGridViewImageColumn.FillWeight = 800F;
            pictureBinDataGridViewImageColumn.HeaderText = "Слайд";
            pictureBinDataGridViewImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            pictureBinDataGridViewImageColumn.Name = "pictureBinDataGridViewImageColumn";
            pictureBinDataGridViewImageColumn.ReadOnly = true;
            pictureBinDataGridViewImageColumn.Width = 800;
            // 
            // IdDigest
            // 
            IdDigest.DataPropertyName = "IdDigest";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            IdDigest.DefaultCellStyle = dataGridViewCellStyle6;
            IdDigest.HeaderText = "Номер дайджеста";
            IdDigest.Name = "IdDigest";
            IdDigest.ReadOnly = true;
            IdDigest.Resizable = DataGridViewTriState.False;
            IdDigest.SortMode = DataGridViewColumnSortMode.NotSortable;
            IdDigest.Width = 70;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(tabControl1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(640, 480);
            Name = "Form1";
            Text = "Digest Naftan";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)digestBindingSource).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btnRead;
        private DataGridView dataGridView1;
        private Button btnAddDigest;
        private Button btnDelDigest;
        private Button btnSave;
        private BindingSource digestBindingSource;
        private DataGridView dataGridView2;
        
        private BindingSource bindingSource1;
        private Button btnAddSlide;
        private Button btnAuto;
        private OpenFileDialog openFileDialog1;
        private ProgressBar progressBar1;
        private Button btnDelSlide;
        private MenuStrip menuStrip1;
        private ToolStripTextBox toolStripTextBox1;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn digestNameDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn isActiveDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn pictureNameDataGridViewTextBoxColumn;
        private DataGridViewImageColumn pictureBinDataGridViewImageColumn;
        private DataGridViewTextBoxColumn IdDigest;
    }
}
