using System.Text.Json;

namespace Fiap.Aula02
{
    public partial class Form1 : Form
    {
        List<Aluno> listaAlunos = new List<Aluno>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Aluno aluno = new Aluno();
            aluno.id = int.Parse(txtCodigo.Text);
            aluno.nome = txtNome.Text;
            aluno.RM = txtRM.Text;

            listaAlunos.Add(aluno);

            txtCodigo.Text = string.Empty;
            txtNome.Text = "";
            txtRM.Text = "";
            txtEstado.Text = "";
            txtUF.Text = "";
            txtBairro.Text = "";

            MessageBox.Show("Aluno cadastrado", "FIAP");
            dgvAlunos.DataSource = null;
            dgvAlunos.DataSource = listaAlunos;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }


        private async void btnBuscarCep_Click_1(object sender, EventArgs e)
        {
            string url = $"https://viacep.com.br/ws/{txtCep.Text}/json/";
            HttpClient client = new HttpClient();
            var json = await client.GetStringAsync(url);

            AlunoEndereco alunoEnd = new AlunoEndereco();

            alunoEnd = JsonSerializer.Deserialize<AlunoEndereco>(json);


            txtEstado.Text = alunoEnd.EstadoAluno;
            txtUF.Text = alunoEnd.UFAluno;
            txtBairro.Text = alunoEnd.BairroAluno;
        }

        private void txtUF_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
