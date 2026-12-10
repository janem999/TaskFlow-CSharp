namespace TaskFlow
{
    partial class BoardForm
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
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.cboWorkspace = new System.Windows.Forms.ComboBox();
            this.chkShowOlder = new System.Windows.Forms.CheckBox();
            this.btnMoveLeft = new System.Windows.Forms.Button();
            this.btnMoveRight = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblColBacklog = new System.Windows.Forms.Label();
            this.lstBacklog = new System.Windows.Forms.ListBox();
            this.lblColTodo = new System.Windows.Forms.Label();
            this.lstTodo = new System.Windows.Forms.ListBox();
            this.lblColInProgress = new System.Windows.Forms.Label();
            this.lstInProgress = new System.Windows.Forms.ListBox();
            this.lblColReview = new System.Windows.Forms.Label();
            this.lstReview = new System.Windows.Forms.ListBox();
            this.lblColDone = new System.Windows.Forms.Label();
            this.lstDone = new System.Windows.Forms.ListBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(1200, 56);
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
            this.lblHeader.Text = "Kanban Board";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBack.Location = new System.Drawing.Point(1092, 13);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 30);
            this.btnBack.TabIndex = 100;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            // 
            // lblWorkspace
            // 
            this.lblWorkspace.AutoSize = true;
            this.lblWorkspace.Location = new System.Drawing.Point(20, 72);
            this.lblWorkspace.Name = "lblWorkspace";
            this.lblWorkspace.TabIndex = 2;
            this.lblWorkspace.Text = "Workspace";
            // 
            // cboWorkspace
            // 
            this.cboWorkspace.Location = new System.Drawing.Point(95, 68);
            this.cboWorkspace.Name = "cboWorkspace";
            this.cboWorkspace.Size = new System.Drawing.Size(180, 23);
            this.cboWorkspace.TabIndex = 3;
            this.cboWorkspace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWorkspace.SelectedIndexChanged += new System.EventHandler(this.filter_Changed);
            // 
            // chkShowOlder
            // 
            this.chkShowOlder.AutoSize = true;
            this.chkShowOlder.Location = new System.Drawing.Point(290, 70);
            this.chkShowOlder.Name = "chkShowOlder";
            this.chkShowOlder.TabIndex = 4;
            this.chkShowOlder.Text = "Show tasks done more than 7 days ago";
            this.chkShowOlder.CheckedChanged += new System.EventHandler(this.filter_Changed);
            // 
            // btnMoveLeft
            // 
            this.btnMoveLeft.Location = new System.Drawing.Point(750, 65);
            this.btnMoveLeft.Name = "btnMoveLeft";
            this.btnMoveLeft.Size = new System.Drawing.Size(135, 30);
            this.btnMoveLeft.TabIndex = 5;
            this.btnMoveLeft.Text = "Move Left";
            this.btnMoveLeft.UseVisualStyleBackColor = true;
            this.btnMoveLeft.Click += new System.EventHandler(this.btnMoveLeft_Click);
            // 
            // btnMoveRight
            // 
            this.btnMoveRight.Location = new System.Drawing.Point(895, 65);
            this.btnMoveRight.Name = "btnMoveRight";
            this.btnMoveRight.Size = new System.Drawing.Size(135, 30);
            this.btnMoveRight.TabIndex = 6;
            this.btnMoveRight.Text = "Move Right";
            this.btnMoveRight.UseVisualStyleBackColor = true;
            this.btnMoveRight.Click += new System.EventHandler(this.btnMoveRight_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1040, 65);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 30);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblColBacklog
            // 
            this.lblColBacklog.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColBacklog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.lblColBacklog.Location = new System.Drawing.Point(20, 110);
            this.lblColBacklog.Name = "lblColBacklog";
            this.lblColBacklog.Size = new System.Drawing.Size(228, 22);
            this.lblColBacklog.TabIndex = 8;
            this.lblColBacklog.Text = "Backlog";
            this.lblColBacklog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstBacklog
            // 
            this.lstBacklog.Location = new System.Drawing.Point(20, 135);
            this.lstBacklog.Name = "lstBacklog";
            this.lstBacklog.Size = new System.Drawing.Size(228, 450);
            this.lstBacklog.TabIndex = 9;
            this.lstBacklog.AllowDrop = true;
            this.lstBacklog.IntegralHeight = false;
            this.lstBacklog.FormattingEnabled = true;
            this.lstBacklog.ItemHeight = 15;
            this.lstBacklog.HorizontalScrollbar = true;
            this.lstBacklog.Tag = "backlog";
            this.lstBacklog.SelectedIndexChanged += new System.EventHandler(this.list_SelectedIndexChanged);
            this.lstBacklog.MouseDown += new System.Windows.Forms.MouseEventHandler(this.list_MouseDown);
            this.lstBacklog.MouseMove += new System.Windows.Forms.MouseEventHandler(this.list_MouseMove);
            this.lstBacklog.DragOver += new System.Windows.Forms.DragEventHandler(this.list_DragOver);
            this.lstBacklog.DragDrop += new System.Windows.Forms.DragEventHandler(this.list_DragDrop);
            // 
            // lblColTodo
            // 
            this.lblColTodo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColTodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.lblColTodo.Location = new System.Drawing.Point(256, 110);
            this.lblColTodo.Name = "lblColTodo";
            this.lblColTodo.Size = new System.Drawing.Size(228, 22);
            this.lblColTodo.TabIndex = 10;
            this.lblColTodo.Text = "To Do";
            this.lblColTodo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstTodo
            // 
            this.lstTodo.Location = new System.Drawing.Point(256, 135);
            this.lstTodo.Name = "lstTodo";
            this.lstTodo.Size = new System.Drawing.Size(228, 450);
            this.lstTodo.TabIndex = 11;
            this.lstTodo.AllowDrop = true;
            this.lstTodo.IntegralHeight = false;
            this.lstTodo.FormattingEnabled = true;
            this.lstTodo.ItemHeight = 15;
            this.lstTodo.HorizontalScrollbar = true;
            this.lstTodo.Tag = "todo";
            this.lstTodo.SelectedIndexChanged += new System.EventHandler(this.list_SelectedIndexChanged);
            this.lstTodo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.list_MouseDown);
            this.lstTodo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.list_MouseMove);
            this.lstTodo.DragOver += new System.Windows.Forms.DragEventHandler(this.list_DragOver);
            this.lstTodo.DragDrop += new System.Windows.Forms.DragEventHandler(this.list_DragDrop);
            // 
            // lblColInProgress
            // 
            this.lblColInProgress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColInProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.lblColInProgress.Location = new System.Drawing.Point(492, 110);
            this.lblColInProgress.Name = "lblColInProgress";
            this.lblColInProgress.Size = new System.Drawing.Size(228, 22);
            this.lblColInProgress.TabIndex = 12;
            this.lblColInProgress.Text = "In Progress";
            this.lblColInProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstInProgress
            // 
            this.lstInProgress.Location = new System.Drawing.Point(492, 135);
            this.lstInProgress.Name = "lstInProgress";
            this.lstInProgress.Size = new System.Drawing.Size(228, 450);
            this.lstInProgress.TabIndex = 13;
            this.lstInProgress.AllowDrop = true;
            this.lstInProgress.IntegralHeight = false;
            this.lstInProgress.FormattingEnabled = true;
            this.lstInProgress.ItemHeight = 15;
            this.lstInProgress.HorizontalScrollbar = true;
            this.lstInProgress.Tag = "in_progress";
            this.lstInProgress.SelectedIndexChanged += new System.EventHandler(this.list_SelectedIndexChanged);
            this.lstInProgress.MouseDown += new System.Windows.Forms.MouseEventHandler(this.list_MouseDown);
            this.lstInProgress.MouseMove += new System.Windows.Forms.MouseEventHandler(this.list_MouseMove);
            this.lstInProgress.DragOver += new System.Windows.Forms.DragEventHandler(this.list_DragOver);
            this.lstInProgress.DragDrop += new System.Windows.Forms.DragEventHandler(this.list_DragDrop);
            // 
            // lblColReview
            // 
            this.lblColReview.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.lblColReview.Location = new System.Drawing.Point(728, 110);
            this.lblColReview.Name = "lblColReview";
            this.lblColReview.Size = new System.Drawing.Size(228, 22);
            this.lblColReview.TabIndex = 14;
            this.lblColReview.Text = "Review";
            this.lblColReview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstReview
            // 
            this.lstReview.Location = new System.Drawing.Point(728, 135);
            this.lstReview.Name = "lstReview";
            this.lstReview.Size = new System.Drawing.Size(228, 450);
            this.lstReview.TabIndex = 15;
            this.lstReview.AllowDrop = true;
            this.lstReview.IntegralHeight = false;
            this.lstReview.FormattingEnabled = true;
            this.lstReview.ItemHeight = 15;
            this.lstReview.HorizontalScrollbar = true;
            this.lstReview.Tag = "review";
            this.lstReview.SelectedIndexChanged += new System.EventHandler(this.list_SelectedIndexChanged);
            this.lstReview.MouseDown += new System.Windows.Forms.MouseEventHandler(this.list_MouseDown);
            this.lstReview.MouseMove += new System.Windows.Forms.MouseEventHandler(this.list_MouseMove);
            this.lstReview.DragOver += new System.Windows.Forms.DragEventHandler(this.list_DragOver);
            this.lstReview.DragDrop += new System.Windows.Forms.DragEventHandler(this.list_DragDrop);
            // 
            // lblColDone
            // 
            this.lblColDone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColDone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.lblColDone.Location = new System.Drawing.Point(964, 110);
            this.lblColDone.Name = "lblColDone";
            this.lblColDone.Size = new System.Drawing.Size(228, 22);
            this.lblColDone.TabIndex = 16;
            this.lblColDone.Text = "Done";
            this.lblColDone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstDone
            // 
            this.lstDone.Location = new System.Drawing.Point(964, 135);
            this.lstDone.Name = "lstDone";
            this.lstDone.Size = new System.Drawing.Size(228, 450);
            this.lstDone.TabIndex = 17;
            this.lstDone.AllowDrop = true;
            this.lstDone.IntegralHeight = false;
            this.lstDone.FormattingEnabled = true;
            this.lstDone.ItemHeight = 15;
            this.lstDone.HorizontalScrollbar = true;
            this.lstDone.Tag = "done";
            this.lstDone.SelectedIndexChanged += new System.EventHandler(this.list_SelectedIndexChanged);
            this.lstDone.MouseDown += new System.Windows.Forms.MouseEventHandler(this.list_MouseDown);
            this.lstDone.MouseMove += new System.Windows.Forms.MouseEventHandler(this.list_MouseMove);
            this.lstDone.DragOver += new System.Windows.Forms.DragEventHandler(this.list_DragOver);
            this.lstDone.DragDrop += new System.Windows.Forms.DragEventHandler(this.list_DragDrop);
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(20, 598);
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 18;
            this.lblHint.Text = "Drag a task to another column, or select it and use Move Left / Move Right.";
            // 
            // BoardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnBack;
            this.ClientSize = new System.Drawing.Size(1200, 625);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lstDone);
            this.Controls.Add(this.lblColDone);
            this.Controls.Add(this.lstReview);
            this.Controls.Add(this.lblColReview);
            this.Controls.Add(this.lstInProgress);
            this.Controls.Add(this.lblColInProgress);
            this.Controls.Add(this.lstTodo);
            this.Controls.Add(this.lblColTodo);
            this.Controls.Add(this.lstBacklog);
            this.Controls.Add(this.lblColBacklog);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnMoveRight);
            this.Controls.Add(this.btnMoveLeft);
            this.Controls.Add(this.chkShowOlder);
            this.Controls.Add(this.cboWorkspace);
            this.Controls.Add(this.lblWorkspace);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BoardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TaskFlow - Kanban Board";
            this.Load += new System.EventHandler(this.BoardForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.ComboBox cboWorkspace;
        private System.Windows.Forms.CheckBox chkShowOlder;
        private System.Windows.Forms.Button btnMoveLeft;
        private System.Windows.Forms.Button btnMoveRight;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblColBacklog;
        private System.Windows.Forms.ListBox lstBacklog;
        private System.Windows.Forms.Label lblColTodo;
        private System.Windows.Forms.ListBox lstTodo;
        private System.Windows.Forms.Label lblColInProgress;
        private System.Windows.Forms.ListBox lstInProgress;
        private System.Windows.Forms.Label lblColReview;
        private System.Windows.Forms.ListBox lstReview;
        private System.Windows.Forms.Label lblColDone;
        private System.Windows.Forms.ListBox lstDone;
        private System.Windows.Forms.Label lblHint;
    }
}
