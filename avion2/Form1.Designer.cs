namespace ReservasAvion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.PictureBox pictureAvion;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.pictureAvion = new System.Windows.Forms.PictureBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureAvion)).BeginInit();
            this.SuspendLayout();
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnReiniciar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.Location = new System.Drawing.Point(195, 332);
            this.btnReiniciar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(135, 26);
            this.btnReiniciar.TabIndex = 1;
            this.btnReiniciar.Text = "Reiniciar Reservas";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // pictureAvion
            // 
            this.pictureAvion.Image = global::avion2.Properties.Resources.avion;
            this.pictureAvion.Location = new System.Drawing.Point(75, 58);
            this.pictureAvion.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureAvion.Name = "pictureAvion";
            this.pictureAvion.Size = new System.Drawing.Size(375, 260);
            this.pictureAvion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureAvion.TabIndex = 0;
            this.pictureAvion.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(75, 13);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(375, 26);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Reservas de Vuelo -ChimboAir";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(525, 377);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.pictureAvion);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Reservas de Avión";
            ((System.ComponentModel.ISupportInitialize)(this.pictureAvion)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
