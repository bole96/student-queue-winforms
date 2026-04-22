namespace Fakultet
{
    partial class frmSkola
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnUnos = new System.Windows.Forms.Button();
            this.btnIzbaci = new System.Windows.Forms.Button();
            this.btnIzbaciSve = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnZatvori = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(13, 13);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(646, 303);
            this.listBox1.TabIndex = 0;
            // 
            // btnUnos
            // 
            this.btnUnos.Location = new System.Drawing.Point(13, 340);
            this.btnUnos.Name = "btnUnos";
            this.btnUnos.Size = new System.Drawing.Size(97, 23);
            this.btnUnos.TabIndex = 1;
            this.btnUnos.Text = "Unos studenta";
            this.btnUnos.UseVisualStyleBackColor = true;
            this.btnUnos.Click += new System.EventHandler(this.btnUnos_Click);
            // 
            // btnIzbaci
            // 
            this.btnIzbaci.Location = new System.Drawing.Point(150, 340);
            this.btnIzbaci.Name = "btnIzbaci";
            this.btnIzbaci.Size = new System.Drawing.Size(97, 23);
            this.btnIzbaci.TabIndex = 1;
            this.btnIzbaci.Text = "Izbaci studenta";
            this.btnIzbaci.UseVisualStyleBackColor = true;
            this.btnIzbaci.Click += new System.EventHandler(this.btnIzbaci_Click);
            // 
            // btnIzbaciSve
            // 
            this.btnIzbaciSve.Location = new System.Drawing.Point(287, 340);
            this.btnIzbaciSve.Name = "btnIzbaciSve";
            this.btnIzbaciSve.Size = new System.Drawing.Size(97, 23);
            this.btnIzbaciSve.TabIndex = 1;
            this.btnIzbaciSve.Text = "Izbaci sve";
            this.btnIzbaciSve.UseVisualStyleBackColor = true;
            this.btnIzbaciSve.Click += new System.EventHandler(this.btnIzbaciSve_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(426, 340);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(97, 23);
            this.btnExport.TabIndex = 1;
            this.btnExport.Text = "Export u txt";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnZatvori
            // 
            this.btnZatvori.Location = new System.Drawing.Point(562, 340);
            this.btnZatvori.Name = "btnZatvori";
            this.btnZatvori.Size = new System.Drawing.Size(97, 23);
            this.btnZatvori.TabIndex = 1;
            this.btnZatvori.Text = "Zatvori";
            this.btnZatvori.UseVisualStyleBackColor = true;
            this.btnZatvori.Click += new System.EventHandler(this.btnZatvori_Click);
            // 
            // frmSkola
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(671, 396);
            this.Controls.Add(this.btnZatvori);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnIzbaciSve);
            this.Controls.Add(this.btnIzbaci);
            this.Controls.Add(this.btnUnos);
            this.Controls.Add(this.listBox1);
            this.Name = "frmSkola";
            this.Text = "Skola";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnUnos;
        private System.Windows.Forms.Button btnIzbaci;
        private System.Windows.Forms.Button btnIzbaciSve;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnZatvori;
    }
}

