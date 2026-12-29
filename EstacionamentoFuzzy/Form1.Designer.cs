namespace EstacionamentoFuzzy
{
    partial class Form1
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtX = new System.Windows.Forms.TextBox();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtPhi = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelCarro = new System.Windows.Forms.Panel();
            this.carro = new System.Windows.Forms.Panel();
            this.panelVaga = new System.Windows.Forms.Panel();
            this.lblQtdTheta = new System.Windows.Forms.Label();
            this.panelCarro.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(238, 27);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Iniciar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtX
            // 
            this.txtX.Location = new System.Drawing.Point(12, 29);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(70, 20);
            this.txtX.TabIndex = 1;
            this.txtX.Text = "0";
            // 
            // txtY
            // 
            this.txtY.Location = new System.Drawing.Point(86, 29);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(70, 20);
            this.txtY.TabIndex = 2;
            this.txtY.Text = "20";
            // 
            // txtPhi
            // 
            this.txtPhi.Location = new System.Drawing.Point(160, 29);
            this.txtPhi.Name = "txtPhi";
            this.txtPhi.Size = new System.Drawing.Size(70, 20);
            this.txtPhi.TabIndex = 3;
            this.txtPhi.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "X";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(86, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Y";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(157, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(22, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Phi";
            // 
            // panelCarro
            // 
            this.panelCarro.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCarro.BackColor = System.Drawing.Color.Transparent;
            this.panelCarro.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelCarro.Controls.Add(this.carro);
            this.panelCarro.Controls.Add(this.panelVaga);
            this.panelCarro.Location = new System.Drawing.Point(12, 57);
            this.panelCarro.Name = "panelCarro";
            this.panelCarro.Size = new System.Drawing.Size(450, 450);
            this.panelCarro.TabIndex = 7;
            // 
            // carro
            // 
            this.carro.BackColor = System.Drawing.Color.DodgerBlue;
            this.carro.Location = new System.Drawing.Point(224, 208);
            this.carro.Name = "carro";
            this.carro.Size = new System.Drawing.Size(14, 14);
            this.carro.TabIndex = 0;
            // 
            // panelVaga
            // 
            this.panelVaga.BackColor = System.Drawing.Color.Khaki;
            this.panelVaga.Location = new System.Drawing.Point(203, 0);
            this.panelVaga.Name = "panelVaga";
            this.panelVaga.Size = new System.Drawing.Size(40, 19);
            this.panelVaga.TabIndex = 1;
            // 
            // lblQtdTheta
            // 
            this.lblQtdTheta.AutoSize = true;
            this.lblQtdTheta.Location = new System.Drawing.Point(290, 29);
            this.lblQtdTheta.Name = "lblQtdTheta";
            this.lblQtdTheta.Size = new System.Drawing.Size(0, 13);
            this.lblQtdTheta.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(475, 517);
            this.Controls.Add(this.lblQtdTheta);
            this.Controls.Add(this.panelCarro);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPhi);
            this.Controls.Add(this.txtY);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.button1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inteligência Computacional";
            this.panelCarro.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtPhi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelCarro;
        private System.Windows.Forms.Panel carro;
        private System.Windows.Forms.Label lblQtdTheta;
        private System.Windows.Forms.Panel panelVaga;
    }
}

