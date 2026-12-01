using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using TimeTrackerApp.Models;

namespace TimeTrackerApp.Services
{
    /// <summary>
    /// Gerencia a thread de captura da janela ativa, consolida tempos e notifica a interface.
    /// </summary>
    public class MonitorAtividades
    {
        private readonly Dictionary<string, RegistroAtividade> _registros;
        private readonly GerenciadorLog _gerenciadorLog;
        private readonly object _lockRegistros = new object();
        private readonly int _intervaloMs;

        private Thread _threadMonitor;
        private volatile bool _emExecucao;
        private string _ultimoProcessoRegistrado;
        private DateTime _inicioSessao;

        public event Action<string, string, TimeSpan> EstadoAtualizado;
        public event Action<List<RegistroAtividade>> RelatorioAtualizado;

        public bool EmExecucao
        {
            get { return _emExecucao; }
        }

        public MonitorAtividades(GerenciadorLog gerenciadorLog, int intervaloMs = 1000)
        {
            _gerenciadorLog = gerenciadorLog;
            _intervaloMs = intervaloMs;
            _registros = new Dictionary<string, RegistroAtividade>(StringComparer.OrdinalIgnoreCase);
            _emExecucao = false;
        }

        public void Iniciar()
        {
            if (_emExecucao)
            {
                return;
            }

            _emExecucao = true;
            _ultimoProcessoRegistrado = null;

            if (_inicioSessao == DateTime.MinValue)
            {
                _inicioSessao = DateTime.Now;
            }

            _gerenciadorLog.IniciarNovoLogSessao();

            _threadMonitor = new Thread(ExecutarLoopMonitoramento);
            _threadMonitor.IsBackground = true;
            _threadMonitor.Start();
        }

        public void Parar()
        {
            _emExecucao = false;
            if (_threadMonitor != null && _threadMonitor.IsAlive)
            {
                _threadMonitor.Join(1500);
            }
        }

        public void Limpar()
        {
            lock (_lockRegistros)
            {
                _registros.Clear();
                _ultimoProcessoRegistrado = null;
                _inicioSessao = _emExecucao ? DateTime.Now : DateTime.MinValue;
            }

            DispararAtualizacaoRelatorio();
        }

        public List<RegistroAtividade> ObterRegistrosOrdenados()
        {
            lock (_lockRegistros)
            {
                return _registros.Values
                    .OrderByDescending(r => r.TempoTotal)
                    .ToList();
            }
        }

        public TimeSpan ObterTempoTotalSessao()
        {
            lock (_lockRegistros)
            {
                long totalTicks = _registros.Values.Sum(r => r.TempoTotal.Ticks);
                return TimeSpan.FromTicks(totalTicks);
            }
        }

        /// <summary>
        /// Gera um relatório textual estruturado para exibição, gravação em log ou envio por e-mail.
        /// </summary>
        public string GerarTextoRelatorio()
        {
            List<RegistroAtividade> lista = ObterRegistrosOrdenados();
            TimeSpan tempoTotal = ObterTempoTotalSessao();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==========================================================");
            sb.AppendLine("      RELATÓRIO DE PRODUTIVIDADE - TIME TRACKER");
            sb.AppendLine("==========================================================");
            sb.AppendLine(string.Format("Data/Hora do Relatório : {0:dd/MM/yyyy HH:mm:ss}", DateTime.Now));
            sb.AppendLine(string.Format("Usuário do Sistema     : {0}", Environment.UserName));
            sb.AppendLine(string.Format("Máquina                : {0}", Environment.MachineName));
            sb.AppendLine(string.Format("Tempo Total Monitorado : {0:00}:{1:00}:{2:00}",
                (int)tempoTotal.TotalHours, tempoTotal.Minutes, tempoTotal.Seconds));
            sb.AppendLine("----------------------------------------------------------");

            if (lista.Count == 0)
            {
                sb.AppendLine("Nenhuma atividade registrada nesta sessão.");
            }
            else
            {
                sb.AppendLine(string.Format("{0,-22} | {1,-10} | {2,-7} | {3}",
                    "Aplicação", "Tempo", "Uso (%)", "Última Janela"));
                sb.AppendLine("----------------------------------------------------------");

                foreach (RegistroAtividade item in lista)
                {
                    double percentual = tempoTotal.TotalSeconds > 0
                        ? (item.TempoTotal.TotalSeconds / tempoTotal.TotalSeconds) * 100.0
                        : 0.0;

                    string tituloResumido = item.UltimoTituloJanela.Length > 40
                        ? item.UltimoTituloJanela.Substring(0, 37) + "..."
                        : item.UltimoTituloJanela;

                    sb.AppendLine(string.Format("{0,-22} | {1,-10} | {2,6:F1}% | {3}",
                        item.NomeProcesso,
                        item.TempoFormatado(),
                        percentual,
                        tituloResumido));
                }
            }

            sb.AppendLine("==========================================================");
            return sb.ToString();
        }

        private void ExecutarLoopMonitoramento()
        {
            DateTime ultimaVerificacao = DateTime.Now;

            while (_emExecucao)
            {
                Thread.Sleep(_intervaloMs);

                if (!_emExecucao)
                {
                    break;
                }

                DateTime agora = DateTime.Now;
                TimeSpan decorrido = agora - ultimaVerificacao;
                ultimaVerificacao = agora;

                string nomeProcesso;
                string tituloJanela;

                if (Win32ApiHelper.ObterJanelaAtiva(out nomeProcesso, out tituloJanela))
                {
                    bool mudouDeAplicacao = !string.Equals(
                        _ultimoProcessoRegistrado,
                        nomeProcesso,
                        StringComparison.OrdinalIgnoreCase);

                    lock (_lockRegistros)
                    {
                        RegistroAtividade registro;
                        if (!_registros.TryGetValue(nomeProcesso, out registro))
                        {
                            registro = new RegistroAtividade(nomeProcesso, tituloJanela);
                            _registros[nomeProcesso] = registro;
                        }

                        registro.AdicionarTempo(decorrido, tituloJanela, mudouDeAplicacao && _ultimoProcessoRegistrado != null);
                    }

                    if (mudouDeAplicacao)
                    {
                        _gerenciadorLog.RegistrarTrocaJanela(nomeProcesso, tituloJanela);
                        _ultimoProcessoRegistrado = nomeProcesso;
                    }

                    Action<string, string, TimeSpan> handlerEstado = EstadoAtualizado;
                    if (handlerEstado != null)
                    {
                        handlerEstado(nomeProcesso, tituloJanela, ObterTempoTotalSessao());
                    }

                    DispararAtualizacaoRelatorio();
                }
            }
        }

        private void DispararAtualizacaoRelatorio()
        {
            Action<List<RegistroAtividade>> handler = RelatorioAtualizado;
            if (handler != null)
            {
                handler(ObterRegistrosOrdenados());
            }
        }
    }
}