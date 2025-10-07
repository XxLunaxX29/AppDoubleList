namespace AppDoubleList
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
            btnAdd = new Button();
            btnRemove = new Button();
            btnCount = new Button();
            txtData = new TextBox();
            txtList = new TextBox();
            lblData = new Label();
            btnClear = new Button();
            btnShow = new Button();
            btnReverseShow = new Button();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(226, 52);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(226, 87);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(112, 29);
            btnRemove.TabIndex = 1;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnCount
            // 
            btnCount.Location = new Point(226, 192);
            btnCount.Name = "btnCount";
            btnCount.Size = new Size(112, 29);
            btnCount.TabIndex = 2;
            btnCount.Text = "Count";
            btnCount.UseVisualStyleBackColor = true;
            btnCount.Click += btnCount_Click;
            // 
            // txtData
            // 
            txtData.Location = new Point(56, 50);
            txtData.Name = "txtData";
            txtData.Size = new Size(164, 27);
            txtData.TabIndex = 3;
            // 
            // txtList
            // 
            txtList.Location = new Point(387, 50);
            txtList.Multiline = true;
            txtList.Name = "txtList";
            txtList.Size = new Size(376, 317);
            txtList.TabIndex = 4;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new Point(9, 56);
            lblData.Name = "lblData";
            lblData.Size = new Size(41, 20);
            lblData.TabIndex = 5;
            lblData.Text = "Data";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(226, 227);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 29);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(226, 122);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(112, 29);
            btnShow.TabIndex = 7;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnReverseShow
            // 
            btnReverseShow.Location = new Point(226, 157);
            btnReverseShow.Name = "btnReverseShow";
            btnReverseShow.Size = new Size(112, 29);
            btnReverseShow.TabIndex = 8;
            btnReverseShow.Text = "ReverseShow";
            btnReverseShow.UseVisualStyleBackColor = true;
            btnReverseShow.Click += btnReverseShow_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReverseShow);
            Controls.Add(btnShow);
            Controls.Add(btnClear);
            Controls.Add(lblData);
            Controls.Add(txtList);
            Controls.Add(txtData);
            Controls.Add(btnCount);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnRemove;
        private Button btnCount;
        private TextBox txtData;
        private TextBox txtList;
        private Label lblData;
        private Button btnClear;
        private Button btnShow;
        private Button btnReverseShow;
    }
}
