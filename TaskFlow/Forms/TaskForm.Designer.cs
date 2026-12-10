namespace TaskFlow
{
    partial class TaskForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.cboWorkspace = new System.Windows.Forms.ComboBox();
            this.lblProject = new System.Windows.Forms.Label();
            this.cboProject = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cboPriority = new System.Windows.Forms.ComboBox();
            this.lblDue = new System.Windows.Forms.Label();
            this.dtpDue = new System.Windows.Forms.DateTimePicker();
            this.lblTags = new System.Windows.Forms.Label();
            this.clbTags = new System.Windows.Forms.CheckedListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSubtasks = new System.Windows.Forms.Button();
            this.lblFilterWorkspace = new System.Windows.Forms.Label();
            this.cboFilterWorkspace = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.cboFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterPriority = new System.Windows.Forms.Label();
            this.cboFilterPriority = new System.Windows.Forms.ComboBox();
            this.lblFilterDue = new System.Windows.Forms.Label();
            this.cboFilterDue = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnBack);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1180, 56);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(18, 13);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Tasks";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.Location = new System.Drawing.Point(1072, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 30);
            this.btnBack.TabIndex = 100;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 75);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Title";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(20, 95);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(310, 23);
            this.txtTitle.TabIndex = 3;
            this.txtTitle.MaxLength = 200;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(20, 130);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 4;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(20, 150);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(310, 70);
            this.txtDescription.TabIndex = 5;
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // lblWorkspace
            // 
            this.lblWorkspace.AutoSize = true;
            this.lblWorkspace.Location = new System.Drawing.Point(20, 230);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.TabIndex = 6;
            this.lblWorkspace.Text = "Workspace";
            // 
            // cboWorkspace
            // 
            this.cboWorkspace.Location = new System.Drawing.Point(20, 250);
            this.cboWorkspace.Name = "cboWorkspace";
            this.cboWorkspace.Size = new System.Drawing.Size(150, 23);
            this.cboWorkspace.TabIndex = 7;
            this.cboWorkspace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWorkspace.SelectedIndexChanged += new System.EventHandler(this.cboWorkspace_SelectedIndexChanged);
            // 
            // lblProject
            // 
            this.lblProject.AutoSize = true;
            this.lblProject.Location = new System.Drawing.Point(180, 230);
            this.lblProject.Name = "lblProject";
            this.lblProject.TabIndex = 8;
            this.lblProject.Text = "Project";
            // 
            // cboProject
            // 
            this.cboProject.Location = new System.Drawing.Point(180, 250);
            this.cboProject.Name = "cboProject";
            this.cboProject.Size = new System.Drawing.Size(150, 23);
            this.cboProject.TabIndex = 9;
            this.cboProject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 285);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            this.cboStatus.Location = new System.Drawing.Point(20, 305);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(150, 23);
            this.cboStatus.TabIndex = 11;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(180, 285);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.TabIndex = 12;
            this.lblPriority.Text = "Priority";
            // 
            // cboPriority
            // 
            this.cboPriority.Location = new System.Drawing.Point(180, 305);
            this.cboPriority.Name = "cboPriority";
            this.cboPriority.Size = new System.Drawing.Size(150, 23);
            this.cboPriority.TabIndex = 13;
            this.cboPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // 
            // lblDue
            // 
            this.lblDue.AutoSize = true;
            this.lblDue.Location = new System.Drawing.Point(20, 340);
            this.lblDue.Name = "lblDue";
            this.lblDue.TabIndex = 14;
            this.lblDue.Text = "Deadline (untick for no deadline)";
            // 
            // dtpDue
            // 
            this.dtpDue.Location = new System.Drawing.Point(20, 360);
            this.dtpDue.Name = "dtpDue";
            this.dtpDue.Size = new System.Drawing.Size(310, 23);
            this.dtpDue.TabIndex = 15;
            this.dtpDue.ShowCheckBox = true;
            this.dtpDue.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDue.CustomFormat = "MMM d, yyyy  h:mm tt";
            // 
            // lblTags
            // 
            this.lblTags.AutoSize = true;
            this.lblTags.Location = new System.Drawing.Point(20, 395);
            this.lblTags.Name = "lblTags";
            this.lblTags.TabIndex = 16;
            this.lblTags.Text = "Tags";
            // 
            // clbTags
            // 
            this.clbTags.Location = new System.Drawing.Point(20, 415);
            this.clbTags.Name = "clbTags";
            this.clbTags.Size = new System.Drawing.Size(310, 80);
            this.clbTags.TabIndex = 17;
            this.clbTags.CheckOnClick = true;
            this.clbTags.FormattingEnabled = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 510);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 32);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(180, 510);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 32);
            this.btnUpdate.TabIndex = 19;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(20, 550);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 32);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(180, 550);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 32);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSubtasks
            // 
            this.btnSubtasks.Location = new System.Drawing.Point(20, 590);
            this.btnSubtasks.Name = "btnSubtasks";
            this.btnSubtasks.Size = new System.Drawing.Size(310, 32);
            this.btnSubtasks.TabIndex = 22;
            this.btnSubtasks.Text = "Manage Subtasks...";
            this.btnSubtasks.UseVisualStyleBackColor = true;
            this.btnSubtasks.Click += new System.EventHandler(this.btnSubtasks_Click);
            // 
            // lblFilterWorkspace
            // 
            this.lblFilterWorkspace.AutoSize = true;
            this.lblFilterWorkspace.Location = new System.Drawing.Point(350, 75);
            this.lblFilterWorkspace.Name = "lblFilterWorkspace";
            this.lblFilterWorkspace.TabIndex = 23;
            this.lblFilterWorkspace.Text = "Workspace";
            // 
            // cboFilterWorkspace
            // 
            this.cboFilterWorkspace.Location = new System.Drawing.Point(350, 95);
            this.cboFilterWorkspace.Name = "cboFilterWorkspace";
            this.cboFilterWorkspace.Size = new System.Drawing.Size(140, 23);
            this.cboFilterWorkspace.TabIndex = 24;
            this.cboFilterWorkspace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterWorkspace.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Location = new System.Drawing.Point(500, 75);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.TabIndex = 25;
            this.lblFilterStatus.Text = "Status";
            // 
            // cboFilterStatus
            // 
            this.cboFilterStatus.Location = new System.Drawing.Point(500, 95);
            this.cboFilterStatus.Name = "cboFilterStatus";
            this.cboFilterStatus.Size = new System.Drawing.Size(120, 23);
            this.cboFilterStatus.TabIndex = 26;
            this.cboFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterStatus.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblFilterPriority
            // 
            this.lblFilterPriority.AutoSize = true;
            this.lblFilterPriority.Location = new System.Drawing.Point(630, 75);
            this.lblFilterPriority.Name = "lblFilterPriority";
            this.lblFilterPriority.TabIndex = 27;
            this.lblFilterPriority.Text = "Priority";
            // 
            // cboFilterPriority
            // 
            this.cboFilterPriority.Location = new System.Drawing.Point(630, 95);
            this.cboFilterPriority.Name = "cboFilterPriority";
            this.cboFilterPriority.Size = new System.Drawing.Size(110, 23);
            this.cboFilterPriority.TabIndex = 28;
            this.cboFilterPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterPriority.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblFilterDue
            // 
            this.lblFilterDue.AutoSize = true;
            this.lblFilterDue.Location = new System.Drawing.Point(750, 75);
            this.lblFilterDue.Name = "lblFilterDue";
            this.lblFilterDue.TabIndex = 29;
            this.lblFilterDue.Text = "Due";
            // 
            // cboFilterDue
            // 
            this.cboFilterDue.Location = new System.Drawing.Point(750, 95);
            this.cboFilterDue.Name = "cboFilterDue";
            this.cboFilterDue.Size = new System.Drawing.Size(120, 23);
            this.cboFilterDue.TabIndex = 30;
            this.cboFilterDue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterDue.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(880, 75);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 31;
            this.lblSearch.Text = "Search title";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(880, 95);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(280, 23);
            this.txtSearch.TabIndex = 32;
            this.txtSearch.TextChanged += new System.EventHandler(this.filter_Changed);
            // 
            // dgv
            // 
            this.dgv.Location = new System.Drawing.Point(350, 130);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(810, 490);
            this.dgv.TabIndex = 33;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.MultiSelect = false;
            this.dgv.RowHeadersVisible = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // TaskForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(1180, 640);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cboFilterDue);
            this.Controls.Add(this.lblFilterDue);
            this.Controls.Add(this.cboFilterPriority);
            this.Controls.Add(this.lblFilterPriority);
            this.Controls.Add(this.cboFilterStatus);
            this.Controls.Add(this.lblFilterStatus);
            this.Controls.Add(this.cboFilterWorkspace);
            this.Controls.Add(this.lblFilterWorkspace);
            this.Controls.Add(this.btnSubtasks);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.clbTags);
            this.Controls.Add(this.lblTags);
            this.Controls.Add(this.dtpDue);
            this.Controls.Add(this.lblDue);
            this.Controls.Add(this.cboPriority);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cboProject);
            this.Controls.Add(this.lblProject);
            this.Controls.Add(this.cboWorkspace);
            this.Controls.Add(this.lblWorkspace);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "TaskForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TaskFlow - Tasks";
            this.Load += new System.EventHandler(this.TaskForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.ComboBox cboWorkspace;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.ComboBox cboProject;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cboPriority;
        private System.Windows.Forms.Label lblDue;
        private System.Windows.Forms.DateTimePicker dtpDue;
        private System.Windows.Forms.Label lblTags;
        private System.Windows.Forms.CheckedListBox clbTags;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSubtasks;
        private System.Windows.Forms.Label lblFilterWorkspace;
        private System.Windows.Forms.ComboBox cboFilterWorkspace;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cboFilterStatus;
        private System.Windows.Forms.Label lblFilterPriority;
        private System.Windows.Forms.ComboBox cboFilterPriority;
        private System.Windows.Forms.Label lblFilterDue;
        private System.Windows.Forms.ComboBox cboFilterDue;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgv;
    }
}
