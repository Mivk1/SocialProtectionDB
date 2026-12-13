namespace РИАТ_бд
{
    partial class ReferencesForm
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
            this.dgvPosobiya = new System.Windows.Forms.DataGridView();
            this.ColumnID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnViplata = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBoxRedaction = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.labelViplata = new System.Windows.Forms.Label();
            this.labelDesc = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPosobiya)).BeginInit();
            this.groupBoxRedaction.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPosobiya
            // 
            this.dgvPosobiya.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPosobiya.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPosobiya.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPosobiya.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnID,
            this.ColumnName,
            this.ColumnDescription,
            this.ColumnViplata});
            this.dgvPosobiya.Location = new System.Drawing.Point(12, 12);
            this.dgvPosobiya.Name = "dgvPosobiya";
            this.dgvPosobiya.RowHeadersWidth = 51;
            this.dgvPosobiya.RowTemplate.Height = 24;
            this.dgvPosobiya.Size = new System.Drawing.Size(776, 196);
            this.dgvPosobiya.TabIndex = 0;
            // 
            // ColumnID
            // 
            this.ColumnID.HeaderText = "ID";
            this.ColumnID.MinimumWidth = 6;
            this.ColumnID.Name = "ColumnID";
            // 
            // ColumnName
            // 
            this.ColumnName.HeaderText = "Название";
            this.ColumnName.MinimumWidth = 6;
            this.ColumnName.Name = "ColumnName";
            // 
            // ColumnDescription
            // 
            this.ColumnDescription.HeaderText = "Описание";
            this.ColumnDescription.MinimumWidth = 6;
            this.ColumnDescription.Name = "ColumnDescription";
            // 
            // ColumnViplata
            // 
            this.ColumnViplata.HeaderText = "Размер выплаты";
            this.ColumnViplata.MinimumWidth = 6;
            this.ColumnViplata.Name = "ColumnViplata";
            // 
            // btnAdd
            // 
            this.btnAdd.ForeColor = System.Drawing.Color.Green;
            this.btnAdd.Location = new System.Drawing.Point(517, 21);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(253, 34);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(517, 62);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(253, 37);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // groupBoxRedaction
            // 
            this.groupBoxRedaction.Controls.Add(this.btnDelete);
            this.groupBoxRedaction.Controls.Add(this.txtAmount);
            this.groupBoxRedaction.Controls.Add(this.txtDescription);
            this.groupBoxRedaction.Controls.Add(this.btnSave);
            this.groupBoxRedaction.Controls.Add(this.txtName);
            this.groupBoxRedaction.Controls.Add(this.btnAdd);
            this.groupBoxRedaction.Controls.Add(this.labelViplata);
            this.groupBoxRedaction.Controls.Add(this.labelDesc);
            this.groupBoxRedaction.Controls.Add(this.labelName);
            this.groupBoxRedaction.Location = new System.Drawing.Point(12, 214);
            this.groupBoxRedaction.Name = "groupBoxRedaction";
            this.groupBoxRedaction.Size = new System.Drawing.Size(776, 156);
            this.groupBoxRedaction.TabIndex = 3;
            this.groupBoxRedaction.TabStop = false;
            this.groupBoxRedaction.Text = "Панель редактирования";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDelete.Location = new System.Drawing.Point(639, 109);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(131, 37);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(111, 119);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(400, 22);
            this.txtAmount.TabIndex = 5;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(111, 77);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(400, 22);
            this.txtDescription.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(111, 37);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(400, 22);
            this.txtName.TabIndex = 3;
            // 
            // labelViplata
            // 
            this.labelViplata.AutoSize = true;
            this.labelViplata.Location = new System.Drawing.Point(7, 119);
            this.labelViplata.Name = "labelViplata";
            this.labelViplata.Size = new System.Drawing.Size(98, 16);
            this.labelViplata.TabIndex = 2;
            this.labelViplata.Text = "Размер (руб.):";
            // 
            // labelDesc
            // 
            this.labelDesc.AutoSize = true;
            this.labelDesc.Location = new System.Drawing.Point(6, 80);
            this.labelDesc.Name = "labelDesc";
            this.labelDesc.Size = new System.Drawing.Size(75, 16);
            this.labelDesc.TabIndex = 1;
            this.labelDesc.Text = "Описание:";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(7, 40);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(76, 16);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Название:";
            // 
            // ReferencesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 375);
            this.Controls.Add(this.dgvPosobiya);
            this.Controls.Add(this.groupBoxRedaction);
            this.Name = "ReferencesForm";
            this.Text = "ReferencesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPosobiya)).EndInit();
            this.groupBoxRedaction.ResumeLayout(false);
            this.groupBoxRedaction.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPosobiya;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnViplata;
        private System.Windows.Forms.GroupBox groupBoxRedaction;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label labelViplata;
        private System.Windows.Forms.Label labelDesc;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Button btnDelete;
    }
}