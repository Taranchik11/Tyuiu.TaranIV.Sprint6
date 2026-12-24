namespace Tyuiu.TaranIV.Sprint6.Task0.V10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupboxCondition_TaranIV = new GroupBox();
            textBoxCondition_TaranIV = new TextBox();
            pictureBoxCondition_TaranIV = new PictureBox();
            groupBoxData_TaranIV = new GroupBox();
            textBoxData_TaranIV = new TextBox();
            groupBoxResult_TaranIV = new GroupBox();
            textBoxResult_TaranIV = new TextBox();
            groupboxCondition_TaranIV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCondition_TaranIV).BeginInit();
            groupBoxData_TaranIV.SuspendLayout();
            groupBoxResult_TaranIV.SuspendLayout();
            SuspendLayout();
            // 
            // groupboxCondition_TaranIV
            // 
            groupboxCondition_TaranIV.AccessibleDescription = "";
            groupboxCondition_TaranIV.AccessibleName = "";
            groupboxCondition_TaranIV.Controls.Add(textBoxCondition_TaranIV);
            groupboxCondition_TaranIV.Controls.Add(pictureBoxCondition_TaranIV);
            groupboxCondition_TaranIV.Location = new Point(0, 0);
            groupboxCondition_TaranIV.Name = "groupboxCondition_TaranIV";
            groupboxCondition_TaranIV.Size = new Size(604, 100);
            groupboxCondition_TaranIV.TabIndex = 0;
            groupboxCondition_TaranIV.TabStop = false;
            groupboxCondition_TaranIV.Text = "Условие";
            groupboxCondition_TaranIV.Enter += groupBox1_Enter;
            // 
            // textBoxCondition_TaranIV
            // 
            textBoxCondition_TaranIV.Location = new Point(6, 22);
            textBoxCondition_TaranIV.Name = "textBoxCondition_TaranIV";
            textBoxCondition_TaranIV.ReadOnly = true;
            textBoxCondition_TaranIV.Size = new Size(214, 23);
            textBoxCondition_TaranIV.TabIndex = 1;
            textBoxCondition_TaranIV.Text = "Вычислить выражение по формуле: ";
            textBoxCondition_TaranIV.TextChanged += textBoxCondition_TaranIV_TextChanged;
            // 
            // pictureBoxCondition_TaranIV
            // 
            pictureBoxCondition_TaranIV.Image = (Image)resources.GetObject("pictureBoxCondition_TaranIV.Image");
            pictureBoxCondition_TaranIV.Location = new Point(248, 22);
            pictureBoxCondition_TaranIV.Name = "pictureBoxCondition_TaranIV";
            pictureBoxCondition_TaranIV.Size = new Size(342, 62);
            pictureBoxCondition_TaranIV.TabIndex = 0;
            pictureBoxCondition_TaranIV.TabStop = false;
            pictureBoxCondition_TaranIV.Click += pictureBox1_Click;
            // 
            // groupBoxData_TaranIV
            // 
            groupBoxData_TaranIV.Controls.Add(textBoxData_TaranIV);
            groupBoxData_TaranIV.Location = new Point(0, 106);
            groupBoxData_TaranIV.Name = "groupBoxData_TaranIV";
            groupBoxData_TaranIV.Size = new Size(283, 44);
            groupBoxData_TaranIV.TabIndex = 1;
            groupBoxData_TaranIV.TabStop = false;
            groupBoxData_TaranIV.Text = "Данные";
            // 
            // textBoxData_TaranIV
            // 
            textBoxData_TaranIV.Location = new Point(12, 15);
            textBoxData_TaranIV.Name = "textBoxData_TaranIV";
            textBoxData_TaranIV.ReadOnly = true;
            textBoxData_TaranIV.Size = new Size(100, 23);
            textBoxData_TaranIV.TabIndex = 0;
            textBoxData_TaranIV.Text = "X = 2";
            // 
            // groupBoxResult_TaranIV
            // 
            groupBoxResult_TaranIV.Controls.Add(textBoxResult_TaranIV);
            groupBoxResult_TaranIV.Location = new Point(289, 106);
            groupBoxResult_TaranIV.Name = "groupBoxResult_TaranIV";
            groupBoxResult_TaranIV.Size = new Size(317, 44);
            groupBoxResult_TaranIV.TabIndex = 2;
            groupBoxResult_TaranIV.TabStop = false;
            groupBoxResult_TaranIV.Text = "Результат";
            // 
            // textBoxResult_TaranIV
            // 
            textBoxResult_TaranIV.Location = new Point(3, 19);
            textBoxResult_TaranIV.Name = "textBoxResult_TaranIV";
            textBoxResult_TaranIV.ReadOnly = true;
            textBoxResult_TaranIV.Size = new Size(100, 23);
            textBoxResult_TaranIV.TabIndex = 0;
            textBoxResult_TaranIV.TextChanged += textBox1_TextChanged_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(606, 151);
            Controls.Add(groupBoxResult_TaranIV);
            Controls.Add(groupBoxData_TaranIV);
            Controls.Add(groupboxCondition_TaranIV);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupboxCondition_TaranIV.ResumeLayout(false);
            groupboxCondition_TaranIV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCondition_TaranIV).EndInit();
            groupBoxData_TaranIV.ResumeLayout(false);
            groupBoxData_TaranIV.PerformLayout();
            groupBoxResult_TaranIV.ResumeLayout(false);
            groupBoxResult_TaranIV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupboxCondition_TaranIV;
        private PictureBox pictureBoxCondition_TaranIV;
        private TextBox textBoxCondition_TaranIV;
        private GroupBox groupBoxData_TaranIV;
        private TextBox textBoxData_TaranIV;
        private GroupBox groupBoxResult_TaranIV;
        private TextBox textBoxResult_TaranIV;
    }
}
