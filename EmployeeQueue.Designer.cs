namespace РИАТ_бд
{
    partial class EmployeeQueue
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
            this.dgvZayavleniya = new System.Windows.Forms.DataGridView();
            this.ColumnZayavlenie = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnFIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnSupport = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZayavleniya)).BeginInit();
            this.groupBoxFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvZayavleniya
            // 
            this.dgvZayavleniya.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvZayavleniya.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvZayavleniya.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvZayavleniya.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnZayavlenie,
            this.ColumnFIO,
            this.ColumnSupport,
            this.ColumnData,
            this.ColumnStatus});
            this.dgvZayavleniya.Location = new System.Drawing.Point(12, 125);
            this.dgvZayavleniya.Name = "dgvZayavleniya";
            this.dgvZayavleniya.RowHeadersWidth = 51;
            this.dgvZayavleniya.RowTemplate.Height = 24;
            this.dgvZayavleniya.Size = new System.Drawing.Size(869, 310);
            this.dgvZayavleniya.TabIndex = 0;
            this.dgvZayavleniya.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvZayavleniya_CellContentClick);
            // 
            // ColumnZayavlenie
            // 
            this.ColumnZayavlenie.HeaderText = "№ заявления";
            this.ColumnZayavlenie.MinimumWidth = 6;
            this.ColumnZayavlenie.Name = "ColumnZayavlenie";
            // 
            // ColumnFIO
            // 
            this.ColumnFIO.HeaderText = "ФИО";
            this.ColumnFIO.MinimumWidth = 6;
            this.ColumnFIO.Name = "ColumnFIO";
            // 
            // ColumnSupport
            // 
            this.ColumnSupport.HeaderText = "Мера поддержки";
            this.ColumnSupport.MinimumWidth = 6;
            this.ColumnSupport.Name = "ColumnSupport";
            // 
            // ColumnData
            // 
            this.ColumnData.HeaderText = "Дата";
            this.ColumnData.MinimumWidth = 6;
            this.ColumnData.Name = "ColumnData";
            // 
            // ColumnStatus
            // 
            this.ColumnStatus.HeaderText = "Статус";
            this.ColumnStatus.MinimumWidth = 6;
            this.ColumnStatus.Name = "ColumnStatus";
            // 
            // btnOpen
            // 
            this.btnOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOpen.Location = new System.Drawing.Point(666, 73);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(217, 36);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "Открыть карточку";
            this.btnOpen.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRefresh.Location = new System.Drawing.Point(540, 61);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(102, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(136, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(506, 22);
            this.txtSearch.TabIndex = 3;
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(6, 26);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(103, 16);
            this.labelSearch.TabIndex = 4;
            this.labelSearch.Text = "Поиск по ФИО:";
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(53, 76);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(56, 16);
            this.labelStatus.TabIndex = 5;
            this.labelStatus.Text = "Статус:";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(136, 73);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(323, 24);
            this.cmbStatusFilter.TabIndex = 6;
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Controls.Add(this.btnRefresh);
            this.groupBoxFilters.Controls.Add(this.labelStatus);
            this.groupBoxFilters.Controls.Add(this.cmbStatusFilter);
            this.groupBoxFilters.Controls.Add(this.txtSearch);
            this.groupBoxFilters.Controls.Add(this.labelSearch);
            this.groupBoxFilters.Location = new System.Drawing.Point(12, 12);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(648, 107);
            this.groupBoxFilters.TabIndex = 7;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Фильтры";
            // 
            // EmployeeQueue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 447);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.dgvZayavleniya);
            this.Controls.Add(this.groupBoxFilters);
            this.Name = "EmployeeQueue";
            this.Text = "EmployeeQueue";
            ((System.ComponentModel.ISupportInitialize)(this.dgvZayavleniya)).EndInit();
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvZayavleniya;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnZayavlenie;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnFIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnSupport;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnData;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnStatus;
    }
}