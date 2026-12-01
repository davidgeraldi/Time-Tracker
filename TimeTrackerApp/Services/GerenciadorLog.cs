using System;
using System.IO;
using System.Text;

namespace TimeTrackerApp.Services
{
    /// <summary>
    /// Responsável por criar e gravar arquivos de log e relatórios de sessão em disco.
    /// </summary>
    public class GerenciadorLog
    {
        private readonly string _pastaLogs;
        private readonly object _lockArquivo = new object();

        public string CaminhoLogSessaoAtual { get; private set; }

        public GerenciadorLog()
        {
            _pastaLogs = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(_pastaLogs))
            {
                Directory.CreateDirectory(_pastaLogs);
            }
        }

        /// <summary>
        /// Inicia um novo arquivo de log cronológico para a sessão atual.
        /// </summary>
        public string IniciarNovoLogSessao()
        {
            string nomeArquivo = string.Format("log_sessao_{0:yyyyMMdd_HHmmss}.txt", DateTime.Now);
            CaminhoLogSessaoAtual = Path.Combine(_pastaLogs, nomeArquivo);

            RegistrarLinha(string.Format("=== INÍCIO DO MONITORAMENTO: {0:dd/MM/yyyy HH:mm:ss} ===", DateTime.Now));
            return CaminhoLogSessaoAtual;
        }

        /// <summary>
        /// Registra uma mudança de janela com marcação de data e hora.
        /// </summary>
        public void RegistrarTrocaJanela(string nomeProcesso, string tituloJanela)
        {
            if (string.IsNullOrEmpty(CaminhoLogSessaoAtual))
            {
                IniciarNovoLogSessao();
            }

            string linha = string.Format("[{0:HH:mm:ss}] Foco alterado -> Aplicação: {1} | Janela: {2}",
                DateTime.Now, nomeProcesso, tituloJanela);

            RegistrarLinha(linha);
        }

        /// <summary>
        /// Grava o resumo consolidado da sessão em um arquivo .txt.
        /// </summary>
        public string SalvarResumoRelatorio(string conteudoRelatorio)
        {
            string nomeArquivo = string.Format("resumo_produtividade_{0:yyyyMMdd_HHmmss}.txt", DateTime.Now);
            string caminhoCompleto = Path.Combine(_pastaLogs, nomeArquivo);

            lock (_lockArquivo)
            {
                File.WriteAllText(caminhoCompleto, conteudoRelatorio, Encoding.UTF8);

                // Também anexa o resumo ao final do log cronológico da sessão, se houver
                if (!string.IsNullOrEmpty(CaminhoLogSessaoAtual) && File.Exists(CaminhoLogSessaoAtual))
                {
                    File.AppendAllText(CaminhoLogSessaoAtual,
                        Environment.NewLine + conteudoRelatorio + Environment.NewLine,
                        Encoding.UTF8);
                }
            }

            return caminhoCompleto;
        }

        private void RegistrarLinha(string texto)
        {
            lock (_lockArquivo)
            {
                File.AppendAllText(CaminhoLogSessaoAtual, texto + Environment.NewLine, Encoding.UTF8);
            }
        }
    }
}