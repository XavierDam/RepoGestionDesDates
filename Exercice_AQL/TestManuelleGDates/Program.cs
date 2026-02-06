using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDesDates

namespace TestManuelleGDates
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        public class Form1 : Form
        {
            private readonly TextBox txtDay = new TextBox();
            private readonly TextBox txtMonth = new TextBox();
            private readonly TextBox txtYear = new TextBox();
            private readonly Button btnCalc = new Button();
            private readonly Label lblResult = new Label();

            public Form1()
            {
                Text = "Test GDates";
                ClientSize = new Size(520, 220);
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;

                var lblTitle = new Label
                {
                    Text = "Tester GetDayNumberInYear(day, month, year)",
                    AutoSize = true,
                    Font = new Font(Font.FontFamily, 11, FontStyle.Bold),
                    Location = new Point(14, 14)
                };
                Controls.Add(lblTitle);

                // Labels
                Controls.Add(new Label { Text = "Jour", AutoSize = true, Location = new Point(14, 60) });
                Controls.Add(new Label { Text = "Mois", AutoSize = true, Location = new Point(170, 60) });
                Controls.Add(new Label { Text = "Année", AutoSize = true, Location = new Point(326, 60) });

                // TextBoxes
                txtDay.Location = new Point(14, 82);
                txtDay.Width = 130;
                txtDay.Text = "1";

                txtMonth.Location = new Point(170, 82);
                txtMonth.Width = 130;
                txtMonth.Text = "1";

                txtYear.Location = new Point(326, 82);
                txtYear.Width = 170;
                txtYear.Text = "2026";

                Controls.Add(txtDay);
                Controls.Add(txtMonth);
                Controls.Add(txtYear);

                // Button
                btnCalc.Text = "Calculer";
                btnCalc.Location = new Point(14, 120);
                btnCalc.Size = new Size(120, 34);
                btnCalc.Click += BtnCalc_Click;
                Controls.Add(btnCalc);

                // Result Label
                lblResult.Text = "Résultat : (aucun)";
                lblResult.AutoSize = false;
                lblResult.Location = new Point(14, 165);
                lblResult.Size = new Size(482, 40);
                lblResult.BorderStyle = BorderStyle.FixedSingle;
                lblResult.Padding = new Padding(8);
                Controls.Add(lblResult);
            }

            private void BtnCalc_Click(object sender, EventArgs e)
            {
                lblResult.Text = "Résultat : ";

                // Parse
                if (!int.TryParse(txtDay.Text, out int day) ||
                    !int.TryParse(txtMonth.Text, out int month) ||
                    !int.TryParse(txtYear.Text, out int year))
                {
                    lblResult.Text = "Résultat : Erreur — entre des entiers (jour/mois/année).";
                    return;
                }

                // Call function + show result
                try
                {
                    int result = GDates.GetDayNumberInYear(day, month, year);
                    lblResult.Text = $"Résultat : Jour de l'année = {result}";
                }
                catch (ArgumentException ex)
                {
                    lblResult.Text = $"Résultat : ArgumentException — {ex.Message}";
                }
                catch (Exception ex)
                {
                    lblResult.Text = $"Résultat : {ex.GetType().Name} — {ex.Message}";
                }
            }
        }
    }
}
