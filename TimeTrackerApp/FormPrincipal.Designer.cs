using System.Drawing;
using System.Windows.Forms;

namespace TimeTrackerApp
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpStatus;
        private Label lblStatusTitulo;
        private Label lblStatus;
        private Label lblTempoSessao;
        private Label lblJanelaAtualTitulo;
        private Label lblJanelaAtual;

        private Button btnIniciar;
        private Button btnParar;
        private Button btnLimpar;
        private Button btnSalvarLog;
        private Button btnEnviarEmail;

        private DataGridView dgvAtividades;
        private DataGridViewTextBoxColumn colProcesso;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colTempo;
        private DataGridViewTextBoxColumn colPercentual;
        private DataGridViewTextBoxColumn colAlternancias;

        private GroupBox grpConfigEmail;
        private Label lblRemetente;
        private TextBox txtEmailRemetente;
        private Label lblSenha;
        private TextBox txtSenhaApp;
        private Label lblDestinatario;
        private TextBox txtEmailDestinatario;
        private CheckBox chkEnviarAoParar;
        private Label lblDicaEmail;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpStatus = new GroupBox();
            this.lblStatusTitulo = new Label();
            this.lblStatus = new Label();
            this.lblTempoSessao = new Label();
            this.lblJanelaAtualTitulo = new Label();
            this.lblJanelaAtual = new Label();

            this.btnIniciar = new Button();
            this.btnParar = new Button();
            this.btnLimpar = new Button();
            this.btnSalvarLog = new Button();
            this.btnEnviarEmail = new Button();

            this.dgvAtividades = new DataGridView();
            this.colProcesso = new DataGridViewTextBoxColumn();
            this.colTitulo = new DataGridViewTextBoxColumn();
            this.colTempo = new DataGridViewTextBoxColumn();
            this.colPercentual = new DataGridViewTextBoxColumn();
            this.colAlternancias = new DataGridViewTextBoxColumn();

            this.grpConfigEmail = new GroupBox();
            this.lblRemetente = new Label();
            this.txtEmailRemetente = new TextBox();
            this.lblSenha = new Label();
            this.txtSenhaApp = new TextBox();
            this.lblDestinatario = new Label();
            this.txtEmailDestinatario = new TextBox();
            this.chkEnviarAoParar = new CheckBox();
            this.lblDicaEmail = new Label();

            this.grpStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtividades)).BeginInit();
            this.grpConfigEmail.SuspendLayout();
            this.SuspendLayout();

            // 
            // grpStatus
            // 
            this.grpStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpStatus.Controls.Add(this.lblStatusTitulo);
            this.grpStatus.Controls.Add(this.lblStatus);
            this.grpStatus.Controls.Add(this.lblTempoSessao);
            this.grpStatus.Controls.Add(this.lblJanelaAtualTitulo);
            this.grpStatus.Controls.Add(this.lblJanelaAtual);
            this.grpStatus.Location = new Point(12, 12);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new Size(796, 85);
            this.grpStatus.TabIndex = 0;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "Status do Monitoramento";

            // lblStatusTitulo
            this.lblStatusTitulo.AutoSize = true;
            this.lblStatusTitulo.Location = new Point(15, 25);
            this.lblStatusTitulo.Name = "lblStatusTitulo";
            this.lblStatusTitulo.Text = "Status:";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.DarkRed;
            this.lblStatus.Location = new Point(65, 25);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Parado";

            // lblTempoSessao
            this.lblTempoSessao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblTempoSessao.AutoSize = true;
            this.lblTempoSessao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTempoSessao.Location = new Point(605, 24);
            this.lblTempoSessao.Name = "lblTempoSessao";
            this.lblTempoSessao.Text = "Tempo total: 00:00:00";

            // lblJanelaAtualTitulo
            this.lblJanelaAtualTitulo.AutoSize = true;
            this.lblJanelaAtualTitulo.Location = new Point(15, 53);
            this.lblJanelaAtualTitulo.Name = "lblJanelaAtualTitulo";
            this.lblJanelaAtualTitulo.Text = "Janela ativa:";

            // lblJanelaAtual
            this.lblJanelaAtual.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblJanelaAtual.AutoEllipsis = true;
            this.lblJanelaAtual.Location = new Point(100, 53);
            this.lblJanelaAtual.Name = "lblJanelaAtual";
            this.lblJanelaAtual.Size = new Size(680, 20);
            this.lblJanelaAtual.Text = "Nenhuma atividade monitorada";

            // 
            // Botões de controle
            // 
            this.btnIniciar.Location = new Point(12, 108);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new Size(140, 34);
            this.btnIniciar.TabIndex = 1;
            this.btnIniciar.Text = "Iniciar Monitor";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);

            this.btnParar.Enabled = false;
            this.btnParar.Location = new Point(160, 108);
            this.btnParar.Name = "btnParar";
            this.btnParar.Size = new Size(140, 34);
            this.btnParar.TabIndex = 2;
            this.btnParar.Text = "Parar e Resumir";
            this.btnParar.UseVisualStyleBackColor = true;
            this.btnParar.Click += new System.EventHandler(this.btnParar_Click);

            this.btnLimpar.Location = new Point(308, 108);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new Size(120, 34);
            this.btnLimpar.TabIndex = 3;
            this.btnLimpar.Text = "Limpar Dados";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);

            this.btnSalvarLog.Location = new Point(436, 108);
            this.btnSalvarLog.Name = "btnSalvarLog";
            this.btnSalvarLog.Size = new Size(140, 34);
            this.btnSalvarLog.TabIndex = 4;
            this.btnSalvarLog.Text = "Salvar Log (.txt)";
            this.btnSalvarLog.UseVisualStyleBackColor = true;
            this.btnSalvarLog.Click += new System.EventHandler(this.btnSalvarLog_Click);

            this.btnEnviarEmail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnEnviarEmail.Location = new Point(648, 108);
            this.btnEnviarEmail.Name = "btnEnviarEmail";
            this.btnEnviarEmail.Size = new Size(160, 34);
            this.btnEnviarEmail.TabIndex = 5;
            this.btnEnviarEmail.Text = "Enviar Relatório (E-mail)";
            this.btnEnviarEmail.UseVisualStyleBackColor = true;
            this.btnEnviarEmail.Click += new System.EventHandler(this.btnEnviarEmail_Click);

            // 
            // dgvAtividades
            // 
            this.dgvAtividades.AllowUserToAddRows = false;
            this.dgvAtividades.AllowUserToDeleteRows = false;
            this.dgvAtividades.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvAtividades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAtividades.BackgroundColor = Color.White;
            this.dgvAtividades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAtividades.Columns.AddRange(new DataGridViewColumn[] {
                this.colProcesso,
                this.colTitulo,
                this.colTempo,
                this.colPercentual,
                this.colAlternancias
            });
            this.dgvAtividades.Location = new Point(12, 152);
            this.dgvAtividades.Name = "dgvAtividades";
            this.dgvAtividades.ReadOnly = true;
            this.dgvAtividades.RowHeadersVisible = false;
            this.dgvAtividades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvAtividades.Size = new Size(796, 265);
            this.dgvAtividades.TabIndex = 6;

            this.colProcesso.FillWeight = 22F;
            this.colProcesso.HeaderText = "Aplicação (Processo)";
            this.colProcesso.Name = "colProcesso";

            this.colTitulo.FillWeight = 40F;
            this.colTitulo.HeaderText = "Último Título da Janela";
            this.colTitulo.Name = "colTitulo";

            this.colTempo.FillWeight = 14F;
            this.colTempo.HeaderText = "Tempo Total";
            this.colTempo.Name = "colTempo";

            this.colPercentual.FillWeight = 12F;
            this.colPercentual.HeaderText = "Uso (%)";
            this.colPercentual.Name = "colPercentual";

            this.colAlternancias.FillWeight = 12F;
            this.colAlternancias.HeaderText = "Alternâncias";
            this.colAlternancias.Name = "colAlternancias";

            // 
            // grpConfigEmail
            // 
            this.grpConfigEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grpConfigEmail.Controls.Add(this.lblRemetente);
            this.grpConfigEmail.Controls.Add(this.txtEmailRemetente);
            this.grpConfigEmail.Controls.Add(this.lblSenha);
            this.grpConfigEmail.Controls.Add(this.txtSenhaApp);
            this.grpConfigEmail.Controls.Add(this.lblDestinatario);
            this.grpConfigEmail.Controls.Add(this.txtEmailDestinatario);
            this.grpConfigEmail.Controls.Add(this.chkEnviarAoParar);
            this.grpConfigEmail.Controls.Add(this.lblDicaEmail);
            this.grpConfigEmail.Location = new Point(12, 428);
            this.grpConfigEmail.Name = "grpConfigEmail";
            this.grpConfigEmail.Size = new Size(796, 138);
            this.grpConfigEmail.TabIndex = 7;
            this.grpConfigEmail.TabStop = false;
            this.grpConfigEmail.Text = "Configurações de Relatório por E-mail (SMTP Gmail)";

            this.lblRemetente.AutoSize = true;
            this.lblRemetente.Location = new Point(15, 30);
            this.lblRemetente.Name = "lblRemetente";
            this.lblRemetente.Text = "E-mail Remetente:";

            this.txtEmailRemetente.Location = new Point(135, 27);
            this.txtEmailRemetente.Name = "txtEmailRemetente";
            this.txtEmailRemetente.Size = new Size(255, 23);
            this.txtEmailRemetente.TabIndex = 0;

            this.lblSenha.AutoSize = true;
            this.lblSenha.Location = new Point(415, 30);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Text = "Senha de App:";

            this.txtSenhaApp.Location = new Point(515, 27);
            this.txtSenhaApp.Name = "txtSenhaApp";
            this.txtSenhaApp.Size = new Size(260, 23);
            this.txtSenhaApp.TabIndex = 1;
            this.txtSenhaApp.UseSystemPasswordChar = true;

            this.lblDestinatario.AutoSize = true;
            this.lblDestinatario.Location = new Point(15, 65);
            this.lblDestinatario.Name = "lblDestinatario";
            this.lblDestinatario.Text = "E-mail Destinatário:";

            this.txtEmailDestinatario.Location = new Point(135, 62);
            this.txtEmailDestinatario.Name = "txtEmailDestinatario";
            this.txtEmailDestinatario.Size = new Size(255, 23);
            this.txtEmailDestinatario.TabIndex = 2;

            this.chkEnviarAoParar.AutoSize = true;
            this.chkEnviarAoParar.Location = new Point(415, 64);
            this.chkEnviarAoParar.Name = "chkEnviarAoParar";
            this.chkEnviarAoParar.TabIndex = 3;
            this.chkEnviarAoParar.Text = "Enviar relatório automaticamente ao parar o monitor";
            this.chkEnviarAoParar.UseVisualStyleBackColor = true;

            this.lblDicaEmail.AutoSize = true;
            this.lblDicaEmail.ForeColor = Color.DimGray;
            this.lblDicaEmail.Location = new Point(15, 102);
            this.lblDicaEmail.Name = "lblDicaEmail";
            this.lblDicaEmail.Text = "Dica: Utilize uma Senha de App gerada na sua Conta Google (verificação em 2 etapas). Servidor configurado: smtp.gmail.com (porta 587 / TLS).";

            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(820, 580);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.btnParar);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnSalvarLog);
            this.Controls.Add(this.btnEnviarEmail);
            this.Controls.Add(this.dgvAtividades);
            this.Controls.Add(this.grpConfigEmail);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.MinimumSize = new Size(836, 619);
            this.Name = "FormPrincipal";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Time Tracker - Monitor de Atividades para Produtividade";
            this.FormClosing += new FormClosingEventHandler(this.FormPrincipal_FormClosing);

            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtividades)).EndInit();
            this.grpConfigEmail.ResumeLayout(false);
            this.grpConfigEmail.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}