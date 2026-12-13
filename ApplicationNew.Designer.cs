namespace РИАТ_бд
{
    partial class ApplicationNew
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
            this.btnAttach = new System.Windows.Forms.Button();
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.chkConsent = new System.Windows.Forms.CheckBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.groupBoxChoose = new System.Windows.Forms.GroupBox();
            this.cmbBenefit = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxDocuments = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBoxChoose.SuspendLayout();
            this.groupBoxDocuments.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAttach
            // 
            this.btnAttach.Location = new System.Drawing.Point(401, 178);
            this.btnAttach.Name = "btnAttach";
            this.btnAttach.Size = new System.Drawing.Size(162, 39);
            this.btnAttach.TabIndex = 1;
            this.btnAttach.Text = "Прикрепить файл";
            this.btnAttach.UseVisualStyleBackColor = true;
            // 
            // lstFiles
            // 
            this.lstFiles.FormattingEnabled = true;
            this.lstFiles.ItemHeight = 16;
            this.lstFiles.Location = new System.Drawing.Point(9, 21);
            this.lstFiles.Name = "lstFiles";
            this.lstFiles.Size = new System.Drawing.Size(386, 196);
            this.lstFiles.TabIndex = 2;
            // 
            // chkConsent
            // 
            this.chkConsent.AutoSize = true;
            this.chkConsent.Location = new System.Drawing.Point(9, 21);
            this.chkConsent.Name = "chkConsent";
            this.chkConsent.Size = new System.Drawing.Size(340, 20);
            this.chkConsent.TabIndex = 3;
            this.chkConsent.Text = "Я согласен на обработку персональных данных";
            this.chkConsent.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSubmit.Location = new System.Drawing.Point(78, 47);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(422, 53);
            this.btnSubmit.TabIndex = 4;
            this.btnSubmit.Text = "Отправить заявление";
            this.btnSubmit.UseVisualStyleBackColor = true;
            // 
            // groupBoxChoose
            // 
            this.groupBoxChoose.Controls.Add(this.cmbBenefit);
            this.groupBoxChoose.Controls.Add(this.label1);
            this.groupBoxChoose.Location = new System.Drawing.Point(12, 12);
            this.groupBoxChoose.Name = "groupBoxChoose";
            this.groupBoxChoose.Size = new System.Drawing.Size(569, 110);
            this.groupBoxChoose.TabIndex = 5;
            this.groupBoxChoose.TabStop = false;
            this.groupBoxChoose.Text = "Выбор услуги";
            // 
            // cmbBenefit
            // 
            this.cmbBenefit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBenefit.FormattingEnabled = true;
            this.cmbBenefit.Location = new System.Drawing.Point(9, 67);
            this.cmbBenefit.Name = "cmbBenefit";
            this.cmbBenefit.Size = new System.Drawing.Size(554, 24);
            this.cmbBenefit.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 18);
            this.label1.TabIndex = 6;
            this.label1.Text = "Выберите меру социальной поддержки:";
            // 
            // groupBoxDocuments
            // 
            this.groupBoxDocuments.Controls.Add(this.lstFiles);
            this.groupBoxDocuments.Controls.Add(this.btnAttach);
            this.groupBoxDocuments.Location = new System.Drawing.Point(12, 128);
            this.groupBoxDocuments.Name = "groupBoxDocuments";
            this.groupBoxDocuments.Size = new System.Drawing.Size(569, 228);
            this.groupBoxDocuments.TabIndex = 6;
            this.groupBoxDocuments.TabStop = false;
            this.groupBoxDocuments.Text = "Необходимые документы";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSubmit);
            this.groupBox1.Controls.Add(this.chkConsent);
            this.groupBox1.Location = new System.Drawing.Point(12, 362);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(569, 110);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // ApplicationNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 482);
            this.Controls.Add(this.groupBoxChoose);
            this.Controls.Add(this.groupBoxDocuments);
            this.Controls.Add(this.groupBox1);
            this.Name = "ApplicationNew";
            this.Text = "ApplicationNew";
            this.groupBoxChoose.ResumeLayout(false);
            this.groupBoxChoose.PerformLayout();
            this.groupBoxDocuments.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAttach;
        private System.Windows.Forms.ListBox lstFiles;
        private System.Windows.Forms.CheckBox chkConsent;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.GroupBox groupBoxChoose;
        private System.Windows.Forms.ComboBox cmbBenefit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxDocuments;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}