namespace Egzamins_OOP_C_
{
    partial class Form1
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
            btnGen = new Button();
            btnStart = new Button();
            btnStop = new Button();
            txtLog = new TextBox();
            progJuosta = new ProgressBar();
            lblLaikas = new Label();
            lblRez = new Label();
            txtSlap = new TextBox();
            SuspendLayout();
            // 
            // btnGen
            // 
            btnGen.Location = new Point(43, 158);
            btnGen.Name = "btnGen";
            btnGen.Size = new Size(132, 23);
            btnGen.TabIndex = 0;
            btnGen.Text = "Generuoti slaptazodi";
            btnGen.UseVisualStyleBackColor = true;
            btnGen.Click += btnGen_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(43, 204);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 1;
            btnStart.Text = "Pradeti";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(44, 233);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 2;
            btnStop.Text = "Stabdyti";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(146, 204);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(631, 23);
            txtLog.TabIndex = 3;
            txtLog.TextChanged += textBox1_TextChanged;
            // 
            // progJuosta
            // 
            progJuosta.Location = new Point(146, 233);
            progJuosta.Name = "progJuosta";
            progJuosta.Size = new Size(100, 23);
            progJuosta.TabIndex = 4;
            // 
            // lblLaikas
            // 
            lblLaikas.AutoSize = true;
            lblLaikas.Location = new Point(43, 293);
            lblLaikas.Name = "lblLaikas";
            lblLaikas.Size = new Size(76, 15);
            lblLaikas.TabIndex = 5;
            lblLaikas.Text = "Praejas laikas";
            // 
            // lblRez
            // 
            lblRez.AutoSize = true;
            lblRez.Location = new Point(43, 321);
            lblRez.Name = "lblRez";
            lblRez.Size = new Size(60, 15);
            lblRez.TabIndex = 6;
            lblRez.Text = "Rezultatas";
            // 
            // txtSlap
            // 
            txtSlap.Location = new Point(200, 159);
            txtSlap.Name = "txtSlap";
            txtSlap.Size = new Size(100, 23);
            txtSlap.TabIndex = 7;
            txtSlap.TextChanged += txtSlap_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSlap);
            Controls.Add(lblRez);
            Controls.Add(lblLaikas);
            Controls.Add(progJuosta);
            Controls.Add(txtLog);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(btnGen);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGen;
        private Button btnStart;
        private Button btnStop;
        private TextBox txtLog;
        private ProgressBar progJuosta;
        private Label lblLaikas;
        private Label lblRez;
        private TextBox txtSlap;
    }
}
