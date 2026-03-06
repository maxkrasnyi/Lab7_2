namespace Lab7._2_OOAP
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
            cmbTaskType = new ComboBox();
            txtTaskDescription = new TextBox();
            btnAssignTask = new Button();
            logListBox = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cmbTaskType
            // 
            cmbTaskType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTaskType.FormattingEnabled = true;
            cmbTaskType.Location = new Point(24, 45);
            cmbTaskType.Name = "cmbTaskType";
            cmbTaskType.Size = new Size(173, 28);
            cmbTaskType.TabIndex = 0;
            // 
            // txtTaskDescription
            // 
            txtTaskDescription.Location = new Point(221, 45);
            txtTaskDescription.Name = "txtTaskDescription";
            txtTaskDescription.Size = new Size(304, 27);
            txtTaskDescription.TabIndex = 1;
            // 
            // btnAssignTask
            // 
            btnAssignTask.Location = new Point(172, 100);
            btnAssignTask.Name = "btnAssignTask";
            btnAssignTask.Size = new Size(163, 29);
            btnAssignTask.TabIndex = 2;
            btnAssignTask.Text = "Призначити задачу";
            btnAssignTask.UseVisualStyleBackColor = true;
            btnAssignTask.Click += btnAssignTask_Click;
            // 
            // logListBox
            // 
            logListBox.FormattingEnabled = true;
            logListBox.Location = new Point(24, 157);
            logListBox.Name = "logListBox";
            logListBox.Size = new Size(501, 204);
            logListBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 22);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 4;
            label1.Text = "Тип задачі";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(221, 22);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 5;
            label2.Text = "Опис завдання";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 385);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(logListBox);
            Controls.Add(btnAssignTask);
            Controls.Add(txtTaskDescription);
            Controls.Add(cmbTaskType);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTaskType;
        private TextBox txtTaskDescription;
        private Button btnAssignTask;
        private ListBox logListBox;
        private Label label1;
        private Label label2;
    }
}
