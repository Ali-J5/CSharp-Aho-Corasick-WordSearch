namespace KSU.CIS300.WordSearch
{
    partial class UserInterface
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
            uxLoad = new System.Windows.Forms.Button();
            uxLetters = new System.Windows.Forms.Button();
            uxGiveUp = new System.Windows.Forms.Button();
            uxCheck = new System.Windows.Forms.Button();
            uxOpenFileDialog = new System.Windows.Forms.OpenFileDialog();
            uxMatchesList = new System.Windows.Forms.ListBox();
            uxMatchesLabel = new System.Windows.Forms.Label();
            uxNew = new System.Windows.Forms.FlowLayoutPanel();
            SuspendLayout();
            // 
            // uxLoad
            // 
            uxLoad.Location = new System.Drawing.Point(12, 12);
            uxLoad.Name = "uxLoad";
            uxLoad.Size = new System.Drawing.Size(105, 23);
            uxLoad.TabIndex = 0;
            uxLoad.Text = "Load Dictionary";
            uxLoad.UseVisualStyleBackColor = true;
            uxLoad.Click += LoadClick;
            // 
            // uxLetters
            // 
            uxLetters.Enabled = false;
            uxLetters.Location = new System.Drawing.Point(138, 12);
            uxLetters.Name = "uxLetters";
            uxLetters.Size = new System.Drawing.Size(105, 23);
            uxLetters.TabIndex = 1;
            uxLetters.Text = "New Letters";
            uxLetters.UseVisualStyleBackColor = true;
            uxLetters.Click += NewClick;
            // 
            // uxGiveUp
            // 
            uxGiveUp.Location = new System.Drawing.Point(309, 12);
            uxGiveUp.Name = "uxGiveUp";
            uxGiveUp.Size = new System.Drawing.Size(105, 23);
            uxGiveUp.TabIndex = 2;
            uxGiveUp.Text = "Give Up";
            uxGiveUp.UseVisualStyleBackColor = true;
            uxGiveUp.Click += GiveUpClick;
            // 
            // uxCheck
            // 
            uxCheck.Location = new System.Drawing.Point(436, 12);
            uxCheck.Name = "uxCheck";
            uxCheck.Size = new System.Drawing.Size(105, 23);
            uxCheck.TabIndex = 3;
            uxCheck.Text = "Check Selection";
            uxCheck.UseVisualStyleBackColor = true;
            uxCheck.Click += CheckClick;
            // 
            // uxOpenFileDialog
            // 
            uxOpenFileDialog.FileName = "openFileDialog1";
            // 
            // uxMatchesList
            // 
            uxMatchesList.FormattingEnabled = true;
            uxMatchesList.ItemHeight = 15;
            uxMatchesList.Location = new System.Drawing.Point(107, 131);
            uxMatchesList.MultiColumn = true;
            uxMatchesList.Name = "uxMatchesList";
            uxMatchesList.Size = new System.Drawing.Size(336, 94);
            uxMatchesList.TabIndex = 4;
            // 
            // uxMatchesLabel
            // 
            uxMatchesLabel.AutoSize = true;
            uxMatchesLabel.Location = new System.Drawing.Point(216, 113);
            uxMatchesLabel.Name = "uxMatchesLabel";
            uxMatchesLabel.Size = new System.Drawing.Size(78, 15);
            uxMatchesLabel.TabIndex = 5;
            uxMatchesLabel.Text = "Words Found";
            // 
            // uxNew
            // 
            uxNew.Location = new System.Drawing.Point(12, 41);
            uxNew.Name = "uxNew";
            uxNew.Size = new System.Drawing.Size(529, 69);
            uxNew.TabIndex = 6;
            // 
            // UserInterface
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(554, 234);
            Controls.Add(uxNew);
            Controls.Add(uxMatchesLabel);
            Controls.Add(uxMatchesList);
            Controls.Add(uxCheck);
            Controls.Add(uxGiveUp);
            Controls.Add(uxLetters);
            Controls.Add(uxLoad);
            Name = "UserInterface";
            Text = "Linear Word Seach Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button uxLoad;
        private System.Windows.Forms.Button uxLetters;
        private System.Windows.Forms.Button uxGiveUp;
        private System.Windows.Forms.Button uxCheck;
        private System.Windows.Forms.OpenFileDialog uxOpenFileDialog;
        private System.Windows.Forms.ListBox uxMatchesList;
        private System.Windows.Forms.Label uxMatchesLabel;
        private System.Windows.Forms.FlowLayoutPanel uxNew;
    }
}

