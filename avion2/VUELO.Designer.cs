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
            this.btnReiniciar.Location = new System.Drawing.Point(260, 409);
            this.btnReiniciar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(180, 32);
            this.btnReiniciar.TabIndex = 1;
            this.btnReiniciar.Text = "Reiniciar Reservas";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // pictureAvion
            // 
            this.pictureAvion.Image = global::avion2.Properties.Resources.avion;
            this.pictureAvion.Location = new System.Drawing.Point(100, 71);
            this.pictureAvion.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureAvion.Name = "pictureAvion";
            this.pictureAvion.Size = new System.Drawing.Size(500, 320);
            this.pictureAvion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureAvion.TabIndex = 0;
            this.pictureAvion.TabStop = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(100, 16);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(500, 32);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Reservas de Vuelo -ChimboAir";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(700, 464);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.pictureAvion);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Reservas de Avión";
          
            ((System.ComponentModel.ISupportInitialize)(this.pictureAvion)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
