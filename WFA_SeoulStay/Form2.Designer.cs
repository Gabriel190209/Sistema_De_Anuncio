namespace WFA_SeoulStay
{
    partial class Form2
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
            this.dtg = new System.Windows.Forms.DataGridView();
            this.btnTrav = new System.Windows.Forms.Button();
            this.btnOw = new System.Windows.Forms.Button();
            this.btnOut = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblItems = new System.Windows.Forms.Label();
            this.txtPesq = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dtg
            // 
            this.dtg.AllowUserToAddRows = false;
            this.dtg.AllowUserToDeleteRows = false;
            this.dtg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtg.Location = new System.Drawing.Point(61, 213);
            this.dtg.Name = "dtg";
            this.dtg.ReadOnly = true;
            this.dtg.Size = new System.Drawing.Size(688, 243);
            this.dtg.TabIndex = 3;
            this.dtg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_CellClick);
            this.dtg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_CellContentClick);
            // 
            // btnTrav
            // 
            this.btnTrav.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnTrav.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrav.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrav.ForeColor = System.Drawing.SystemColors.Control;
            this.btnTrav.Location = new System.Drawing.Point(61, 142);
            this.btnTrav.Name = "btnTrav";
            this.btnTrav.Size = new System.Drawing.Size(105, 25);
            this.btnTrav.TabIndex = 4;
            this.btnTrav.Text = "I \'am Traveler";
            this.btnTrav.UseVisualStyleBackColor = true;
            this.btnTrav.Click += new System.EventHandler(this.btnTrav_Click);
            // 
            // btnOw
            // 
            this.btnOw.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnOw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOw.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOw.ForeColor = System.Drawing.SystemColors.Control;
            this.btnOw.Location = new System.Drawing.Point(172, 142);
            this.btnOw.Name = "btnOw";
            this.btnOw.Size = new System.Drawing.Size(143, 25);
            this.btnOw.TabIndex = 5;
            this.btnOw.Text = "I \'am Owner/Manager";
            this.btnOw.UseVisualStyleBackColor = true;
            this.btnOw.Click += new System.EventHandler(this.btnOw_Click);
            // 
            // btnOut
            // 
            this.btnOut.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOut.ForeColor = System.Drawing.SystemColors.Control;
            this.btnOut.Location = new System.Drawing.Point(573, 142);
            this.btnOut.Name = "btnOut";
            this.btnOut.Size = new System.Drawing.Size(85, 25);
            this.btnOut.TabIndex = 6;
            this.btnOut.Text = "Log out";
            this.btnOut.UseVisualStyleBackColor = true;
            this.btnOut.Click += new System.EventHandler(this.btnOut_Click);
            // 
            // btnExit
            // 
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.Control;
            this.btnExit.Location = new System.Drawing.Point(664, 142);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 25);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblItems
            // 
            this.lblItems.AutoSize = true;
            this.lblItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItems.ForeColor = System.Drawing.SystemColors.Control;
            this.lblItems.Location = new System.Drawing.Point(59, 459);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(107, 15);
            this.lblItems.TabIndex = 8;
            this.lblItems.Text = "Itens encontrados:";
            // 
            // txtPesq
            // 
            this.txtPesq.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesq.Location = new System.Drawing.Point(62, 187);
            this.txtPesq.Name = "txtPesq";
            this.txtPesq.Size = new System.Drawing.Size(416, 21);
            this.txtPesq.TabIndex = 9;
            this.txtPesq.TextChanged += new System.EventHandler(this.txtPesq_TextChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAdd.Location = new System.Drawing.Point(62, 187);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(104, 23);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "+ Add Listing";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WFA_SeoulStay.Properties.Resources.WSC2022SE_TP09_Logo_1color_negative_actual_en;
            this.pictureBox1.Location = new System.Drawing.Point(309, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(188, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 483);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtPesq);
            this.Controls.Add(this.lblItems);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnOut);
            this.Controls.Add(this.btnOw);
            this.Controls.Add(this.btnTrav);
            this.Controls.Add(this.dtg);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form2";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seoul Stay - Management";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dtg;
        private System.Windows.Forms.Button btnTrav;
        private System.Windows.Forms.Button btnOw;
        private System.Windows.Forms.Button btnOut;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.TextBox txtPesq;
        private System.Windows.Forms.Button btnAdd;
    }
}