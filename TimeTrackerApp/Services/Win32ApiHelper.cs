using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace TimeTrackerApp.Services
{
    /// <summary>
    /// Encapsula as chamadas à API nativa do Windows (user32.dll) para identificar a janela em foco.
    /// </summary>
    public static class Win32ApiHelper
    {
        // Retorna o identificador (handle) da janela atualmente em primeiro plano
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        // Copia o texto da barra de título da janela especificada para um buffer
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        // Obtém o ID do processo proprietário da janela informada
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        /// <summary>
        /// Obtém o nome do processo e o título da janela atualmente ativa no sistema.
        /// </summary>
        public static bool ObterJanelaAtiva(out string nomeProcesso, out string tituloJanela)
        {
            nomeProcesso = "Desconhecido";
            tituloJanela = "(Sem título)";

            IntPtr handle = GetForegroundWindow();
            if (handle == IntPtr.Zero)
            {
                return false;
            }

            // Captura o título da janela ativa
            StringBuilder bufferTitulo = new StringBuilder(512);
            if (GetWindowText(handle, bufferTitulo, bufferTitulo.Capacity) > 0)
            {
                tituloJanela = bufferTitulo.ToString().Trim();
            }

            // Captura o nome do processo associado à janela
            uint processId;
            GetWindowThreadProcessId(handle, out processId);

            if (processId > 0)
            {
                try
                {
                    using (Process processo = Process.GetProcessById((int)processId))
                    {
                        nomeProcesso = processo.ProcessName;
                    }
                }
                catch
                {
                    // Processos elevados ou encerrados durante a consulta podem lançar exceção
                    nomeProcesso = "Sistema (PID " + processId + ")";
                }
            }

            return true;
        }
    }
}