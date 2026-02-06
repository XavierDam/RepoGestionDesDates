namespace TestManuelleGDates
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelJour = new System.Windows.Forms.Label();
            this.labelMois = new System.Windows.Forms.Label();
            this.labelAnnee = new System.Windows.Forms.Label();
            this.txtDay = new System.Windows.Forms.TextBox();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelJour
            // 
            this.labelJour.AutoSize = true;
            this.labelJour.Location = new System.Drawing.Point(20, 20);
            this.labelJour.Name = "labelJour";
            this.labelJour.Size = new System.Drawing.Size(32, 20);
            this.labelJour.TabIndex = 0;
            this.labelJour.Text = "Jour";
            // 
            // labelMois
            // 
            this.labelMois.AutoSize = true;
            this.labelMois.Location = new System.Drawing.Point(160, 20);
            this.labelMois.Name = "labelMois";
            this.labelMois.Size = new System.Drawing.Size(37, 20);
            this.labelMois.TabIndex = 1;
            this.labelMois.Text = "Mois";
            // 
            // labelAnnee
            // 
            this.labelAnnee.AutoSize = true;
            this.labelAnnee.Location = new System.Drawing.Point(300, 20);
            this.labelAnnee.Name = "labelAnnee";
            this.labelAnnee.Size = new System.Drawing.Size(51, 20);
            this.labelAnnee.TabIndex = 2;
            this.labelAnnee.Text = "Année";
            // 
            // txtDay
            // 
            this.txtDay.Location = new System.Drawing.Point(20, 43);
            this.txtDay.Name = "txtDay";
            this.txtDay.Size = new System.Drawing.Size(120, 27);
            this.txtDay.TabIndex = 3;
            // 
            // txtMonth
            // 
            this.txtMonth.Location = new System.Drawing.Point(160, 43);
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.Size = new System.Drawing.Size(120, 27);
            this.txtMonth.TabIndex = 4;
            // 
            // txtYear
            // 
            this.txtYear.Location = new System.Drawing.Point(300, 43);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(120, 27);
            this.txtYear.TabIndex = 5;
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(20, 90);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(120, 40);
            this.btnCalc.TabIndex = 6;
            this.btnCalc.Text = "Calculer";
            this.btnCalc.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(20, 150);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(400, 60);
            this.lblResult.TabIndex = 7;
            this.lblResult.Text = "Résultat : (aucun)";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(450, 230);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.txtMonth);
            this.Controls.Add(this.txtDay);
            this.Controls.Add(this.labelAnnee);
            this.Controls.Add(this.labelMois);
            this.Controls.Add(this.labelJour);
            this.Name = "Form1";
            this.Text = "Test GDates";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelJour;
        private System.Windows.Forms.Label labelMois;
        private System.Windows.Forms.Label labelAnnee;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Label lblResult;
    }
}

