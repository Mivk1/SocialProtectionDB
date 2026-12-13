namespace РИАТ_бд
{
    partial class ApplicationProcess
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
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnRunCheck = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.dgvDocs = new System.Windows.Forms.DataGridView();
            this.groupBoxDataZayavitelya = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBenefit = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFIO = new System.Windows.Forms.TextBox();
            this.lblFIO = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvChecks = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocs)).BeginInit();
            this.groupBoxDataZayavitelya.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChecks)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(135, 101);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(394, 24);
            this.cmbStatus.TabIndex = 1;
            // 
            // btnRunCheck
            // 
            this.btnRunCheck.Location = new System.Drawing.Point(6, 228);
            this.btnRunCheck.Name = "btnRunCheck";
            this.btnRunCheck.Size = new System.Drawing.Size(428, 48);
            this.btnRunCheck.TabIndex = 2;
            this.btnRunCheck.Text = "Запустить проверку";
            this.btnRunCheck.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(536, 77);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(373, 38);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Рассчитать выплату";
            this.btnCalculate.UseVisualStyleBackColor = true;
            // 
            // dgvDocs
            // 
            this.dgvDocs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocs.Location = new System.Drawing.Point(6, 21);
            this.dgvDocs.Name = "dgvDocs";
            this.dgvDocs.RowHeadersWidth = 51;
            this.dgvDocs.RowTemplate.Height = 24;
            this.dgvDocs.Size = new System.Drawing.Size(457, 255);
            this.dgvDocs.TabIndex = 4;
            // 
            // groupBoxDataZayavitelya
            // 
            this.groupBoxDataZayavitelya.Controls.Add(this.label3);
            this.groupBoxDataZayavitelya.Controls.Add(this.txtBenefit);
            this.groupBoxDataZayavitelya.Controls.Add(this.label2);
            this.groupBoxDataZayavitelya.Controls.Add(this.cmbStatus);
            this.groupBoxDataZayavitelya.Controls.Add(this.txtFIO);
            this.groupBoxDataZayavitelya.Controls.Add(this.lblFIO);
            this.groupBoxDataZayavitelya.Location = new System.Drawing.Point(12, 12);
            this.groupBoxDataZayavitelya.Name = "groupBoxDataZayavitelya";
            this.groupBoxDataZayavitelya.Size = new System.Drawing.Size(915, 143);
            this.groupBoxDataZayavitelya.TabIndex = 5;
            this.groupBoxDataZayavitelya.TabStop = false;
            this.groupBoxDataZayavitelya.Text = "Данные заявителя";
            this.groupBoxDataZayavitelya.Enter += new System.EventHandler(this.groupBoxDataZayavitelya_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(73, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Статус:";
            // 
            // txtBenefit
            // 
            this.txtBenefit.Location = new System.Drawing.Point(135, 71);
            this.txtBenefit.Name = "txtBenefit";
            this.txtBenefit.ReadOnly = true;
            this.txtBenefit.Size = new System.Drawing.Size(394, 22);
            this.txtBenefit.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Мера поддержки:";
            // 
            // txtFIO
            // 
            this.txtFIO.Location = new System.Drawing.Point(135, 43);
            this.txtFIO.Name = "txtFIO";
            this.txtFIO.ReadOnly = true;
            this.txtFIO.Size = new System.Drawing.Size(395, 22);
            this.txtFIO.TabIndex = 7;
            // 
            // lblFIO
            // 
            this.lblFIO.AutoSize = true;
            this.lblFIO.Location = new System.Drawing.Point(6, 46);
            this.lblFIO.Name = "lblFIO";
            this.lblFIO.Size = new System.Drawing.Size(123, 16);
            this.lblFIO.TabIndex = 6;
            this.lblFIO.Text = "ФИО гражданина:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvDocs);
            this.groupBox1.Location = new System.Drawing.Point(12, 161);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(469, 282);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Документы";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvChecks);
            this.groupBox2.Controls.Add(this.btnRunCheck);
            this.groupBox2.Location = new System.Drawing.Point(487, 161);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(440, 282);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Межведомственные проверки";
            // 
            // dgvChecks
            // 
            this.dgvChecks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChecks.Location = new System.Drawing.Point(6, 21);
            this.dgvChecks.Name = "dgvChecks";
            this.dgvChecks.RowHeadersWidth = 51;
            this.dgvChecks.RowTemplate.Height = 24;
            this.dgvChecks.Size = new System.Drawing.Size(428, 201);
            this.dgvChecks.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSave);
            this.groupBox3.Controls.Add(this.txtComment);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.btnCalculate);
            this.groupBox3.Location = new System.Drawing.Point(12, 449);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(915, 165);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Решение";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(536, 121);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(373, 38);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Отправить на утверждение";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // txtComment
            // 
            this.txtComment.Location = new System.Drawing.Point(12, 53);
            this.txtComment.Multiline = true;
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(518, 106);
            this.txtComment.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Комментарий / Протокол:";
            // 
            // ApplicationProcess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(939, 626);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBoxDataZayavitelya);
            this.Name = "ApplicationProcess";
            this.Text = "ApplicationProcess";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocs)).EndInit();
            this.groupBoxDataZayavitelya.ResumeLayout(false);
            this.groupBoxDataZayavitelya.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChecks)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnRunCheck;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.DataGridView dgvDocs;
        private System.Windows.Forms.GroupBox groupBoxDataZayavitelya;
        private System.Windows.Forms.TextBox txtFIO;
        private System.Windows.Forms.Label lblFIO;
        private System.Windows.Forms.TextBox txtBenefit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvChecks;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtComment;
    }
}