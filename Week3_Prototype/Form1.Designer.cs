namespace Week3_Prototype
{
    partial class frmQueue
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
            lblTitle = new Label();
            label2 = new Label();
            lblName = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lstQueue = new ListBox();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(163, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(387, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Queue Management System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 6);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 1;
            label2.Click += label2_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 52);
            lblName.Name = "lblName";
            lblName.Size = new Size(90, 20);
            lblName.TabIndex = 2;
            lblName.Text = "Enter Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(17, 78);
            txtName.Name = "txtName";
            txtName.Size = new Size(329, 27);
            txtName.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(17, 125);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(318, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add to Queue";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(343, 125);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(327, 29);
            btnRemove.TabIndex = 2;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lstQueue
            // 
            lstQueue.FormattingEnabled = true;
            lstQueue.Location = new Point(21, 178);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(649, 104);
            lstQueue.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(22, 297);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Ready";
            // 
            // frmQueue
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 453);
            Controls.Add(lblStatus);
            Controls.Add(lstQueue);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Name = "frmQueue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Queue Management System";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label2;
        private Label lblName;
        private TextBox txtName;
        private Button btnAdd;
        private Button btnRemove;
        private ListBox lstQueue;
        private Label lblStatus;
    }
}
