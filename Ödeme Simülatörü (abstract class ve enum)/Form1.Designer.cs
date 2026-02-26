namespace Ödeme_Simülatörü__abstract_class_ve_enum_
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
            txtTutar = new TextBox();
            cmbOdemeTuru = new ComboBox();
            btnode = new Button();
            lblsonuc = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(113, 121);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(125, 27);
            txtTutar.TabIndex = 0;
            // 
            // cmbOdemeTuru
            // 
            cmbOdemeTuru.FormattingEnabled = true;
            cmbOdemeTuru.Location = new Point(254, 121);
            cmbOdemeTuru.Name = "cmbOdemeTuru";
            cmbOdemeTuru.Size = new Size(151, 28);
            cmbOdemeTuru.TabIndex = 1;
            // 
            // btnode
            // 
            btnode.Location = new Point(441, 121);
            btnode.Name = "btnode";
            btnode.Size = new Size(94, 29);
            btnode.TabIndex = 2;
            btnode.Text = "Öde";
            btnode.UseVisualStyleBackColor = true;
            btnode.Click += btnode_Click;
            // 
            // lblsonuc
            // 
            lblsonuc.AutoSize = true;
            lblsonuc.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblsonuc.Location = new Point(26, 189);
            lblsonuc.Name = "lblsonuc";
            lblsonuc.Size = new Size(79, 31);
            lblsonuc.TabIndex = 3;
            lblsonuc.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.Location = new Point(26, 121);
            label1.Name = "label1";
            label1.Size = new Size(69, 31);
            label1.TabIndex = 4;
            label1.Text = "Tutar";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(64, 23);
            label2.Name = "label2";
            label2.Size = new Size(326, 54);
            label2.TabIndex = 5;
            label2.Text = "ÖDEME SİSTEMİ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSalmon;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblsonuc);
            Controls.Add(btnode);
            Controls.Add(cmbOdemeTuru);
            Controls.Add(txtTutar);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTutar;
        private ComboBox cmbOdemeTuru;
        private Button btnode;
        private Label lblsonuc;
        private Label label1;
        private Label label2;
    }
}
