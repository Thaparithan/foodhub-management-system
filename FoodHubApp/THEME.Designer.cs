namespace foodhub
{
    partial class THEME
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
            this.dgvTheme = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnInsert = new System.Windows.Forms.Button();
            this.txtColorName = new System.Windows.Forms.TextBox();
            this.txtColorDescription = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.STAFFBTN = new System.Windows.Forms.Button();
            this.ITEMINGREDIENTBTN = new System.Windows.Forms.Button();
            this.ORDERITEMBTN = new System.Windows.Forms.Button();
            this.THEMEBTN = new System.Windows.Forms.Button();
            this.BIKEBTN = new System.Windows.Forms.Button();
            this.RIDERASSINGNMENTBTN = new System.Windows.Forms.Button();
            this.DEPENDENTBTN = new System.Windows.Forms.Button();
            this.RIDERBTN = new System.Windows.Forms.Button();
            this.INGREDIANTBTN = new System.Windows.Forms.Button();
            this.ITEMBTN = new System.Windows.Forms.Button();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.txtThemeId = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTheme
            // 
            this.dgvTheme.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheme.Location = new System.Drawing.Point(615, 99);
            this.dgvTheme.Name = "dgvTheme";
            this.dgvTheme.RowHeadersWidth = 51;
            this.dgvTheme.RowTemplate.Height = 24;
            this.dgvTheme.Size = new System.Drawing.Size(244, 289);
            this.dgvTheme.TabIndex = 187;
            this.dgvTheme.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTheme_CellContentClick);
            this.dgvTheme.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTheme_CellContentClick);
            this.dgvTheme.Click += new System.EventHandler(this.THEME_Load);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnDelete.Location = new System.Drawing.Point(716, 423);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 186;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnUpdate.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnUpdate.Location = new System.Drawing.Point(526, 423);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 185;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnInsert
            // 
            this.btnInsert.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnInsert.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnInsert.Location = new System.Drawing.Point(311, 423);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(97, 23);
            this.btnInsert.TabIndex = 184;
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = false;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // txtColorName
            // 
            this.txtColorName.Location = new System.Drawing.Point(465, 158);
            this.txtColorName.Name = "txtColorName";
            this.txtColorName.Size = new System.Drawing.Size(121, 22);
            this.txtColorName.TabIndex = 177;
            // 
            // txtColorDescription
            // 
            this.txtColorDescription.Location = new System.Drawing.Point(465, 130);
            this.txtColorDescription.Name = "txtColorDescription";
            this.txtColorDescription.Size = new System.Drawing.Size(121, 22);
            this.txtColorDescription.TabIndex = 176;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(309, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 16);
            this.label5.TabIndex = 168;
            this.label5.Text = "COLOUR NAME";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(461, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(154, 24);
            this.label4.TabIndex = 167;
            this.label4.Text = "THEME DETAILS ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(309, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 16);
            this.label3.TabIndex = 166;
            this.label3.Text = "COLOUR DISCRIPTION";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(308, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 165;
            this.label2.Text = "THEME ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(290, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 23);
            this.label1.TabIndex = 164;
            this.label1.Text = "FOOD HUB COMPANY";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(35, 464);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(63, 16);
            this.linkLabel1.TabIndex = 163;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "LOGOUT";
            // 
            // STAFFBTN
            // 
            this.STAFFBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.STAFFBTN.Location = new System.Drawing.Point(67, 423);
            this.STAFFBTN.Name = "STAFFBTN";
            this.STAFFBTN.Size = new System.Drawing.Size(173, 23);
            this.STAFFBTN.TabIndex = 162;
            this.STAFFBTN.Text = "STAFF";
            this.STAFFBTN.UseVisualStyleBackColor = true;
            this.STAFFBTN.Click += new System.EventHandler(this.STAFFBTN_Click);
            // 
            // ITEMINGREDIENTBTN
            // 
            this.ITEMINGREDIENTBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ITEMINGREDIENTBTN.Location = new System.Drawing.Point(67, 394);
            this.ITEMINGREDIENTBTN.Name = "ITEMINGREDIENTBTN";
            this.ITEMINGREDIENTBTN.Size = new System.Drawing.Size(173, 23);
            this.ITEMINGREDIENTBTN.TabIndex = 161;
            this.ITEMINGREDIENTBTN.Text = "ITEM INGREDIENT";
            this.ITEMINGREDIENTBTN.UseVisualStyleBackColor = true;
            this.ITEMINGREDIENTBTN.Click += new System.EventHandler(this.ITEMINGREDIENTBTN_Click);
            // 
            // ORDERITEMBTN
            // 
            this.ORDERITEMBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ORDERITEMBTN.Location = new System.Drawing.Point(67, 365);
            this.ORDERITEMBTN.Name = "ORDERITEMBTN";
            this.ORDERITEMBTN.Size = new System.Drawing.Size(173, 23);
            this.ORDERITEMBTN.TabIndex = 160;
            this.ORDERITEMBTN.Text = "ORDER ITEM";
            this.ORDERITEMBTN.UseVisualStyleBackColor = true;
            this.ORDERITEMBTN.Click += new System.EventHandler(this.ORDERITEMBTN_Click);
            // 
            // THEMEBTN
            // 
            this.THEMEBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.THEMEBTN.Location = new System.Drawing.Point(67, 336);
            this.THEMEBTN.Name = "THEMEBTN";
            this.THEMEBTN.Size = new System.Drawing.Size(173, 23);
            this.THEMEBTN.TabIndex = 159;
            this.THEMEBTN.Text = "THEME";
            this.THEMEBTN.UseVisualStyleBackColor = true;
            this.THEMEBTN.Click += new System.EventHandler(this.THEMEBTN_Click);
            // 
            // BIKEBTN
            // 
            this.BIKEBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BIKEBTN.Location = new System.Drawing.Point(67, 307);
            this.BIKEBTN.Name = "BIKEBTN";
            this.BIKEBTN.Size = new System.Drawing.Size(173, 23);
            this.BIKEBTN.TabIndex = 158;
            this.BIKEBTN.Text = "BIKE";
            this.BIKEBTN.UseVisualStyleBackColor = true;
            this.BIKEBTN.Click += new System.EventHandler(this.BIKEBTN_Click);
            // 
            // RIDERASSINGNMENTBTN
            // 
            this.RIDERASSINGNMENTBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RIDERASSINGNMENTBTN.Location = new System.Drawing.Point(67, 278);
            this.RIDERASSINGNMENTBTN.Name = "RIDERASSINGNMENTBTN";
            this.RIDERASSINGNMENTBTN.Size = new System.Drawing.Size(173, 23);
            this.RIDERASSINGNMENTBTN.TabIndex = 157;
            this.RIDERASSINGNMENTBTN.Text = "RIDER_ASSIGNMENT";
            this.RIDERASSINGNMENTBTN.UseVisualStyleBackColor = true;
            this.RIDERASSINGNMENTBTN.Click += new System.EventHandler(this.RIDERASSINGNMENTBTN_Click);
            // 
            // DEPENDENTBTN
            // 
            this.DEPENDENTBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DEPENDENTBTN.Location = new System.Drawing.Point(67, 249);
            this.DEPENDENTBTN.Name = "DEPENDENTBTN";
            this.DEPENDENTBTN.Size = new System.Drawing.Size(173, 23);
            this.DEPENDENTBTN.TabIndex = 156;
            this.DEPENDENTBTN.Text = "DEPENDENT";
            this.DEPENDENTBTN.UseVisualStyleBackColor = true;
            this.DEPENDENTBTN.Click += new System.EventHandler(this.DEPENDENTBTN_Click);
            // 
            // RIDERBTN
            // 
            this.RIDERBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RIDERBTN.Location = new System.Drawing.Point(67, 220);
            this.RIDERBTN.Name = "RIDERBTN";
            this.RIDERBTN.Size = new System.Drawing.Size(173, 23);
            this.RIDERBTN.TabIndex = 155;
            this.RIDERBTN.Text = "RIDER";
            this.RIDERBTN.UseVisualStyleBackColor = true;
            this.RIDERBTN.Click += new System.EventHandler(this.RIDERBTN_Click);
            // 
            // INGREDIANTBTN
            // 
            this.INGREDIANTBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.INGREDIANTBTN.Location = new System.Drawing.Point(67, 191);
            this.INGREDIANTBTN.Name = "INGREDIANTBTN";
            this.INGREDIANTBTN.Size = new System.Drawing.Size(173, 23);
            this.INGREDIANTBTN.TabIndex = 154;
            this.INGREDIANTBTN.Text = "INGREDIENT";
            this.INGREDIANTBTN.UseVisualStyleBackColor = true;
            this.INGREDIANTBTN.Click += new System.EventHandler(this.INGREDIANTBTN_Click);
            // 
            // ITEMBTN
            // 
            this.ITEMBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ITEMBTN.Location = new System.Drawing.Point(67, 162);
            this.ITEMBTN.Name = "ITEMBTN";
            this.ITEMBTN.Size = new System.Drawing.Size(173, 23);
            this.ITEMBTN.TabIndex = 153;
            this.ITEMBTN.Text = "ITEM";
            this.ITEMBTN.UseVisualStyleBackColor = true;
            this.ITEMBTN.Click += new System.EventHandler(this.ITEMBTN_Click);
            // 
            // btnOrder
            // 
            this.btnOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.Location = new System.Drawing.Point(67, 133);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(173, 23);
            this.btnOrder.TabIndex = 152;
            this.btnOrder.Text = "ORDER";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnCustomer
            // 
            this.btnCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomer.Location = new System.Drawing.Point(67, 104);
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Size = new System.Drawing.Size(173, 23);
            this.btnCustomer.TabIndex = 151;
            this.btnCustomer.Text = "CUSTOMER";
            this.btnCustomer.UseVisualStyleBackColor = true;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // 
            // btnHome
            // 
            this.btnHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.Location = new System.Drawing.Point(38, 75);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(158, 23);
            this.btnHome.TabIndex = 150;
            this.btnHome.Text = "HOME";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox2.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.textBox2.Location = new System.Drawing.Point(67, 37);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 149;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox1.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.textBox1.Location = new System.Drawing.Point(67, 15);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 148;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::foodhub.Properties.Resources.LOGO;
            this.pictureBox2.Location = new System.Drawing.Point(805, 9);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(54, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 188;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::foodhub.Properties.Resources.LOGIN_LOGO;
            this.pictureBox1.Location = new System.Drawing.Point(17, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 44);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 147;
            this.pictureBox1.TabStop = false;
            // 
            // txtThemeId
            // 
            this.txtThemeId.Location = new System.Drawing.Point(465, 99);
            this.txtThemeId.Name = "txtThemeId";
            this.txtThemeId.Size = new System.Drawing.Size(121, 22);
            this.txtThemeId.TabIndex = 189;
            // 
            // THEME
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::foodhub.Properties.Resources.BACKGROUND;
            this.ClientSize = new System.Drawing.Size(877, 488);
            this.Controls.Add(this.txtThemeId);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.dgvTheme);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.txtColorName);
            this.Controls.Add(this.txtColorDescription);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.STAFFBTN);
            this.Controls.Add(this.ITEMINGREDIENTBTN);
            this.Controls.Add(this.ORDERITEMBTN);
            this.Controls.Add(this.THEMEBTN);
            this.Controls.Add(this.BIKEBTN);
            this.Controls.Add(this.RIDERASSINGNMENTBTN);
            this.Controls.Add(this.DEPENDENTBTN);
            this.Controls.Add(this.RIDERBTN);
            this.Controls.Add(this.INGREDIANTBTN);
            this.Controls.Add(this.ITEMBTN);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.btnCustomer);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "THEME";
            this.Text = "THEME";
            this.Click += new System.EventHandler(this.THEME_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridView dgvTheme;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.TextBox txtColorName;
        private System.Windows.Forms.TextBox txtColorDescription;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button STAFFBTN;
        private System.Windows.Forms.Button ITEMINGREDIENTBTN;
        private System.Windows.Forms.Button ORDERITEMBTN;
        private System.Windows.Forms.Button THEMEBTN;
        private System.Windows.Forms.Button BIKEBTN;
        private System.Windows.Forms.Button RIDERASSINGNMENTBTN;
        private System.Windows.Forms.Button DEPENDENTBTN;
        private System.Windows.Forms.Button RIDERBTN;
        private System.Windows.Forms.Button INGREDIANTBTN;
        private System.Windows.Forms.Button ITEMBTN;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtThemeId;
    }
}