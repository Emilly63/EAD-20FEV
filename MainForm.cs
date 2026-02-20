using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CadastroAlunosWinForms
{
    public partial class MainForm : Form
    {
        private TextBox txtNome, txtMatricula, txtEmail;
        private ComboBox cmbTurma;
        private MaskedTextBox mskNascimento;
        private Button btnSalvar, btnLimpar, btnSair;

        // Ajuste sua senha aqui
        private string connectionString = "Server=localhost;Database=escola;Uid=root;Pwd=;";

        public MainForm()
        {
            // Chamamos apenas a nossa função manual
            InitializeComponentsManual(); 
        }

        private void InitializeComponentsManual()
        {
            this.SuspendLayout();

            // Configurações da Janela
            this.Text = "Cadastro de Alunos - MySQL";
            this.Size = new Size(420, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Título
            Label lblTitulo = new Label() { 
                Text = "CADASTRO DE ALUNOS", 
                Left = 20, Top = 20, Width = 360, 
                Font = new Font("Segoe UI", 14, FontStyle.Bold), 
                TextAlign = ContentAlignment.MiddleCenter 
            };

            // Campos
            Label lblNome = new Label() { Text = "Nome Completo:", Left = 20, Top = 70, AutoSize = true };
            txtNome = new TextBox() { Left = 20, Top = 90, Width = 360 };

            Label lblMat = new Label() { Text = "Matrícula:", Left = 20, Top = 130, AutoSize = true };
            txtMatricula = new TextBox() { Left = 20, Top = 150, Width = 170 };

            Label lblTurma = new Label() { Text = "Turma:", Left = 210, Top = 130, AutoSize = true };
            cmbTurma = new ComboBox() { Left = 210, Top = 150, Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTurma.Items.AddRange(new string[] { "1DS", "2DS", "3DS" });

            Label lblNasc = new Label() { Text = "Data de Nascimento:", Left = 20, Top = 190, AutoSize = true };
            mskNascimento = new MaskedTextBox() { Left = 20, Top = 210, Width = 170, Mask = "00/00/0000" };

            Label lblEmail = new Label() { Text = "E-mail:", Left = 20, Top = 250, AutoSize = true };
            txtEmail = new TextBox() { Left = 20, Top = 270, Width = 360 };

            // Botões
            btnSalvar = new Button() { Text = "Salvar no MySQL", Left = 20, Top = 340, Width = 360, Height = 40, BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
            btnSalvar.Click += btnSalvar_Click;

            btnLimpar = new Button() { Text = "Limpar", Left = 20, Top = 400, Width = 175, Height = 35 };
            btnLimpar.Click += btnLimpar_Click;

            btnSair = new Button() { Text = "Sair", Left = 205, Top = 400, Width = 175, Height = 35 };
            btnSair.Click += btnSair_Click;

            // Adicionando controles
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblNome); this.Controls.Add(txtNome);
            this.Controls.Add(lblMat); this.Controls.Add(txtMatricula);
            this.Controls.Add(lblTurma); this.Controls.Add(cmbTurma);
            this.Controls.Add(lblNasc); this.Controls.Add(mskNascimento);
            this.Controls.Add(lblEmail); this.Controls.Add(txtEmail);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(btnLimpar);
            this.Controls.Add(btnSair);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { MessageBox.Show("Preencha o nome!"); return; }
            
            try {
                using (MySqlConnection conn = new MySqlConnection(connectionString)) {
                    conn.Open();
                    string sql = "INSERT INTO alunos (nome, matricula, turma, nascimento, email) VALUES (@nome, @mat, @turma, @nasc, @email)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@mat", txtMatricula.Text);
                    cmd.Parameters.AddWithValue("@turma", cmbTurma.Text);
                    
                    DateTime dt;
                    if (DateTime.TryParse(mskNascimento.Text, out dt))
                        cmd.Parameters.AddWithValue("@nasc", dt.ToString("yyyy-MM-dd"));
                    else
                        { MessageBox.Show("Data inválida!"); return; }

                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Salvo!");
                }
            } catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Clear(); txtMatricula.Clear(); txtEmail.Clear();
            mskNascimento.Clear(); cmbTurma.SelectedIndex = -1;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}