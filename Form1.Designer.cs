namespace SqlIntegration
{
    partial class SqlExecuter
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
            this.TxtQuery = new System.Windows.Forms.RichTextBox();
            this.TxtResult = new System.Windows.Forms.RichTextBox();
            this.SqlRun = new System.Windows.Forms.Button();
            this.ClearForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TxtQuery
            // 
            this.TxtQuery.Location = new System.Drawing.Point(13, 13);
            this.TxtQuery.Name = "TxtQuery";
            this.TxtQuery.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.TxtQuery.Size = new System.Drawing.Size(573, 352);
            this.TxtQuery.TabIndex = 0;
            this.TxtQuery.Text = "";
            // 
            // TxtResult
            // 
            this.TxtResult.Location = new System.Drawing.Point(593, 13);
            this.TxtResult.Name = "TxtResult";
            this.TxtResult.Size = new System.Drawing.Size(195, 352);
            this.TxtResult.TabIndex = 1;
            this.TxtResult.Text = "";
            // 
            // SqlRun
            // 
            this.SqlRun.Location = new System.Drawing.Point(13, 380);
            this.SqlRun.Name = "SqlRun";
            this.SqlRun.Size = new System.Drawing.Size(117, 42);
            this.SqlRun.TabIndex = 2;
            this.SqlRun.Text = "Çalıştır";
            this.SqlRun.UseVisualStyleBackColor = true;
            this.SqlRun.Click += new System.EventHandler(this.SqlRun_Click);
            // 
            // ClearForm
            // 
            this.ClearForm.Location = new System.Drawing.Point(174, 380);
            this.ClearForm.Name = "ClearForm";
            this.ClearForm.Size = new System.Drawing.Size(112, 41);
            this.ClearForm.TabIndex = 3;
            this.ClearForm.Text = "Formu Temizle";
            this.ClearForm.UseVisualStyleBackColor = true;
            this.ClearForm.Click += new System.EventHandler(this.ClearForm_Click);
            // 
            // SqlExecuter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ClearForm);
            this.Controls.Add(this.SqlRun);
            this.Controls.Add(this.TxtResult);
            this.Controls.Add(this.TxtQuery);
            this.Name = "SqlExecuter";
            this.Text = "Sql Executer";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox TxtQuery;
        private System.Windows.Forms.RichTextBox TxtResult;
        private System.Windows.Forms.Button SqlRun;
        private System.Windows.Forms.Button ClearForm;
    }
}

