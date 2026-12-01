# ⏱️ Time Tracker — Monitor de Atividades para Produtividade

Aplicação desktop desenvolvida em **C# (Windows Forms)** sobre o **.NET Framework 4.7** como projeto prático da disciplina de **Programação Orientada a Objetos** (UNIFESP), sob orientação do Prof. Dr. Rodrigo Colnago Contreras.

O software monitora, de forma transparente e sob controle total do usuário, qual janela do Windows está em foco a cada instante, contabiliza o tempo de permanência em cada aplicação, gera logs locais e envia relatórios consolidados de produtividade por e-mail via SMTP.

> **Aviso de Uso Ético:** Este projeto tem finalidade estritamente voltada à produtividade pessoal e ao aprendizado de APIs do sistema operacional. Não realiza captura oculta de teclas, senhas ou dados sensíveis de terceiros.

---

## 📋 Funcionalidades

- **Identificação da janela ativa em tempo real:** Utiliza a API nativa do Windows (`user32.dll`) para detectar o processo e o título da janela em primeiro plano.
- **Contabilização e ranking de uso:** Agrupa o tempo total por aplicação, calcula o percentual de uso na sessão e conta o número de alternâncias de foco.
- **Registro automático em log (`.txt`):** Salva o histórico cronológico das trocas de janela e o resumo final consolidado na pasta `Logs/`.
- **Envio de relatório por e-mail (SMTP):** Permite enviar o relatório manualmente ou automaticamente ao encerrar a sessão, utilizando conexão segura TLS 1.2 (`smtp.gmail.com`, porta `587`).
- **Execução sem travamentos:** O monitoramento roda em *thread* dedicada em segundo plano e o envio de e-mail ocorre de forma assíncrona (`async`/`await`).

---

## 🛠️ Tecnologias e Recursos Utilizados

- **Linguagem:** C#
- **Framework:** .NET Framework 4.7
- **Interface Gráfica:** Windows Forms
- **IDE:** Visual Studio Community
- **APIs e Bibliotecas Nativas:**
  - `user32.dll` via P/Invoke (`GetForegroundWindow`, `GetWindowText`, `GetWindowThreadProcessId`)
  - `System.Diagnostics.Process` (identificação do nome do processo a partir do PID)
  - `System.Threading` e `System.Threading.Tasks` (monitoramento em background e envio assíncrono)
  - `System.IO` (geração e persistência dos logs em UTF-8)
  - `System.Net.Mail` (envio autenticado de relatórios via SMTP)

---

## 📂 Estrutura do Projeto

```text
TimeTrackerApp/
├── TimeTrackerApp.sln
├── README.md
└── TimeTrackerApp/
    ├── Properties/
    │   └── AssemblyInfo.cs
    ├── Models/
    │   └── RegistroAtividade.cs       # Modelo de dados de cada aplicativo monitorado
    ├── Services/
    │   ├── Win32ApiHelper.cs          # Chamadas P/Invoke à user32.dll
    │   ├── GerenciadorLog.cs          # Criação e escrita dos arquivos de log (.txt)
    │   ├── ServicoEmail.cs            # Envio assíncrono do relatório via SMTP/TLS
    │   └── MonitorAtividades.cs       # Loop de monitoramento, agregação e eventos
    ├── FormPrincipal.cs               # Lógica da interface gráfica
    ├── FormPrincipal.Designer.cs      # Layout e componentes do Windows Forms
    ├── Program.cs                     # Ponto de entrada da aplicação
    └── App.config                     # Configurações do .NET Framework 4.7
```

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
- Sistema operacional **Windows 10/11**
- **Visual Studio** com o pacote *Desenvolvimento para desktop com .NET* instalado
- **.NET Framework 4.7 Developer Pack**

### Passo a passo
1. Clone este repositório:
   ```bash
   git clone https://github.com/davidgeraldi/Time-Tracker.git
   ```
2. Abra o arquivo `TimeTrackerApp.sln` no **Visual Studio**.
3. Pressione **F5** (ou clique em **Iniciar**) para compilar e executar a aplicação.
4. Clique em **Iniciar Monitor** para começar a contabilizar o tempo de uso das janelas.
5. Ao finalizar, clique em **Parar e Resumir** para visualizar o resumo, salvar o log na pasta `Logs/` e (opcionalmente) enviá-lo por e-mail.

---

## 📧 Configuração do Envio de E-mail (Gmail)

Por segurança, o Gmail não aceita a senha comum da conta em conexões SMTP. Para habilitar o envio de relatórios:

1. Acesse sua [Conta Google → Segurança](https://myaccount.google.com/security).
2. Ative a **Verificação em duas etapas**.
3. Pesquise por **Senhas de app** (*App passwords*) e gere uma nova senha para o aplicativo (ex.: `TimeTracker`).
4. Na tela do programa, preencha os campos **E-mail Remetente**, **Senha de App** (16 caracteres) e **E-mail Destinatário**.

> ⚠️ **Importante:** Nunca suba sua Senha de App ou credenciais pessoais em *commits* públicos no GitHub.

---

## 📄 Exemplo de Relatório Gerado

<img width="662" height="405" alt="image" src="https://github.com/user-attachments/assets/e015cede-f254-4c0d-b23b-4960be62484e" />


## 📝 Licença

Projeto desenvolvido para fins acadêmicos na disciplina de Programação Orientada a Objetos — UNIFESP.
