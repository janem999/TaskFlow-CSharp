namespace TaskFlow
{
    partial class MainForm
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
            this.lblUser = new System.Windows.Forms.Label();
            this.btnBoard = new System.Windows.Forms.Button();
            this.btnTasks = new System.Windows.Forms.Button();
            this.btnWorkspaces = new System.Windows.Forms.Button();
            this.btnProjects = new System.Windows.Forms.Button();
            this.btnTags = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlOpen = new System.Windows.Forms.Panel();
            this.lblOpenValue = new System.Windows.Forms.Label();
            this.lblOpenCaption = new System.Windows.Forms.Label();
            this.pnlOverdue = new System.Windows.Forms.Panel();
            this.lblOverdueValue = new System.Windows.Forms.Label();
            this.lblOverdueCaption = new System.Windows.Forms.Label();
            this.pnlDueWeek = new System.Windows.Forms.Panel();
            this.lblDueWeekValue = new System.Windows.Forms.Label();
            this.lblDueWeekCaption = new System.Windows.Forms.Label();
            this.pnlDoneWeek = new System.Windows.Forms.Panel();
            this.lblDoneWeekValue = new System.Windows.Forms.Label();
            this.lblDoneWeekCaption = new System.Windows.Forms.Label();
            this.lblSplit = new System.Windows.Forms.Label();
            this.lblUpcoming = new System.Windows.Forms.Label();
            this.dgvUpcoming = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlOpen.SuspendLayout();
            this.pnlOverdue.SuspendLayout();
            this.pnlDueWeek.SuspendLayout();
            this.pnlDoneWeek.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(890, 56);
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
            this.lblHeader.Text = "TaskFlow Dashboard";
            // 
            // lblUser
            // 
            this.lblUser.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblUser.Location = new System.Drawing.Point(560, 20);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(320, 20);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Signed in as";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnBoard
            // 
            this.btnBoard.Location = new System.Drawing.Point(20, 72);
            this.btnBoard.Name = "btnBoard";
            this.btnBoard.Size = new System.Drawing.Size(180, 40);
            this.btnBoard.TabIndex = 3;
            this.btnBoard.Text = "Kanban Board";
            this.btnBoard.UseVisualStyleBackColor = true;
            this.btnBoard.Click += new System.EventHandler(this.btnBoard_Click);
            // 
            // btnTasks
            // 
            this.btnTasks.Location = new System.Drawing.Point(20, 120);
            this.btnTasks.Name = "btnTasks";
            this.btnTasks.Size = new System.Drawing.Size(180, 40);
            this.btnTasks.TabIndex = 4;
            this.btnTasks.Text = "Tasks";
            this.btnTasks.UseVisualStyleBackColor = true;
            this.btnTasks.Click += new System.EventHandler(this.btnTasks_Click);
            // 
            // btnWorkspaces
            // 
            this.btnWorkspaces.Location = new System.Drawing.Point(20, 168);
            this.btnWorkspaces.Name = "btnWorkspaces";
            this.btnWorkspaces.Size = new System.Drawing.Size(180, 40);
            this.btnWorkspaces.TabIndex = 5;
            this.btnWorkspaces.Text = "Workspaces";
            this.btnWorkspaces.UseVisualStyleBackColor = true;
            this.btnWorkspaces.Click += new System.EventHandler(this.btnWorkspaces_Click);
            // 
            // btnProjects
            // 
            this.btnProjects.Location = new System.Drawing.Point(20, 216);
            this.btnProjects.Name = "btnProjects";
            this.btnProjects.Size = new System.Drawing.Size(180, 40);
            this.btnProjects.TabIndex = 6;
            this.btnProjects.Text = "Projects";
            this.btnProjects.UseVisualStyleBackColor = true;
            this.btnProjects.Click += new System.EventHandler(this.btnProjects_Click);
            // 
            // btnTags
            // 
            this.btnTags.Location = new System.Drawing.Point(20, 264);
            this.btnTags.Name = "btnTags";
            this.btnTags.Size = new System.Drawing.Size(180, 40);
            this.btnTags.TabIndex = 7;
            this.btnTags.Text = "Tags";
            this.btnTags.UseVisualStyleBackColor = true;
            this.btnTags.Click += new System.EventHandler(this.btnTags_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(20, 500);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 40);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlOpen
            // 
            this.pnlOpen.Controls.Add(this.lblOpenValue);
            this.pnlOpen.Controls.Add(this.lblOpenCaption);
            this.pnlOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pnlOpen.Location = new System.Drawing.Point(220, 72);
            this.pnlOpen.Name = "pnlOpen";
            this.pnlOpen.Size = new System.Drawing.Size(155, 80);
            this.pnlOpen.TabIndex = 9;
            // 
            // lblOpenValue
            // 
            this.lblOpenValue.AutoSize = true;
            this.lblOpenValue.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpenValue.Location = new System.Drawing.Point(10, 8);
            this.lblOpenValue.Name = "lblOpenValue";
            this.lblOpenValue.TabIndex = 10;
            this.lblOpenValue.Text = "0";
            // 
            // lblOpenCaption
            // 
            this.lblOpenCaption.AutoSize = true;
            this.lblOpenCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblOpenCaption.Location = new System.Drawing.Point(12, 52);
            this.lblOpenCaption.Name = "lblOpenCaption";
            this.lblOpenCaption.TabIndex = 11;
            this.lblOpenCaption.Text = "Open tasks";
            // 
            // pnlOverdue
            // 
            this.pnlOverdue.Controls.Add(this.lblOverdueValue);
            this.pnlOverdue.Controls.Add(this.lblOverdueCaption);
            this.pnlOverdue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pnlOverdue.Location = new System.Drawing.Point(385, 72);
            this.pnlOverdue.Name = "pnlOverdue";
            this.pnlOverdue.Size = new System.Drawing.Size(155, 80);
            this.pnlOverdue.TabIndex = 12;
            // 
            // lblOverdueValue
            // 
            this.lblOverdueValue.AutoSize = true;
            this.lblOverdueValue.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverdueValue.Location = new System.Drawing.Point(10, 8);
            this.lblOverdueValue.Name = "lblOverdueValue";
            this.lblOverdueValue.TabIndex = 13;
            this.lblOverdueValue.Text = "0";
            // 
            // lblOverdueCaption
            // 
            this.lblOverdueCaption.AutoSize = true;
            this.lblOverdueCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblOverdueCaption.Location = new System.Drawing.Point(12, 52);
            this.lblOverdueCaption.Name = "lblOverdueCaption";
            this.lblOverdueCaption.TabIndex = 14;
            this.lblOverdueCaption.Text = "Overdue";
            // 
            // pnlDueWeek
            // 
            this.pnlDueWeek.Controls.Add(this.lblDueWeekValue);
            this.pnlDueWeek.Controls.Add(this.lblDueWeekCaption);
            this.pnlDueWeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pnlDueWeek.Location = new System.Drawing.Point(550, 72);
            this.pnlDueWeek.Name = "pnlDueWeek";
            this.pnlDueWeek.Size = new System.Drawing.Size(155, 80);
            this.pnlDueWeek.TabIndex = 15;
            // 
            // lblDueWeekValue
            // 
            this.lblDueWeekValue.AutoSize = true;
            this.lblDueWeekValue.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDueWeekValue.Location = new System.Drawing.Point(10, 8);
            this.lblDueWeekValue.Name = "lblDueWeekValue";
            this.lblDueWeekValue.TabIndex = 16;
            this.lblDueWeekValue.Text = "0";
            // 
            // lblDueWeekCaption
            // 
            this.lblDueWeekCaption.AutoSize = true;
            this.lblDueWeekCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblDueWeekCaption.Location = new System.Drawing.Point(12, 52);
            this.lblDueWeekCaption.Name = "lblDueWeekCaption";
            this.lblDueWeekCaption.TabIndex = 17;
            this.lblDueWeekCaption.Text = "Due in next 7 days";
            // 
            // pnlDoneWeek
            // 
            this.pnlDoneWeek.Controls.Add(this.lblDoneWeekValue);
            this.pnlDoneWeek.Controls.Add(this.lblDoneWeekCaption);
            this.pnlDoneWeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pnlDoneWeek.Location = new System.Drawing.Point(715, 72);
            this.pnlDoneWeek.Name = "pnlDoneWeek";
            this.pnlDoneWeek.Size = new System.Drawing.Size(155, 80);
            this.pnlDoneWeek.TabIndex = 18;
            // 
            // lblDoneWeekValue
            // 
            this.lblDoneWeekValue.AutoSize = true;
            this.lblDoneWeekValue.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoneWeekValue.Location = new System.Drawing.Point(10, 8);
            this.lblDoneWeekValue.Name = "lblDoneWeekValue";
            this.lblDoneWeekValue.TabIndex = 19;
            this.lblDoneWeekValue.Text = "0";
            // 
            // lblDoneWeekCaption
            // 
            this.lblDoneWeekCaption.AutoSize = true;
            this.lblDoneWeekCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblDoneWeekCaption.Location = new System.Drawing.Point(12, 52);
            this.lblDoneWeekCaption.Name = "lblDoneWeekCaption";
            this.lblDoneWeekCaption.TabIndex = 20;
            this.lblDoneWeekCaption.Text = "Done in last 7 days";
            // 
            // lblSplit
            // 
            this.lblSplit.ForeColor = System.Drawing.Color.DimGray;
            this.lblSplit.AutoSize = true;
            this.lblSplit.Location = new System.Drawing.Point(220, 166);
            this.lblSplit.Name = "lblSplit";
            this.lblSplit.TabIndex = 21;
            this.lblSplit.Text = "Open tasks by workspace:";
            // 
            // lblUpcoming
            // 
            this.lblUpcoming.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpcoming.AutoSize = true;
            this.lblUpcoming.Location = new System.Drawing.Point(220, 196);
            this.lblUpcoming.Name = "lblUpcoming";
            this.lblUpcoming.TabIndex = 22;
            this.lblUpcoming.Text = "Upcoming deadlines";
            // 
            // dgvUpcoming
            // 
            this.dgvUpcoming.Location = new System.Drawing.Point(220, 220);
            this.dgvUpcoming.Name = "dgvUpcoming";
            this.dgvUpcoming.Size = new System.Drawing.Size(650, 320);
            this.dgvUpcoming.TabIndex = 23;
            this.dgvUpcoming.AllowUserToAddRows = false;
            this.dgvUpcoming.AllowUserToDeleteRows = false;
            this.dgvUpcoming.ReadOnly = true;
            this.dgvUpcoming.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUpcoming.MultiSelect = false;
            this.dgvUpcoming.RowHeadersVisible = false;
            this.dgvUpcoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUpcoming.BackgroundColor = System.Drawing.Color.White;
            this.dgvUpcoming.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(890, 560);
            this.Controls.Add(this.dgvUpcoming);
            this.Controls.Add(this.lblUpcoming);
            this.Controls.Add(this.lblSplit);
            this.Controls.Add(this.pnlDoneWeek);
            this.Controls.Add(this.pnlDueWeek);
            this.Controls.Add(this.pnlOverdue);
            this.Controls.Add(this.pnlOpen);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnTags);
            this.Controls.Add(this.btnProjects);
            this.Controls.Add(this.btnWorkspaces);
            this.Controls.Add(this.btnTasks);
            this.Controls.Add(this.btnBoard);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TaskFlow";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUpcoming)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlOpen.ResumeLayout(false);
            this.pnlOpen.PerformLayout();
            this.pnlOverdue.ResumeLayout(false);
            this.pnlOverdue.PerformLayout();
            this.pnlDueWeek.ResumeLayout(false);
            this.pnlDueWeek.PerformLayout();
            this.pnlDoneWeek.ResumeLayout(false);
            this.pnlDoneWeek.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
            Theme.Apply(this);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnBoard;
        private System.Windows.Forms.Button btnTasks;
        private System.Windows.Forms.Button btnWorkspaces;
        private System.Windows.Forms.Button btnProjects;
        private System.Windows.Forms.Button btnTags;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlOpen;
        private System.Windows.Forms.Label lblOpenValue;
        private System.Windows.Forms.Label lblOpenCaption;
        private System.Windows.Forms.Panel pnlOverdue;
        private System.Windows.Forms.Label lblOverdueValue;
        private System.Windows.Forms.Label lblOverdueCaption;
        private System.Windows.Forms.Panel pnlDueWeek;
        private System.Windows.Forms.Label lblDueWeekValue;
        private System.Windows.Forms.Label lblDueWeekCaption;
        private System.Windows.Forms.Panel pnlDoneWeek;
        private System.Windows.Forms.Label lblDoneWeekValue;
        private System.Windows.Forms.Label lblDoneWeekCaption;
        private System.Windows.Forms.Label lblSplit;
        private System.Windows.Forms.Label lblUpcoming;
        private System.Windows.Forms.DataGridView dgvUpcoming;
    }
}
