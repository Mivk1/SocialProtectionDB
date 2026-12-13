namespace РИАТ_бд
{
    partial class ManagerApproval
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
            this.dgvApprovals = new System.Windows.Forms.DataGridView();
            this.btnOpenDecision = new System.Windows.Forms.Button();
            this.colID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFIO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBenefit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApprovals)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvApprovals
            // 
            this.dgvApprovals.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvApprovals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApprovals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApprovals.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colID,
            this.colFIO,
            this.colBenefit,
            this.colAmount,
            this.colDate});
            this.dgvApprovals.Location = new System.Drawing.Point(12, 12);
            this.dgvApprovals.Name = "dgvApprovals";
            this.dgvApprovals.RowHeadersWidth = 51;
            this.dgvApprovals.RowTemplate.Height = 24;
            this.dgvApprovals.Size = new System.Drawing.Size(882, 463);
            this.dgvApprovals.TabIndex = 0;
            // 
            // btnOpenDecision
            // 
            this.btnOpenDecision.Location = new System.Drawing.Point(12, 481);
            this.btnOpenDecision.Name = "btnOpenDecision";
            this.btnOpenDecision.Size = new System.Drawing.Size(208, 46);
            this.btnOpenDecision.TabIndex = 1;
            this.btnOpenDecision.Text = "Принять решение";
            this.btnOpenDecision.UseVisualStyleBackColor = true;
            // 
            // colID
            // 
            this.colID.HeaderText = "№ заявления";
            this.colID.MinimumWidth = 6;
            this.colID.Name = "colID";
            // 
            // colFIO
            // 
            this.colFIO.HeaderText = "ФИО гражданина";
            this.colFIO.MinimumWidth = 6;
            this.colFIO.Name = "colFIO";
            // 
            // colBenefit
            // 
            this.colBenefit.HeaderText = "Мера поддержки";
            this.colBenefit.MinimumWidth = 6;
            this.colBenefit.Name = "colBenefit";
            // 
            // colAmount
            // 
            this.colAmount.HeaderText = "Сумма к выплате";
            this.colAmount.MinimumWidth = 6;
            this.colAmount.Name = "colAmount";
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Дата расчета";
            this.colDate.MinimumWidth = 6;
            this.colDate.Name = "colDate";
            // 
            // ManagerApproval
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(906, 539);
            this.Controls.Add(this.btnOpenDecision);
            this.Controls.Add(this.dgvApprovals);
            this.Name = "ManagerApproval";
            this.Text = "ManagerApproval";
            ((System.ComponentModel.ISupportInitialize)(this.dgvApprovals)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvApprovals;
        private System.Windows.Forms.Button btnOpenDecision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFIO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBenefit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
    }
}