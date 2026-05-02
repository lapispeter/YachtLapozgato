namespace YachtLapozgato
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtId = new TextBox();
            txtName = new TextBox();
            txtDate = new TextBox();
            txtCategory = new TextBox();
            txtAmount = new TextBox();
            txtNote = new TextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnPrevious = new Button();
            btnNext = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.Location = new Point(353, 28);
            label1.Name = "label1";
            label1.Size = new Size(171, 32);
            label1.TabIndex = 0;
            label1.Text = "Yacht kölségek";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(139, 108);
            label2.Name = "label2";
            label2.Size = new Size(17, 15);
            label2.TabIndex = 1;
            label2.Text = "Id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(139, 153);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 2;
            label3.Text = "Yacht név";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(139, 209);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 3;
            label4.Text = "Dátum";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(139, 265);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 4;
            label5.Text = "Kategória";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(139, 315);
            label6.Name = "label6";
            label6.Size = new Size(44, 15);
            label6.TabIndex = 5;
            label6.Text = "Összeg";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(139, 358);
            label7.Name = "label7";
            label7.Size = new Size(69, 15);
            label7.TabIndex = 6;
            label7.Text = "Megjegyzés";
            // 
            // txtId
            // 
            txtId.Location = new Point(314, 105);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 8;
            // 
            // txtName
            // 
            txtName.Location = new Point(314, 150);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 9;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(314, 206);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(100, 23);
            txtDate.TabIndex = 10;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(314, 262);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(100, 23);
            txtCategory.TabIndex = 11;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(314, 312);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 23);
            txtAmount.TabIndex = 12;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(314, 355);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(100, 23);
            txtNote.TabIndex = 13;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(556, 150);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(75, 23);
            btnPrevious.TabIndex = 14;
            btnPrevious.Text = "Előző";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(556, 265);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 23);
            btnNext.TabIndex = 15;
            btnNext.Text = "Következő";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNext);
            Controls.Add(btnPrevious);
            Controls.Add(txtNote);
            Controls.Add(txtAmount);
            Controls.Add(txtCategory);
            Controls.Add(txtDate);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtDate;
        private TextBox txtCategory;
        private TextBox txtAmount;
        private TextBox txtNote;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnPrevious;
        private Button btnNext;

    }
}
