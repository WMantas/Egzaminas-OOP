using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Egzamins_OOP_C_
{
    public partial class Form1 : Form
    {
        private readonly PasswordGenerator _slaptazodiuGen = new PasswordGenerator();
        private readonly BruteForceEngine _variklis = new BruteForceEngine();
        private CancellationTokenSource _cts;

        private string _tikslinisSlaptazodis = "";
        private string _tikslinisHash = "";

        public Form1()
        {
            InitializeComponent();
        }

        // 1. Įvykis paspaudus mygtuką btnGen
        public void btnGen_Click(object sender, EventArgs e)
        {
            _tikslinisSlaptazodis = _slaptazodiuGen.GenerateRandomPassword();
            _tikslinisHash = PasswordHasher.HashPassword(_tikslinisSlaptazodis);

            // NAUJA: Įrašome sugeneruotą slaptažodį į naująjį atskirą laukelį
            txtSlap.Text = _tikslinisSlaptazodis;

            // Didįjį logų langą išvalome ir jame paliekame tik techninę informaciją (hash)
            txtLog.Clear();
            txtLog.AppendText($"[SISTEMA] Taikinys sukurtas.{Environment.NewLine}");
            txtLog.AppendText($"[SISTEMA] SHA-256 Hash: {_tikslinisHash}{Environment.NewLine}");
            txtLog.AppendText($"--------------------------------------------------{Environment.NewLine}");

            // Atstatome pradinius užrašus
            lblRez.Text = "Laukiama starto...";
            progJuosta.Value = 0;
        }

        // 2. Įvykis paspaudus mygtuką btnStart
        public async void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_tikslinisHash))
            {
                MessageBox.Show("Pirmiausia sugeneruokite taikinį!");
                return;
            }

            _cts = new CancellationTokenSource();

            // Išvalome logą ir paruošiame gražų formatą
            txtLog.Clear();
            txtLog.AppendText($"= BRUTE-FORCE PAIEŠKA PRADĖTA ={Environment.NewLine}{Environment.NewLine}");
            txtLog.AppendText($"Paleidžiama viena gija...{Environment.NewLine}");

            progJuosta.Style = ProgressBarStyle.Marquee;
            lblLaikas.Text = "Skaičiuojama..."; // Pranešame, kad procesas vyksta

            // --- VIENOS GIJOS TESTAS ---
            TimeSpan vienosGijosLaikas = TimeSpan.Zero;
            string vienosGijosRez = await Task.Run(() =>
                _variklis.RunSingleThread(_tikslinisHash, _cts.Token, out vienosGijosLaikas)
            );

            txtLog.AppendText($" -> Viena gija baigė užduotį.{Environment.NewLine}");
            txtLog.AppendText($" -> Trukmė: {vienosGijosLaikas.TotalMilliseconds:F2} ms{Environment.NewLine}{Environment.NewLine}");

            // --- DAUGIAGIJIS TESTAS ---
            if (!_cts.Token.IsCancellationRequested)
            {
                txtLog.AppendText($" Paleidžiama daugiagijė paieška...{Environment.NewLine}");

                var keliuGijuRez = await _variklis.RunMultiThreadAsync(_tikslinisHash, _cts);

                txtLog.AppendText($" -> Kelios gijos baigė užduotį.{Environment.NewLine}");
                txtLog.AppendText($" -> Trukmė: {keliuGijuRez.elapsed.TotalMilliseconds:F2} ms{Environment.NewLine}{Environment.NewLine}");

                // Gražiai išvedame galutinį rezultatą į rezultatų etiketę
                lblRez.Text = $"Rastas slaptažodis: {keliuGijuRez.password}";

                // Paspartėjimo skaičiavimas
                double paspartejimas = vienosGijosLaikas.TotalMilliseconds / keliuGijuRez.elapsed.TotalMilliseconds;

                txtLog.AppendText($"= REZULTATAI ={Environment.NewLine}");
                txtLog.AppendText($"Daugiagijis režimas buvo {paspartejimas:F1}x kartų greitesnis!{Environment.NewLine}");

                // NAUJA: Užrašome laikus tiesiai po užrašu „Praėjęs laikas“
                lblLaikas.Text = $"1 gija: {vienosGijosLaikas.TotalMilliseconds:F0} ms | Kelios gijos: {keliuGijuRez.elapsed.TotalMilliseconds:F0} ms";
            }

            progJuosta.Style = ProgressBarStyle.Blocks;
            progJuosta.Value = 100;
        }

        // 3. Įvykis paspaudus mygtuką btnStop
        public void btnStop_Click(object sender, EventArgs e)
        {
            if (_cts != null)
            {
                _cts.Cancel();
                txtLog.AppendText($"[STOP] Vartotojas sustabdė paiešką!{Environment.NewLine}");
                lblRez.Text = "Sustabdyta.";
                progJuosta.Style = ProgressBarStyle.Blocks;
                progJuosta.Value = 0;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSlap_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
