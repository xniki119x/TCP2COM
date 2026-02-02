namespace TCP2COM
{
    partial class TCP2COMForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TCP2COMForm));
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            tb_tcp_port = new TextBox();
            tb_tcp_address = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            cb_com_port = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            groupBox5 = new GroupBox();
            pb_com_status = new PictureBox();
            pb_tcp_status = new PictureBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_com_status).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pb_tcp_status).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(167, 100);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "TCP CLIENT";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tb_tcp_port);
            groupBox2.Controls.Add(tb_tcp_address);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(6, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(150, 74);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // tb_tcp_port
            // 
            tb_tcp_port.Location = new Point(71, 44);
            tb_tcp_port.Name = "tb_tcp_port";
            tb_tcp_port.Size = new Size(73, 23);
            tb_tcp_port.TabIndex = 3;
            tb_tcp_port.Text = "877";
            tb_tcp_port.TextChanged += tb_tcp_address_TextChanged;
            // 
            // tb_tcp_address
            // 
            tb_tcp_address.Location = new Point(71, 14);
            tb_tcp_address.Name = "tb_tcp_address";
            tb_tcp_address.Size = new Size(73, 23);
            tb_tcp_address.TabIndex = 2;
            tb_tcp_address.Text = "192.168.1.79";
            tb_tcp_address.TextChanged += tb_tcp_address_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 47);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 1;
            label2.Text = "PORT:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 17);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "ADDRESS:";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(groupBox4);
            groupBox3.Location = new Point(12, 125);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(167, 100);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "COM PORT";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(cb_com_port);
            groupBox4.Controls.Add(label4);
            groupBox4.Controls.Add(label3);
            groupBox4.Location = new Point(6, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(150, 74);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            // 
            // cb_com_port
            // 
            cb_com_port.FormattingEnabled = true;
            cb_com_port.Location = new Point(75, 14);
            cb_com_port.Name = "cb_com_port";
            cb_com_port.Size = new Size(69, 23);
            cb_com_port.TabIndex = 4;
            cb_com_port.TextChanged += cb_com_port_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 47);
            label4.Name = "label4";
            label4.Size = new Size(100, 15);
            label4.TabIndex = 1;
            label4.Text = "BAUDRATE: 19200";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 17);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 0;
            label3.Text = "PORT:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 19);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 2;
            label5.Text = "TCP Статус:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 41);
            label6.Name = "label6";
            label6.Size = new Size(77, 15);
            label6.TabIndex = 3;
            label6.Text = "COM Статус:";
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.White;
            groupBox5.Controls.Add(pb_com_status);
            groupBox5.Controls.Add(pb_tcp_status);
            groupBox5.Controls.Add(label5);
            groupBox5.Controls.Add(label6);
            groupBox5.Location = new Point(12, 231);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(167, 75);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "Статус";
            // 
            // pb_com_status
            // 
            pb_com_status.Image = Properties.Resources.image_refresh;
            pb_com_status.Location = new Point(95, 40);
            pb_com_status.Name = "pb_com_status";
            pb_com_status.Size = new Size(16, 16);
            pb_com_status.TabIndex = 5;
            pb_com_status.TabStop = false;
            // 
            // pb_tcp_status
            // 
            pb_tcp_status.Image = Properties.Resources.image_refresh;
            pb_tcp_status.InitialImage = null;
            pb_tcp_status.Location = new Point(95, 19);
            pb_tcp_status.Name = "pb_tcp_status";
            pb_tcp_status.Size = new Size(16, 16);
            pb_tcp_status.TabIndex = 4;
            pb_tcp_status.TabStop = false;
            // 
            // TCP2COMForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(192, 318);
            Controls.Add(groupBox5);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TCP2COMForm";
            Text = "TCP2COM";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb_com_status).EndInit();
            ((System.ComponentModel.ISupportInitialize)pb_tcp_status).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private TextBox tb_tcp_port;
        private TextBox tb_tcp_address;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Label label4;
        private Label label3;
        private Label label5;
        private Label label6;
        private GroupBox groupBox5;
        private PictureBox pb_com_status;
        private PictureBox pb_tcp_status;
        private ComboBox cb_com_port;
    }
}
