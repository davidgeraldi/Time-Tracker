using System;

namespace TimeTrackerApp.Models
{
    /// <summary>
    /// Representa o tempo acumulado e os metadados de uso de uma aplicação.
    /// </summary>
    public class RegistroAtividade
    {
        public string NomeProcesso { get; private set; }
        public string UltimoTituloJanela { get; private set; }
        public TimeSpan TempoTotal { get; private set; }
        public int QuantidadeAlternancias { get; private set; }
        public DateTime UltimaAtividade { get; private set; }

        public RegistroAtividade(string nomeProcesso, string tituloInicial)
        {
            NomeProcesso = nomeProcesso;
            UltimoTituloJanela = tituloInicial;
            TempoTotal = TimeSpan.Zero;
            QuantidadeAlternancias = 1;
            UltimaAtividade = DateTime.Now;
        }

        /// <summary>
        /// Acrescenta tempo de uso ao aplicativo e atualiza o último título exibido.
        /// </summary>
        public void AdicionarTempo(TimeSpan duracao, string tituloAtual, bool retornouAoFoco)
        {
            TempoTotal = TempoTotal.Add(duracao);
            UltimoTituloJanela = tituloAtual;
            UltimaAtividade = DateTime.Now;

            if (retornouAoFoco)
            {
                QuantidadeAlternancias++;
            }
        }

        public string TempoFormatado()
        {
            return string.Format("{0:00}:{1:00}:{2:00}",
                (int)TempoTotal.TotalHours,
                TempoTotal.Minutes,
                TempoTotal.Seconds);
        }
    }
}