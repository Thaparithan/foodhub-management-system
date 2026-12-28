namespace foodhub
{
    partial class ORDER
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
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.dgvOrder = new System.Windows.Forms.DataGridView();
            this.DELETEBTN = new System.Windows.Forms.Button();
            this.UPDATEBTN = new System.Windows.Forms.Button();
            this.INSERBTN = new System.Windows.Forms.Button();
            this.txtPaymentMethod = new System.Windows.Forms.TextBox();
            this.txtOrderAmount = new System.Windows.Forms.TextBox();
            this.txtOrderStatus = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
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
            this.ORDERBTN = new System.Windows.Forms.Button();
            this.CUSTOMERBTN = new System.Windows.Forms.Button();
            this.HOMEBTN = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmbStaffId = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbCustomerId = new System.Windows.Forms.ComboBox();
            this.cmbEmployeeId = new System.Windows.Forms.ComboBox();
            this.txtOrderNo = new System.Windows.Forms.TextBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.dtpOrderTime = new System.Windows.Forms.DateTimePicker();
            this.dtpDispatchTime = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::foodhub.Properties.Resources.LOGO;
            this.pictureBox2.Location = new System.Drawing.Point(805, 9);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(54, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 146;
            this.pictureBox2.TabStop = false;
            // 
            // dgvOrder
            // 
            this.dgvOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrder.Location = new System.Drawing.Point(615, 99);
            this.dgvOrder.Name = "dgvOrder";
            this.dgvOrder.RowHeadersWidth = 51;
            this.dgvOrder.RowTemplate.Height = 24;
            this.dgvOrder.Size = new System.Drawing.Size(244, 289);
            this.dgvOrder.TabIndex = 145;
            this.dgvOrder.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrder_CellContentClick);
            // 
            // DELETEBTN
            // 
            this.DELETEBTN.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.DELETEBTN.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.DELETEBTN.Location = new System.Drawing.Point(716, 423);
            this.DELETEBTN.Name = "DELETEBTN";
            this.DELETEBTN.Size = new System.Drawing.Size(75, 23);
            this.DELETEBTN.TabIndex = 144;
            this.DELETEBTN.Text = "DELETE";
            this.DELETEBTN.UseVisualStyleBackColor = false;
            this.DELETEBTN.Click += new System.EventHandler(this.DELETEBTN_Click);
            // 
            // UPDATEBTN
            // 
            this.UPDATEBTN.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.UPDATEBTN.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.UPDATEBTN.Location = new System.Drawing.Point(526, 423);
            this.UPDATEBTN.Name = "UPDATEBTN";
            this.UPDATEBTN.Size = new System.Drawing.Size(75, 23);
            this.UPDATEBTN.TabIndex = 143;
            this.UPDATEBTN.Text = "UPDATE";
            this.UPDATEBTN.UseVisualStyleBackColor = false;
            this.UPDATEBTN.Click += new System.EventHandler(this.UPDATEBTN_Click);
            // 
            // INSERBTN
            // 
            this.INSERBTN.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.INSERBTN.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.INSERBTN.Location = new System.Drawing.Point(311, 423);
            this.INSERBTN.Name = "INSERBTN";
            this.INSERBTN.Size = new System.Drawing.Size(97, 23);
            this.INSERBTN.TabIndex = 142;
            this.INSERBTN.Text = "INSERT";
            this.INSERBTN.UseVisualStyleBackColor = false;
            this.INSERBTN.Click += new System.EventHandler(this.INSERBTN_Click);
            // 
            // txtPaymentMethod
            // 
            this.txtPaymentMethod.Location = new System.Drawing.Point(465, 185);
            this.txtPaymentMethod.Name = "txtPaymentMethod";
            this.txtPaymentMethod.Size = new System.Drawing.Size(121, 22);
            this.txtPaymentMethod.TabIndex = 136;
            // 
            // txtOrderAmount
            // 
            this.txtOrderAmount.Location = new System.Drawing.Point(465, 158);
            this.txtOrderAmount.Name = "txtOrderAmount";
            this.txtOrderAmount.Size = new System.Drawing.Size(121, 22);
            this.txtOrderAmount.TabIndex = 135;
            // 
            // txtOrderStatus
            // 
            this.txtOrderStatus.Location = new System.Drawing.Point(465, 130);
            this.txtOrderStatus.Name = "txtOrderStatus";
            this.txtOrderStatus.Size = new System.Drawing.Size(121, 22);
            this.txtOrderStatus.TabIndex = 134;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(308, 343);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 16);
            this.label11.TabIndex = 132;
            this.label11.Text = "EMPLOYEE ID";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(308, 314);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(100, 16);
            this.label10.TabIndex = 131;
            this.label10.Text = "CUSTOMER ID";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(308, 285);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 16);
            this.label9.TabIndex = 130;
            this.label9.Text = "DISPATCH TIME";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(308, 256);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 16);
            this.label8.TabIndex = 129;
            this.label8.Text = "ORDER TIME";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(308, 227);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 16);
            this.label7.TabIndex = 128;
            this.label7.Text = "ORDER DATE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(308, 198);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(135, 16);
            this.label6.TabIndex = 127;
            this.label6.Text = "PAYMENT METHOD";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(309, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 16);
            this.label5.TabIndex = 126;
            this.label5.Text = "ORDER AMOUNT";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(461, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(153, 24);
            this.label4.TabIndex = 125;
            this.label4.Text = "ORDER DETAILS ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(309, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 16);
            this.label3.TabIndex = 124;
            this.label3.Text = "ORDER STATUS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(308, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 16);
            this.label2.TabIndex = 123;
            this.label2.Text = "ORDER NO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(290, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 23);
            this.label1.TabIndex = 122;
            this.label1.Text = "FOOD HUB COMPANY";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(35, 464);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(63, 16);
            this.linkLabel1.TabIndex = 121;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "LOGOUT";
            // 
            // STAFFBTN
            // 
            this.STAFFBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.STAFFBTN.Location = new System.Drawing.Point(67, 423);
            this.STAFFBTN.Name = "STAFFBTN";
            this.STAFFBTN.Size = new System.Drawing.Size(173, 23);
            this.STAFFBTN.TabIndex = 120;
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
            this.ITEMINGREDIENTBTN.TabIndex = 119;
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
            this.ORDERITEMBTN.TabIndex = 118;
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
            this.THEMEBTN.TabIndex = 117;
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
            this.BIKEBTN.TabIndex = 116;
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
            this.RIDERASSINGNMENTBTN.TabIndex = 115;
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
            this.DEPENDENTBTN.TabIndex = 114;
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
            this.RIDERBTN.TabIndex = 113;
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
            this.INGREDIANTBTN.TabIndex = 112;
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
            this.ITEMBTN.TabIndex = 111;
            this.ITEMBTN.Text = "ITEM";
            this.ITEMBTN.UseVisualStyleBackColor = true;
            this.ITEMBTN.Click += new System.EventHandler(this.ITEMBTN_Click);
            // 
            // ORDERBTN
            // 
            this.ORDERBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ORDERBTN.Location = new System.Drawing.Point(67, 133);
            this.ORDERBTN.Name = "ORDERBTN";
            this.ORDERBTN.Size = new System.Drawing.Size(173, 23);
            this.ORDERBTN.TabIndex = 110;
            this.ORDERBTN.Text = "ORDER";
            this.ORDERBTN.UseVisualStyleBackColor = true;
            this.ORDERBTN.Click += new System.EventHandler(this.ORDERBTN_Click);
            // 
            // CUSTOMERBTN
            // 
            this.CUSTOMERBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CUSTOMERBTN.Location = new System.Drawing.Point(67, 104);
            this.CUSTOMERBTN.Name = "CUSTOMERBTN";
            this.CUSTOMERBTN.Size = new System.Drawing.Size(173, 23);
            this.CUSTOMERBTN.TabIndex = 109;
            this.CUSTOMERBTN.Text = "CUSTOMER";
            this.CUSTOMERBTN.UseVisualStyleBackColor = true;
            this.CUSTOMERBTN.Click += new System.EventHandler(this.CUSTOMERBTN_Click);
            // 
            // HOMEBTN
            // 
            this.HOMEBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HOMEBTN.Location = new System.Drawing.Point(38, 75);
            this.HOMEBTN.Name = "HOMEBTN";
            this.HOMEBTN.Size = new System.Drawing.Size(158, 23);
            this.HOMEBTN.TabIndex = 108;
            this.HOMEBTN.Text = "HOME";
            this.HOMEBTN.UseVisualStyleBackColor = true;
            this.HOMEBTN.Click += new System.EventHandler(this.HOMEBTN_Click);
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox2.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.textBox2.Location = new System.Drawing.Point(67, 37);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 107;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox1.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.textBox1.Location = new System.Drawing.Point(67, 15);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 106;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::foodhub.Properties.Resources.LOGIN_LOGO;
            this.pictureBox1.Location = new System.Drawing.Point(17, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 44);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 105;
            this.pictureBox1.TabStop = false;
            // 
            // cmbStaffId
            // 
            this.cmbStaffId.FormattingEnabled = true;
            this.cmbStaffId.Location = new System.Drawing.Point(465, 365);
            this.cmbStaffId.Name = "cmbStaffId";
            this.cmbStaffId.Size = new System.Drawing.Size(121, 24);
            this.cmbStaffId.TabIndex = 147;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(312, 372);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 16);
            this.label12.TabIndex = 148;
            this.label12.Text = "STAFF ID";
            // 
            // cmbCustomerId
            // 
            this.cmbCustomerId.FormattingEnabled = true;
            this.cmbCustomerId.Location = new System.Drawing.Point(465, 306);
            this.cmbCustomerId.Name = "cmbCustomerId";
            this.cmbCustomerId.Size = new System.Drawing.Size(121, 24);
            this.cmbCustomerId.TabIndex = 149;
            // 
            // cmbEmployeeId
            // 
            this.cmbEmployeeId.FormattingEnabled = true;
            this.cmbEmployeeId.Location = new System.Drawing.Point(465, 335);
            this.cmbEmployeeId.Name = "cmbEmployeeId";
            this.cmbEmployeeId.Size = new System.Drawing.Size(121, 24);
            this.cmbEmployeeId.TabIndex = 150;
            // 
            // txtOrderNo
            // 
            this.txtOrderNo.Location = new System.Drawing.Point(465, 105);
            this.txtOrderNo.Name = "txtOrderNo";
            this.txtOrderNo.Size = new System.Drawing.Size(121, 22);
            this.txtOrderNo.TabIndex = 151;
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.Location = new System.Drawing.Point(465, 216);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(121, 22);
            this.dtpOrderDate.TabIndex = 152;
            // 
            // dtpOrderTime
            // 
            this.dtpOrderTime.Location = new System.Drawing.Point(465, 245);
            this.dtpOrderTime.Name = "dtpOrderTime";
            this.dtpOrderTime.Size = new System.Drawing.Size(121, 22);
            this.dtpOrderTime.TabIndex = 153;
            // 
            // dtpDispatchTime
            // 
            this.dtpDispatchTime.Location = new System.Drawing.Point(465, 277);
            this.dtpDispatchTime.Name = "dtpDispatchTime";
            this.dtpDispatchTime.Size = new System.Drawing.Size(121, 22);
            this.dtpDispatchTime.TabIndex = 154;
            // 
            // ORDER
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::foodhub.Properties.Resources.BACKGROUND;
            this.ClientSize = new System.Drawing.Size(877, 488);
            this.Controls.Add(this.dtpDispatchTime);
            this.Controls.Add(this.dtpOrderTime);
            this.Controls.Add(this.dtpOrderDate);
            this.Controls.Add(this.txtOrderNo);
            this.Controls.Add(this.cmbEmployeeId);
            this.Controls.Add(this.cmbCustomerId);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.cmbStaffId);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.dgvOrder);
            this.Controls.Add(this.DELETEBTN);
            this.Controls.Add(this.UPDATEBTN);
            this.Controls.Add(this.INSERBTN);
            this.Controls.Add(this.txtPaymentMethod);
            this.Controls.Add(this.txtOrderAmount);
            this.Controls.Add(this.txtOrderStatus);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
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
            this.Controls.Add(this.ORDERBTN);
            this.Controls.Add(this.CUSTOMERBTN);
            this.Controls.Add(this.HOMEBTN);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ORDER";
            this.Text = "ORDER";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.DataGridView dgvOrder;
        private System.Windows.Forms.Button DELETEBTN;
        private System.Windows.Forms.Button UPDATEBTN;
        private System.Windows.Forms.Button INSERBTN;
        private System.Windows.Forms.TextBox txtPaymentMethod;
        private System.Windows.Forms.TextBox txtOrderAmount;
        private System.Windows.Forms.TextBox txtOrderStatus;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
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
        private System.Windows.Forms.Button ORDERBTN;
        private System.Windows.Forms.Button CUSTOMERBTN;
        private System.Windows.Forms.Button HOMEBTN;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cmbStaffId;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbCustomerId;
        private System.Windows.Forms.ComboBox cmbEmployeeId;
        private System.Windows.Forms.TextBox txtOrderNo;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.DateTimePicker dtpOrderTime;
        private System.Windows.Forms.DateTimePicker dtpDispatchTime;
    }
}