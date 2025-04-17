namespace KSU.CIS300.WordSearch
{
    partial class TextPrompt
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
            uxTextBox_UserText = new System.Windows.Forms.TextBox();
            uxOk = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // uxTextBox_UserText
            // 
            uxTextBox_UserText.Location = new System.Drawing.Point(12, 12);
            uxTextBox_UserText.MaxLength = 24;
            uxTextBox_UserText.Name = "uxTextBox_UserText";
            uxTextBox_UserText.Size = new System.Drawing.Size(281, 23);
            uxTextBox_UserText.TabIndex = 0;
            // 
            // uxOk
            // 
            uxOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            uxOk.Location = new System.Drawing.Point(122, 41);
            uxOk.Name = "uxOk";
            uxOk.Size = new System.Drawing.Size(68, 29);
            uxOk.TabIndex = 1;
            uxOk.Text = "OK";
            uxOk.UseVisualStyleBackColor = true;
            // 
            // TextPrompt
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(311, 75);
            Controls.Add(uxOk);
            Controls.Add(uxTextBox_UserText);
            Name = "TextPrompt";
            Text = "TextPrompt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox uxTextBox_UserText;
        private System.Windows.Forms.Button uxOk;
    }
}