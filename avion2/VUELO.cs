using System;
using System.Drawing;
using System.Windows.Forms;

namespace ReservasAvion
{
    public partial class Form1 : Form
    {
        private Reserva[,] asientos;
        private const int filas = 5;
        private const int columnas = 4;

        public Form1()
        {
            InitializeComponent();
            asientos = new Reserva[filas, columnas];
            InicializarAsientos();
            DibujarAsientos();
        }

        private void InicializarAsientos()
        {
            for (int i = 0; i < filas; i++)
                for (int j = 0; j < columnas; j++)
                    asientos[i, j] = new Reserva();
        }

        private void DibujarAsientos()
        {
            pictureAvion.Controls.Clear(); // Limpia los botones sobre el avión

            int ancho = 50, alto = 35;
            int offsetX = 65;  // Ajusta posición horizontal
            int offsetY = 40;  // Ajusta posición vertical
            int espacioX = 60;
            int espacioY = 45;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Button btn = new Button();
                    btn.Width = ancho;
                    btn.Height = alto;
                    btn.Left = offsetX + j * espacioX;
                    btn.Top = offsetY + i * espacioY;
                    btn.Tag = (i, j);
                    btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                    btn.Text = asientos[i, j].Ocupado ? "X" : "O";
                    btn.BackColor = asientos[i, j].Ocupado ? Color.IndianRed : Color.LightGreen;
                    btn.FlatStyle = FlatStyle.Popup;
                    btn.Click += BtnAsiento_Click;
                    pictureAvion.Controls.Add(btn);
                }
            }
        }

        private void BtnAsiento_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            var (fila, col) = ((int, int))btn.Tag;
            var asiento = asientos[fila, col];

            if (!asiento.Ocupado)
            {
                string nombre = Prompt("Ingrese su nombre para la reserva:");
                if (!string.IsNullOrWhiteSpace(nombre))
                {
                    asiento.Nombre = nombre;
                    asiento.Ocupado = true;
                }
            }
            else
            {
                DialogResult result = MessageBox.Show($"¿Cancelar la reserva de {asiento.Nombre}?", "Cancelar reserva", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    asiento.Nombre = "";
                    asiento.Ocupado = false;
                }
            }

            DibujarAsientos();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            InicializarAsientos();
            DibujarAsientos();
        }
        private string Prompt(string mensaje)
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Reserva de asiento",
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = mensaje, Width = 250 };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 240 };
            Button confirmation = new Button() { Text = "Aceptar", Left = 180, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;
            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }

        
    }
}
