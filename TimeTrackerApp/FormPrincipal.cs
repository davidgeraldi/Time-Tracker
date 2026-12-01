using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using TimeTrackerApp.Models;
using TimeTrackerApp.Services;

namespace TimeTrackerApp
{
    public partial class FormPrincipal : Form
    {
        private readonly GerenciadorLog _gerenciadorLog;
        private readonly MonitorAtividades _monitor;
        private readonly ServicoEmail _servicoEmail;

        public FormPrincipal()
        {
            InitializeComponent();

            // Valores padrão para não precisar digitar toda vez
            txtEmailRemetente.Text = "davidtestepoo@gmail.com";
            txtSenhaApp.Text = "dmod kpiy rjsk mfdd";
            txtEmailDestinatario.Text = "davidtestepoo@gmail.com";

            _gerenciadorLog = new GerenciadorLog();
            _monitor = new MonitorAtividades(_gerenciadorLog, 1000);
            _servicoEmail = new ServicoEmail("smtp.gmail.com", 587);

            // Inscreve a interface nos eventos disparados pela thread de monitoramento
            _monitor.EstadoAtualizado += Monitor_EstadoAtualizado;
            _monitor.RelatorioAtualizado += Monitor_RelatorioAtualizado;
        }

        private void Monitor_EstadoAtualizado(string processo, string titulo, TimeSpan tempoTotal)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<string, string, TimeSpan>(Monitor_EstadoAtualizado),
                    processo, titulo, tempoTotal);
                return;
            }

            lblJanelaAtual.Text = string.Format("[{0}] {1}", processo, titulo);
            lblTempoSessao.Text = string.Format("Tempo total: {0:00}:{1:00}:{2:00}",
                (int)tempoTotal.TotalHours, tempoTotal.Minutes, tempoTotal.Seconds);
        }

        private void Monitor_RelatorioAtualizado(List<RegistroAtividade> registros)
        {
            if (IsDisposed) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<List<RegistroAtividade>>(Monitor_RelatorioAtualizado), registros);
                return;
            }

            TimeSpan tempoTotal = _monitor.ObterTempoTotalSessao();
            dgvAtividades.Rows.Clear();

            foreach (RegistroAtividade item in registros)
            {
                double percentual = tempoTotal.TotalSeconds > 0
                    ? (item.TempoTotal.TotalSeconds / tempoTotal.TotalSeconds) * 100.0
                    : 0.0;

                dgvAtividades.Rows.Add(
                    item.NomeProcesso,
                    item.UltimoTituloJanela,
                    item.TempoFormatado(),
                    string.Format("{0:F1}%", percentual),
                    item.QuantidadeAlternancias
                );
            }
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            _monitor.Iniciar();

            lblStatus.Text = "Monitorando...";
            lblStatus.ForeColor = Color.DarkGreen;
            btnIniciar.Enabled = false;
            btnParar.Enabled = true;
        }

        private async void btnParar_Click(object sender, EventArgs e)
        {
            _monitor.Parar();

            lblStatus.Text = "Parado";
            lblStatus.ForeColor = Color.DarkRed;
            btnIniciar.Enabled = true;
            btnParar.Enabled = false;

            string relatorio = _monitor.GerarTextoRelatorio();
            string caminhoArquivo = _gerenciadorLog.SalvarResumoRelatorio(relatorio);

            MessageBox.Show(
                relatorio + Environment.NewLine + "Log salvo em: " + caminhoArquivo,
                "Resumo da Sessão de Produtividade",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (chkEnviarAoParar.Checked)
            {
                await ExecutarEnvioEmailAsync();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            _monitor.Limpar();
            lblJanelaAtual.Text = "Nenhuma atividade monitorada";
            lblTempoSessao.Text = "Tempo total: 00:00:00";
        }

        private void btnSalvarLog_Click(object sender, EventArgs e)
        {
            try
            {
                string relatorio = _monitor.GerarTextoRelatorio();
                string caminho = _gerenciadorLog.SalvarResumoRelatorio(relatorio);

                MessageBox.Show(
                    "Relatório salvo com sucesso em:\n" + caminho,
                    "Log Salvo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar o log: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEnviarEmail_Click(object sender, EventArgs e)
        {
            await ExecutarEnvioEmailAsync();
        }

        private async Task ExecutarEnvioEmailAsync()
        {
            btnEnviarEmail.Enabled = false;
            string textoOriginal = btnEnviarEmail.Text;
            btnEnviarEmail.Text = "Enviando...";

            try
            {
                string relatorio = _monitor.GerarTextoRelatorio();
                string assunto = string.Format("[Time Tracker] Relatório de Produtividade - {0:dd/MM/yyyy HH:mm}", DateTime.Now);

                await _servicoEmail.EnviarRelatorioAsync(
                    txtEmailRemetente.Text,
                    txtSenhaApp.Text,
                    txtEmailDestinatario.Text,
                    assunto,
                    relatorio);

                MessageBox.Show("Relatório enviado com sucesso para " + txtEmailDestinatario.Text + "!",
                    "E-mail Enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível enviar o e-mail.\n\nDetalhes: " + ex.Message,
                    "Erro no Envio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnEnviarEmail.Text = textoOriginal;
                btnEnviarEmail.Enabled = true;
            }
        }

        private void FormPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_monitor.EmExecucao)
            {
                _monitor.Parar();
                _gerenciadorLog.SalvarResumoRelatorio(_monitor.GerarTextoRelatorio());
            }
        }
    }
}