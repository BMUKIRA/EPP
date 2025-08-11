namespace KY3688H_DEMO
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.b_openport = new System.Windows.Forms.Button();
            this.t_com = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.b_closeport = new System.Windows.Forms.Button();
            this.t_status = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.b_loadkeys = new System.Windows.Forms.Button();
            this.b_getpin = new System.Windows.Forms.Button();
            this.t_pinblock = new System.Windows.Forms.TextBox();
            this.b_getdata = new System.Windows.Forms.Button();
            this.t_data = new System.Windows.Forms.TextBox();
            this.b_loadkeys3 = new System.Windows.Forms.Button();
            this.b_loadkeys2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // b_openport
            // 
            this.b_openport.Location = new System.Drawing.Point(166, 38);
            this.b_openport.Margin = new System.Windows.Forms.Padding(4);
            this.b_openport.Name = "b_openport";
            this.b_openport.Size = new System.Drawing.Size(112, 34);
            this.b_openport.TabIndex = 0;
            this.b_openport.Text = "OpenPort";
            this.b_openport.UseVisualStyleBackColor = true;
            this.b_openport.Click += new System.EventHandler(this.b_openport_Click);
            // 
            // t_com
            // 
            this.t_com.Location = new System.Drawing.Point(102, 40);
            this.t_com.Margin = new System.Windows.Forms.Padding(4);
            this.t_com.Name = "t_com";
            this.t_com.Size = new System.Drawing.Size(48, 28);
            this.t_com.TabIndex = 1;
            this.t_com.Text = "1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 45);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "COM:";
            // 
            // b_closeport
            // 
            this.b_closeport.Location = new System.Drawing.Point(366, 38);
            this.b_closeport.Margin = new System.Windows.Forms.Padding(4);
            this.b_closeport.Name = "b_closeport";
            this.b_closeport.Size = new System.Drawing.Size(112, 34);
            this.b_closeport.TabIndex = 0;
            this.b_closeport.Text = "ClosePort";
            this.b_closeport.UseVisualStyleBackColor = true;
            this.b_closeport.Click += new System.EventHandler(this.b_closeport_Click);
            // 
            // t_status
            // 
            this.t_status.Location = new System.Drawing.Point(98, 426);
            this.t_status.Margin = new System.Windows.Forms.Padding(4);
            this.t_status.Name = "t_status";
            this.t_status.Size = new System.Drawing.Size(498, 28);
            this.t_status.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 430);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Status:";
            // 
            // b_loadkeys
            // 
            this.b_loadkeys.Location = new System.Drawing.Point(366, 88);
            this.b_loadkeys.Margin = new System.Windows.Forms.Padding(4);
            this.b_loadkeys.Name = "b_loadkeys";
            this.b_loadkeys.Size = new System.Drawing.Size(112, 34);
            this.b_loadkeys.TabIndex = 0;
            this.b_loadkeys.Text = "LoadKeys";
            this.b_loadkeys.UseVisualStyleBackColor = true;
            this.b_loadkeys.Click += new System.EventHandler(this.b_loadkeys_Click);
            // 
            // b_getpin
            // 
            this.b_getpin.Location = new System.Drawing.Point(366, 144);
            this.b_getpin.Margin = new System.Windows.Forms.Padding(4);
            this.b_getpin.Name = "b_getpin";
            this.b_getpin.Size = new System.Drawing.Size(112, 34);
            this.b_getpin.TabIndex = 5;
            this.b_getpin.Text = "GetPIN";
            this.b_getpin.UseVisualStyleBackColor = true;
            this.b_getpin.Click += new System.EventHandler(this.b_getpin_Click);
            // 
            // t_pinblock
            // 
            this.t_pinblock.Location = new System.Drawing.Point(24, 144);
            this.t_pinblock.Margin = new System.Windows.Forms.Padding(4);
            this.t_pinblock.Name = "t_pinblock";
            this.t_pinblock.Size = new System.Drawing.Size(331, 28);
            this.t_pinblock.TabIndex = 6;
            // 
            // b_getdata
            // 
            this.b_getdata.Location = new System.Drawing.Point(366, 250);
            this.b_getdata.Margin = new System.Windows.Forms.Padding(4);
            this.b_getdata.Name = "b_getdata";
            this.b_getdata.Size = new System.Drawing.Size(112, 34);
            this.b_getdata.TabIndex = 7;
            this.b_getdata.Text = "GetData";
            this.b_getdata.UseVisualStyleBackColor = true;
            this.b_getdata.Click += new System.EventHandler(this.b_getdata_Click);
            // 
            // t_data
            // 
            this.t_data.Location = new System.Drawing.Point(24, 198);
            this.t_data.Margin = new System.Windows.Forms.Padding(4);
            this.t_data.Multiline = true;
            this.t_data.Name = "t_data";
            this.t_data.Size = new System.Drawing.Size(331, 200);
            this.t_data.TabIndex = 8;
            // 
            // b_loadkeys3
            // 
            this.b_loadkeys3.Location = new System.Drawing.Point(166, 88);
            this.b_loadkeys3.Margin = new System.Windows.Forms.Padding(4);
            this.b_loadkeys3.Name = "b_loadkeys3";
            this.b_loadkeys3.Size = new System.Drawing.Size(112, 34);
            this.b_loadkeys3.TabIndex = 0;
            this.b_loadkeys3.Text = "LoadKeys#3";
            this.b_loadkeys3.UseVisualStyleBackColor = true;
            this.b_loadkeys3.Click += new System.EventHandler(this.b_loadkeys3_Click);
            // 
            // b_loadkeys2
            // 
            this.b_loadkeys2.Location = new System.Drawing.Point(24, 88);
            this.b_loadkeys2.Margin = new System.Windows.Forms.Padding(4);
            this.b_loadkeys2.Name = "b_loadkeys2";
            this.b_loadkeys2.Size = new System.Drawing.Size(112, 34);
            this.b_loadkeys2.TabIndex = 0;
            this.b_loadkeys2.Text = "LoadKeys#2";
            this.b_loadkeys2.UseVisualStyleBackColor = true;
            this.b_loadkeys2.Click += new System.EventHandler(this.b_loadkeys2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(628, 477);
            this.Controls.Add(this.t_data);
            this.Controls.Add(this.b_getdata);
            this.Controls.Add(this.t_pinblock);
            this.Controls.Add(this.b_getpin);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.t_status);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.t_com);
            this.Controls.Add(this.b_loadkeys2);
            this.Controls.Add(this.b_loadkeys3);
            this.Controls.Add(this.b_loadkeys);
            this.Controls.Add(this.b_closeport);
            this.Controls.Add(this.b_openport);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form KY3688H EPP DEMO V1.0";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        
        private System.Windows.Forms.Button b_openport;
        private System.Windows.Forms.TextBox t_com;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button b_closeport;
        private System.Windows.Forms.TextBox t_status;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button b_loadkeys;
        private System.Windows.Forms.Button b_getpin;
        private System.Windows.Forms.TextBox t_pinblock;
        private System.Windows.Forms.Button b_getdata;
        private System.Windows.Forms.TextBox t_data;
        private System.Windows.Forms.Button b_loadkeys3;
        private System.Windows.Forms.Button b_loadkeys2;
    }
}

