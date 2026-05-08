using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.Sqlite;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace EstoqueApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var dataService = new DataService();
            dataService.LoadAll();
            Application.Run(new LoginForm(dataService));
        }
    }

    internal class LoginForm : Form
    {
        private readonly DataService _data;
        private readonly TextBox _txtUsuario = new();
        private readonly TextBox _txtSenha = new();
        private readonly Label _lblStatus = new();

        public LoginForm(DataService data)
        {
            _data = data;
            Text = "Login - EstoqueApp";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(420, 300);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var lblTitulo = new Label
            {
                Text = "Faça login para continuar",
                Font = new Font(Font.FontFamily, 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(380, 30),
            };

            var lblUsuario = new Label { Text = "Usuário", Location = new Point(20, 70), AutoSize = true };
            _txtUsuario.Location = new Point(20, 95);
            _txtUsuario.Width = 380;

            var lblSenha = new Label { Text = "Senha", Location = new Point(20, 135), AutoSize = true };
            _txtSenha.Location = new Point(20, 160);
            _txtSenha.Width = 380;
            _txtSenha.UseSystemPasswordChar = true;

            var btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(20, 200),
                Size = new Size(180, 38),
                BackColor = Color.FromArgb(45, 125, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => EfetuarLogin();
            AcceptButton = btnLogin;

            _lblStatus.Location = new Point(220, 205);
            _lblStatus.Size = new Size(180, 30);
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.TextAlign = ContentAlignment.MiddleRight;

            Controls.AddRange(new Control[] { lblTitulo, lblUsuario, _txtUsuario, lblSenha, _txtSenha, btnLogin, _lblStatus });
        }

        private void EfetuarLogin()
        {
            var usuario = _txtUsuario.Text.Trim();
            var senha = _txtSenha.Text;
            var user = _data.ValidateUser(usuario, senha);
            if (user is null)
            {
                _lblStatus.Text = "Usuário ou senha inválidos";
                return;
            }

            Hide();
            using var main = new MainForm(user, _data);
            main.ShowDialog();
            Close();
        }
    }

    internal class MainForm : Form
    {
        private readonly User _usuario;
        private readonly DataService _data;
        private bool _temaEscuro = true;

        private Panel _panelContent = null!;
        private Label _lblBemVindo = null!;
        private Label _lblStatus = null!;
        private TextBox _txtBusca = null!;
        private DataGridView _gridEstoque = null!;
        private Panel _painelDashboard = null!;
        private Panel _painelEstoque = null!;
        private Panel _painelCadastro = null!;
        private Panel _painelFornecedores = null!;
        private Panel _painelCompras = null!;
        private Panel _painelRelatorios = null!;
        private Panel _painelUsuarios = null!;
        private TextBox _txtCadastroNome = null!;
        private TextBox _txtCadastroCodigo = null!;
        private TextBox _txtCadastroCategoria = null!;
        private TextBox _txtCadastroQuantidade = null!;
        private TextBox _txtCadastroPreco = null!;
        private NumericUpDown _txtAtualizaQuantidade = null!;
        private TextBox _txtAtualizaPreco = null!;
        private ComboBox _cmbFornecedor = null!;
        private ComboBox _cmbProdutoCompra = null!;
        private TextBox _txtCompraQuantidade = null!;
        private TextBox _txtCompraPreco = null!;
        private TextBox _txtFornecedorNome = null!;
        private TextBox _txtFornecedorContato = null!;
        private TextBox _txtFornecedorEmail = null!;
        private TextBox _txtFornecedorTelefone = null!;
        private TextBox _txtUsuarioNome = null!;
        private TextBox _txtUsuarioLogin = null!;
        private TextBox _txtUsuarioSenha = null!;
        private BindingSource _estoqueBinding = new();
        private ComboBox _cmbRelatorio = null!;
        private DataGridView _gridRelatorios = null!;
        private DataGridView _gridUsuarios = null!;
        private DataTable _tabelaRelatorios = new();
        private Label _lblRelatorioInfo = null!;
        private Button _btnExportPdf = null!;
        private Button _btnExportCsv = null!;

        public MainForm(User usuario, DataService data)
        {
            _usuario = usuario;
            _data = data;
            Text = "EstoqueApp - Sistema de Gestão";
            ClientSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            InitializeComponents();
            AtualizarDados();
            MostrarDashboard();
            AplicarTema();
        }

        private void InitializeComponents()
        {
            var painelLateral = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Color.FromArgb(28, 37, 58) };
            var painelTopo = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.WhiteSmoke };
            _panelContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 247, 250) };
            var painelRodape = new Panel { Dock = DockStyle.Bottom, Height = 36, BackColor = Color.FromArgb(235, 235, 235) };

            _lblBemVindo = new Label { Text = $"Olá, {_usuario.Nome}", ForeColor = Color.Black, Font = new Font(Font.FontFamily, 12, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var lblNivel = new Label { Text = $"Usuário: {_usuario.Login}", ForeColor = Color.Gray, Location = new Point(20, 45), AutoSize = true };
            painelTopo.Controls.AddRange(new Control[] { _lblBemVindo, lblNivel });

            var tituloMenu = new Label { Text = "Menu", ForeColor = Color.White, Location = new Point(20, 18), Font = new Font(Font.FontFamily, 12, FontStyle.Bold), AutoSize = true };
            painelLateral.Controls.Add(tituloMenu);

            var btnDashboard = CriarBotaoMenu("Dashboard", 70, MostrarDashboard);
            var btnEstoque = CriarBotaoMenu("Estoque", 125, MostrarEstoque);
            var btnCadastro = CriarBotaoMenu("Cadastro", 180, MostrarCadastro);
            var btnFornecedores = CriarBotaoMenu("Fornecedores", 235, MostrarFornecedores);
            var btnCompras = CriarBotaoMenu("Compras", 290, MostrarCompras);
            var btnRelatorios = CriarBotaoMenu("Relatórios", 345, MostrarRelatorios);
            var btnUsuarios = CriarBotaoMenu("Usuários", 400, MostrarUsuarios);
            var btnImportar = CriarBotaoMenu("Importar Estoque", 455, ImportarEstoqueAnterior);
            var btnBackup = CriarBotaoMenu("Backup", 510, SalvarBackup);
            var btnTema = CriarBotaoMenu("Tema: Dark", 565, ToggleTema);
            btnTema.Name = "btnTema";
            var btnLogout = CriarBotaoMenu("Logout", 620, () => Close());
            btnLogout.BackColor = Color.FromArgb(216, 84, 84);
            painelLateral.Controls.AddRange(new Control[] { btnDashboard, btnEstoque, btnCadastro, btnFornecedores, btnCompras, btnRelatorios, btnUsuarios, btnImportar, btnBackup, btnTema, btnLogout });

            _lblStatus = new Label { Text = "Sistema carregado", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gray };
            painelRodape.Controls.Add(_lblStatus);

            Controls.AddRange(new Control[] { _panelContent, painelRodape, painelTopo, painelLateral });
            CriarPainelDashboard();
            CriarPainelEstoque();
            CriarPainelCadastro();
            CriarPainelFornecedores();
            CriarPainelCompras();
            CriarPainelUsuarios();
            CriarPainelRelatorios();
        }

        private Button CriarBotaoMenu(string texto, int top, Action clique)
        {
            var botao = new Button
            {
                Text = texto,
                Location = new Point(20, top),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(38, 58, 93),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
            };
            botao.FlatAppearance.BorderSize = 0;
            botao.Click += (s, e) => clique();
            return botao;
        }

        private void CriarPainelDashboard()
        {
            _painelDashboard = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Dashboard", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var lblResumo = new Label { Text = string.Empty, Location = new Point(20, 70), Size = new Size(760, 140) };
            var lblAlertas = new Label { Text = string.Empty, Location = new Point(20, 220), Size = new Size(760, 40), ForeColor = Color.DarkRed };
            
            // Gráfico de distribuição por categoria
            var chartCategoria = new Chart { Location = new Point(20, 270), Size = new Size(380, 200) };
            chartCategoria.ChartAreas.Add(new ChartArea("Main"));
            chartCategoria.Series.Add(new Series("Categorias") { ChartType = SeriesChartType.Pie });
            chartCategoria.Titles.Add("Produtos por Categoria");
            
            // Gráfico de valor do estoque
            var chartValor = new Chart { Location = new Point(420, 270), Size = new Size(380, 200) };
            chartValor.ChartAreas.Add(new ChartArea("Main"));
            chartValor.Series.Add(new Series("Valor") { ChartType = SeriesChartType.Bar });
            chartValor.Titles.Add("Valor Total por Categoria");
            
            var lblRecentes = new Label { Text = "Produtos com estoque baixo", Font = new Font(Font.FontFamily, 12, FontStyle.Bold), Location = new Point(20, 490), AutoSize = true };
            var gridBaixo = new DataGridView
            {
                Location = new Point(20, 520),
                Size = new Size(760, 320),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            };
            gridBaixo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            gridBaixo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Produto", Width = 280 });
            gridBaixo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantidade", HeaderText = "Quantidade", Width = 120 });
            gridBaixo.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Categoria", HeaderText = "Categoria", Width = 260 });

            _painelDashboard.Controls.AddRange(new Control[] { titulo, lblResumo, lblAlertas, chartCategoria, chartValor, lblRecentes, gridBaixo });
            _panelContent.Controls.Add(_painelDashboard);
            AtualizarResumoDashboard(lblResumo, lblAlertas, gridBaixo, chartCategoria, chartValor);
        }

        private void CriarPainelEstoque()
        {
            _painelEstoque = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Estoque", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var lblBusca = new Label { Text = "Buscar produto", Location = new Point(20, 70), AutoSize = true };
            _txtBusca = new TextBox { Location = new Point(140, 65), Size = new Size(320, 28) };
            _txtBusca.TextChanged += (s, e) => FiltrarEstoque();

            _gridEstoque = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(760, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            };
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Código", Width = 100 });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Produto", Width = 220 });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Categoria", HeaderText = "Categoria", Width = 170 });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantidade", HeaderText = "Qtd", Width = 80 });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Preco", HeaderText = "Preço", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UltimaAlteracao", HeaderText = "Última alteração", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
            _gridEstoque.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UltimoUsuario", HeaderText = "Usuário", Width = 120 });
            _gridEstoque.DataSource = _estoqueBinding;
            _gridEstoque.CellClick += (s, e) => CarregarProdutoSelecionado();

            var lblQuantidade = new Label { Text = "Quantidade para ação", Location = new Point(800, 110), AutoSize = true };
            _txtAtualizaQuantidade = new NumericUpDown { Location = new Point(800, 135), Width = 190, Minimum = 0, Maximum = 100000, Value = 1 };
            var lblPrecoAtual = new Label { Text = "Preço unitário", Location = new Point(800, 180), AutoSize = true };
            _txtAtualizaPreco = new TextBox { Location = new Point(800, 205), Width = 190 };
            var btnAtualizar = new Button { Text = "Salvar ajustes", Location = new Point(800, 250), Size = new Size(190, 42), BackColor = Color.FromArgb(45, 125, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAtualizar.FlatAppearance.BorderSize = 0;
            btnAtualizar.Click += (s, e) => AtualizarQuantidadeProduto();

            var btnVenda = new Button { Text = "Registrar venda", Location = new Point(800, 310), Size = new Size(190, 42), BackColor = Color.FromArgb(220, 80, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnVenda.FlatAppearance.BorderSize = 0;
            btnVenda.Click += (s, e) => RegistrarVenda();

            var btnRemover = new Button { Text = "Remover produto", Location = new Point(800, 310), Size = new Size(190, 42), BackColor = Color.FromArgb(180, 80, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.Click += (s, e) => RemoverProduto();

            _painelEstoque.Controls.AddRange(new Control[] { titulo, lblBusca, _txtBusca, _gridEstoque, lblQuantidade, _txtAtualizaQuantidade, lblPrecoAtual, _txtAtualizaPreco, btnAtualizar, btnVenda, btnRemover });
            _panelContent.Controls.Add(_painelEstoque);
            AtualizarBindingEstoque();
        }

        private void CriarPainelCadastro()
        {
            _painelCadastro = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Cadastro de produto", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var lblNome = new Label { Text = "Nome", Location = new Point(20, 90), AutoSize = true };
            _txtCadastroNome = new TextBox { Location = new Point(20, 115), Width = 380 };
            var lblCodigo = new Label { Text = "Código (opcional)", Location = new Point(20, 155), AutoSize = true };
            _txtCadastroCodigo = new TextBox { Location = new Point(20, 180), Width = 160 };
            var lblCategoria = new Label { Text = "Categoria", Location = new Point(210, 155), AutoSize = true };
            _txtCadastroCategoria = new TextBox { Location = new Point(210, 180), Width = 190 };
            var lblQuantidade = new Label { Text = "Quantidade", Location = new Point(20, 240), AutoSize = true };
            _txtCadastroQuantidade = new TextBox { Location = new Point(20, 265), Width = 160 };
            var lblPreco = new Label { Text = "Preço unitário", Location = new Point(210, 240), AutoSize = true };
            _txtCadastroPreco = new TextBox { Location = new Point(210, 265), Width = 190 };
            var btnSalvar = new Button { Text = "Salvar produto", Location = new Point(20, 315), Size = new Size(180, 45), BackColor = Color.FromArgb(34, 160, 34), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Click += (s, e) => CadastrarProduto();

            var groupInfo = new GroupBox { Text = "Dica", Location = new Point(420, 90), Size = new Size(620, 250) };
            var lblInfo = new Label { Dock = DockStyle.Fill, Text = "Use categorias e preços corretos para gerar relatórios mais precisos. " +
                "O sistema registra entrada, saída e vendas automaticamente.", AutoSize = false };
            groupInfo.Controls.Add(lblInfo);

            _painelCadastro.Controls.AddRange(new Control[] { titulo, lblNome, _txtCadastroNome, lblCodigo, _txtCadastroCodigo, lblCategoria, _txtCadastroCategoria, lblQuantidade, _txtCadastroQuantidade, lblPreco, _txtCadastroPreco, btnSalvar, groupInfo });
            _panelContent.Controls.Add(_painelCadastro);
        }

        private void CriarPainelFornecedores()
        {
            _painelFornecedores = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Fornecedores", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var gridFornecedores = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(760, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            };
            gridFornecedores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            gridFornecedores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Fornecedor", Width = 260 });
            gridFornecedores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Contato", HeaderText = "Contato", Width = 180 });
            gridFornecedores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", Width = 180 });
            gridFornecedores.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Telefone", HeaderText = "Telefone", Width = 120 });
            gridFornecedores.DataSource = _data.Suppliers;

            var lblNome = new Label { Text = "Nome", Location = new Point(810, 110), AutoSize = true };
            _txtFornecedorNome = new TextBox { Location = new Point(810, 135), Width = 230 };
            var lblContato = new Label { Text = "Contato", Location = new Point(810, 175), AutoSize = true };
            _txtFornecedorContato = new TextBox { Location = new Point(810, 200), Width = 230 };
            var lblEmail = new Label { Text = "Email", Location = new Point(810, 240), AutoSize = true };
            _txtFornecedorEmail = new TextBox { Location = new Point(810, 265), Width = 230 };
            var lblTelefone = new Label { Text = "Telefone", Location = new Point(810, 305), AutoSize = true };
            _txtFornecedorTelefone = new TextBox { Location = new Point(810, 330), Width = 230 };
            var btnSalvar = new Button { Text = "Salvar fornecedor", Location = new Point(810, 380), Size = new Size(230, 45), BackColor = Color.FromArgb(34, 160, 34), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Click += (s, e) => SalvarFornecedor();

            var btnRemover = new Button { Text = "Remover fornecedor", Location = new Point(810, 440), Size = new Size(230, 45), BackColor = Color.FromArgb(180, 80, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.Click += (s, e) => RemoverFornecedor();

            _painelFornecedores.Controls.AddRange(new Control[] { titulo, gridFornecedores, lblNome, _txtFornecedorNome, lblContato, _txtFornecedorContato, lblEmail, _txtFornecedorEmail, lblTelefone, _txtFornecedorTelefone, btnSalvar, btnRemover });
            _panelContent.Controls.Add(_painelFornecedores);
        }

        private void CriarPainelCompras()
        {
            _painelCompras = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Compras", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var lblFornecedor = new Label { Text = "Fornecedor", Location = new Point(20, 90), AutoSize = true };
            _cmbFornecedor = new ComboBox { Location = new Point(20, 115), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblProduto = new Label { Text = "Produto", Location = new Point(20, 160), AutoSize = true };
            _cmbProdutoCompra = new ComboBox { Location = new Point(20, 185), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblQuantidade = new Label { Text = "Quantidade comprada", Location = new Point(20, 230), AutoSize = true };
            _txtCompraQuantidade = new TextBox { Location = new Point(20, 255), Width = 160 };
            var lblPreco = new Label { Text = "Preço unitário", Location = new Point(210, 230), AutoSize = true };
            _txtCompraPreco = new TextBox { Location = new Point(210, 255), Width = 170 };
            var btnRegistrar = new Button { Text = "Registrar compra", Location = new Point(20, 305), Size = new Size(220, 45), BackColor = Color.FromArgb(45, 125, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Click += (s, e) => RegistrarCompra();

            var gridCompras = new DataGridView
            {
                Location = new Point(20, 370),
                Size = new Size(760, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            };
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProdutoNome", HeaderText = "Produto", Width = 240 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FornecedorNome", HeaderText = "Fornecedor", Width = 240 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantidade", HeaderText = "Quantidade", Width = 100 });
            gridCompras.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Data", HeaderText = "Data", Width = 160, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
            gridCompras.DataSource = new BindingList<PurchaseView>(_data.Transactions.Where(t => t.Tipo == TransactionType.Compra).Select(t => new PurchaseView(t, _data)).ToList());

            _painelCompras.Controls.AddRange(new Control[] { titulo, lblFornecedor, _cmbFornecedor, lblProduto, _cmbProdutoCompra, lblQuantidade, _txtCompraQuantidade, lblPreco, _txtCompraPreco, btnRegistrar, gridCompras });
            _panelContent.Controls.Add(_painelCompras);
        }

        private void CriarPainelUsuarios()
        {
            _painelUsuarios = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Usuários do Sistema", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            _gridUsuarios = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(760, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            };
            _gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            _gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Nome", Width = 240 });
            _gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Login", HeaderText = "Login", Width = 240 });
            _gridUsuarios.DataSource = _data.Users;
            _gridUsuarios.CellClick += (s, e) => CarregarUsuarioSelecionado();

            var lblNome = new Label { Text = "Nome", Location = new Point(810, 110), AutoSize = true };
            _txtUsuarioNome = new TextBox { Location = new Point(810, 135), Width = 230 };
            var lblLogin = new Label { Text = "Login", Location = new Point(810, 175), AutoSize = true };
            _txtUsuarioLogin = new TextBox { Location = new Point(810, 200), Width = 230 };
            var lblSenha = new Label { Text = "Senha", Location = new Point(810, 240), AutoSize = true };
            _txtUsuarioSenha = new TextBox { Location = new Point(810, 265), Width = 230, UseSystemPasswordChar = true };
            var btnSalvar = new Button { Text = "Salvar usuário", Location = new Point(810, 320), Size = new Size(230, 45), BackColor = Color.FromArgb(34, 160, 34), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Click += (s, e) => SalvarUsuario();
            var btnRemover = new Button { Text = "Remover usuário", Location = new Point(810, 380), Size = new Size(230, 45), BackColor = Color.FromArgb(180, 80, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.Click += (s, e) => RemoverUsuario();

            _painelUsuarios.Controls.AddRange(new Control[] { titulo, _gridUsuarios, lblNome, _txtUsuarioNome, lblLogin, _txtUsuarioLogin, lblSenha, _txtUsuarioSenha, btnSalvar, btnRemover });
            _panelContent.Controls.Add(_painelUsuarios);
        }

        private void CriarPainelRelatorios()
        {
            _painelRelatorios = new Panel { Dock = DockStyle.Fill, Visible = false };
            var titulo = new Label { Text = "Relatórios", Font = new Font(Font.FontFamily, 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            var lblTipo = new Label { Text = "Tipo de relatório", Location = new Point(20, 80), AutoSize = true };
            _cmbRelatorio = new ComboBox { Location = new Point(20, 105), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbRelatorio.Items.AddRange(new object[] { "Movimentação de estoque", "Relatório de vendas", "Produtos sem venda", "Atividade por usuário", "Estoque baixo" });
            _cmbRelatorio.SelectedIndex = 0;

            var btnGerar = new Button { Text = "Gerar relatório", Location = new Point(400, 100), Size = new Size(170, 35), BackColor = Color.FromArgb(34, 160, 34), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGerar.FlatAppearance.BorderSize = 0;
            btnGerar.Click += (s, e) => GerarRelatorio();

            _btnExportCsv = new Button { Text = "Exportar CSV", Location = new Point(600, 100), Size = new Size(150, 35), BackColor = Color.FromArgb(45, 125, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            _btnExportCsv.FlatAppearance.BorderSize = 0;
            _btnExportCsv.Click += (s, e) => ExportarCsv();

            _btnExportPdf = new Button { Text = "Exportar PDF", Location = new Point(770, 100), Size = new Size(150, 35), BackColor = Color.FromArgb(80, 80, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            _btnExportPdf.FlatAppearance.BorderSize = 0;
            _btnExportPdf.Click += (s, e) => ExportarPdf();

            _lblRelatorioInfo = new Label { Text = "Selecione o relatório e clique em gerar.", Location = new Point(20, 150), Size = new Size(900, 24), ForeColor = Color.Gray };

            _gridRelatorios = new DataGridView
            {
                Location = new Point(20, 190),
                Size = new Size(940, 520),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
            };
            _gridRelatorios.DataSource = _tabelaRelatorios;

            _painelRelatorios.Controls.AddRange(new Control[] { titulo, lblTipo, _cmbRelatorio, btnGerar, _btnExportCsv, _btnExportPdf, _lblRelatorioInfo, _gridRelatorios });
            _panelContent.Controls.Add(_painelRelatorios);
        }

        private void AtualizarDados()
        {
            _estoqueBinding.DataSource = _data.Products;
            _cmbFornecedor.DataSource = null;
            _cmbFornecedor.DataSource = _data.Suppliers;
            _cmbFornecedor.DisplayMember = "Nome";
            _cmbProdutoCompra.DataSource = null;
            _cmbProdutoCompra.DataSource = _data.Products;
            _cmbProdutoCompra.DisplayMember = "Nome";
            FiltrarEstoque();
        }

        private void AtualizarResumoDashboard(Label lblResumo, Label lblAlertas, DataGridView gridBaixo, Chart chartCategoria, Chart chartValor)
        {
            lblResumo.Text = $"Total de produtos cadastrados: {_data.Products.Count}\n" +
                $"Quantidade total em estoque: {_data.Products.Sum(p => p.Quantidade)} unidades\n" +
                $"Produtos com estoque baixo (5 ou menos): {_data.Products.Count(p => p.Quantidade <= 5)}";

            var baixos = _data.Products.Where(p => p.Quantidade <= 5).ToList();
            lblAlertas.Text = baixos.Count > 0 ? $"ATENÇÃO: {baixos.Count} produto(s) com estoque baixo." : "Nenhum produto em alerta no momento.";
            gridBaixo.DataSource = new BindingList<Product>(baixos);

            // Popular gráfico de categorias
            chartCategoria.Series["Categorias"].Points.Clear();
            var categorias = _data.Products.GroupBy(p => p.Categoria)
                .Select(g => new { Categoria = g.Key, Quantidade = g.Sum(p => p.Quantidade) })
                .OrderByDescending(x => x.Quantidade);
            foreach (var cat in categorias)
            {
                chartCategoria.Series["Categorias"].Points.AddXY(cat.Categoria, cat.Quantidade);
            }

            // Popular gráfico de valor por categoria
            chartValor.Series["Valor"].Points.Clear();
            var valores = _data.Products.GroupBy(p => p.Categoria)
                .Select(g => new { Categoria = g.Key, Valor = g.Sum(p => p.Quantidade * p.Preco) })
                .OrderByDescending(x => x.Valor);
            foreach (var val in valores)
            {
                chartValor.Series["Valor"].Points.AddXY(val.Categoria, (double)val.Valor);
            }
        }

        private void FiltrarEstoque()
        {
            var filtro = _txtBusca.Text.Trim();
            _estoqueBinding.DataSource = string.IsNullOrWhiteSpace(filtro)
                ? _data.Products
                : new BindingList<Product>(_data.Products.Where(p => p.Nome.Contains(filtro, StringComparison.OrdinalIgnoreCase) || 
                                                                   p.Categoria.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                                                                   p.Codigo.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList());
        }

        private void AtualizarBindingEstoque()
        {
            _estoqueBinding.DataSource = _data.Products;
            FiltrarEstoque();
        }

        private void CarregarProdutoSelecionado()
        {
            if (_gridEstoque.CurrentRow?.DataBoundItem is Product produto)
            {
                _txtAtualizaQuantidade.Value = produto.Quantidade;
                _txtAtualizaPreco.Text = produto.Preco.ToString("F2");
                MostrarStatus($"Produto selecionado: {produto.Nome}", false);
            }
        }

        private void AtualizarQuantidadeProduto()
        {
            if (_gridEstoque.CurrentRow?.DataBoundItem is not Product produto)
            {
                MostrarStatus("Selecione um produto na lista.", true);
                return;
            }

            var novaQtd = (int)_txtAtualizaQuantidade.Value;
            produto.Quantidade = novaQtd;
            produto.UltimoUsuario = _usuario.Login;
            produto.UltimaAlteracao = DateTime.Now;

            if (decimal.TryParse(_txtAtualizaPreco.Text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var novoPreco) && novoPreco >= 0)
            {
                produto.Preco = novoPreco;
            }

            _data.SaveProduct(produto);
            AtualizarBindingEstoque();
            MostrarStatus($"Produto '{produto.Nome}' atualizado: Qtd {novaQtd} e preço R$ {produto.Preco:F2}.", false);
            _data.AddTransaction(new Transaction(produto.Id, TransactionType.Ajuste, novaQtd, produto.Preco, _usuario.Login, "Ajuste de estoque"));
        }

        private void RegistrarVenda()
        {
            if (_gridEstoque.CurrentRow?.DataBoundItem is not Product produto)
            {
                MostrarStatus("Selecione um produto para registrar a venda.", true);
                return;
            }

            var quantidade = (int)_txtAtualizaQuantidade.Value;
            if (quantidade <= 0)
            {
                MostrarStatus("Informe a quantidade vendida.", true);
                return;
            }

            if (produto.Quantidade < quantidade)
            {
                MostrarStatus("Estoque insuficiente para essa venda.", true);
                return;
            }

            produto.Quantidade -= quantidade;
            produto.UltimoUsuario = _usuario.Login;
            produto.UltimaAlteracao = DateTime.Now;
            _data.SaveProduct(produto);
            AtualizarBindingEstoque();
            MostrarStatus($"Venda registrada: {quantidade} unidades de {produto.Nome}.", false);
            _data.AddTransaction(new Transaction(produto.Id, TransactionType.Venda, quantidade, produto.Preco, _usuario.Login, "Venda registrada"));
        }

        private void RemoverProduto()
        {
            if (_gridEstoque.CurrentRow?.DataBoundItem is not Product produto)
            {
                MostrarStatus("Selecione um produto para remover.", true);
                return;
            }

            var confirma = MessageBox.Show($"Remover '{produto.Nome}' do estoque?", "Confirmar remoção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirma != DialogResult.Yes)
                return;

            _data.DeleteProduct(produto.Id);
            AtualizarBindingEstoque();
            MostrarStatus($"Produto '{produto.Nome}' removido.", false);
        }

        private void CadastrarProduto()
        {
            var nome = _txtCadastroNome.Text.Trim();
            var codigo = _txtCadastroCodigo.Text.Trim();
            var categoria = _txtCadastroCategoria.Text.Trim();
            if (string.IsNullOrWhiteSpace(nome))
            {
                MostrarStatus("Informe o nome do produto.", true);
                return;
            }

            if (!int.TryParse(_txtCadastroQuantidade.Text.Trim(), out var quantidade) || quantidade < 0)
            {
                MostrarStatus("Quantidade inválida. Use número inteiro.", true);
                return;
            }

            if (!decimal.TryParse(_txtCadastroPreco.Text.Trim(), out var preco) || preco < 0)
            {
                MostrarStatus("Preço inválido. Use valor numérico.", true);
                return;
            }

            var novo = new Product(nome, categoria, quantidade, preco, _usuario.Login);
            if (!string.IsNullOrWhiteSpace(codigo))
            {
                novo.Codigo = codigo;
            }
            _data.SaveProduct(novo);
            _txtCadastroNome.Text = string.Empty;
            _txtCadastroCodigo.Text = string.Empty;
            _txtCadastroCategoria.Text = string.Empty;
            _txtCadastroQuantidade.Text = string.Empty;
            _txtCadastroPreco.Text = string.Empty;
            AtualizarBindingEstoque();
            MostrarStatus($"Produto '{nome}' cadastrado com sucesso.", false);
        }

        private void SalvarFornecedor()
        {
            var nome = _txtFornecedorNome.Text.Trim();
            var contato = _txtFornecedorContato.Text.Trim();
            var email = _txtFornecedorEmail.Text.Trim();
            var telefone = _txtFornecedorTelefone.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                MostrarStatus("Informe o nome do fornecedor.", true);
                return;
            }

            var fornecedor = new Supplier(nome, contato, email, telefone);
            _data.SaveSupplier(fornecedor);
            _txtFornecedorNome.Text = string.Empty;
            _txtFornecedorContato.Text = string.Empty;
            _txtFornecedorEmail.Text = string.Empty;
            _txtFornecedorTelefone.Text = string.Empty;
            AtualizarDados();
            MostrarStatus($"Fornecedor '{nome}' salvo com sucesso.", false);
        }

        private void RemoverFornecedor()
        {
            if (_cmbFornecedor.SelectedItem is not Supplier fornecedor)
            {
                MostrarStatus("Selecione um fornecedor para remover.", true);
                return;
            }

            var confirma = MessageBox.Show($"Remover fornecedor '{fornecedor.Nome}'?", "Confirmar remoção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirma != DialogResult.Yes)
                return;

            _data.DeleteSupplier(fornecedor.Id);
            AtualizarDados();
            MostrarStatus($"Fornecedor '{fornecedor.Nome}' removido.", false);
        }

        private void RegistrarCompra()
        {
            if (_cmbFornecedor.SelectedItem is not Supplier fornecedor)
            {
                MostrarStatus("Selecione um fornecedor.", true);
                return;
            }

            if (_cmbProdutoCompra.SelectedItem is not Product produto)
            {
                MostrarStatus("Selecione um produto.", true);
                return;
            }

            if (!int.TryParse(_txtCompraQuantidade.Text.Trim(), out var quantidade) || quantidade <= 0)
            {
                MostrarStatus("Quantidade de compra inválida.", true);
                return;
            }

            if (!decimal.TryParse(_txtCompraPreco.Text.Trim(), out var preco) || preco < 0)
            {
                MostrarStatus("Preço de compra inválido.", true);
                return;
            }

            produto.Quantidade += quantidade;
            produto.Preco = preco;
            produto.UltimaAlteracao = DateTime.Now;
            produto.UltimoUsuario = _usuario.Login;
            _data.SaveProduct(produto);
            _data.AddTransaction(new Transaction(produto.Id, TransactionType.Compra, quantidade, preco, _usuario.Login, $"Compra de {quantidade} unidades de {produto.Nome} do fornecedor {fornecedor.Nome}"));
            AtualizarDados();
            MostrarStatus($"Compra registrada: {quantidade} unidades de {produto.Nome}.", false);
        }

        private void GerarRelatorio()
        {
            _tabelaRelatorios = GerarTabelaRelatorio(_cmbRelatorio.SelectedItem?.ToString() ?? string.Empty);
            _gridRelatorios.DataSource = _tabelaRelatorios;
            _lblRelatorioInfo.Text = $"Relatório gerado: {_cmbRelatorio.SelectedItem}. Linhas: {_tabelaRelatorios.Rows.Count}";
        }

        private DataTable GerarTabelaRelatorio(string tipo)
        {
            var table = new DataTable();
            switch (tipo)
            {
                case "Movimentação de estoque":
                    table.Columns.Add("Data");
                    table.Columns.Add("Produto");
                    table.Columns.Add("Tipo");
                    table.Columns.Add("Quantidade");
                    table.Columns.Add("Preço unitário");
                    table.Columns.Add("Usuário");
                    table.Columns.Add("Observação");
                    foreach (var trans in _data.Transactions.OrderByDescending(t => t.Data))
                    {
                        table.Rows.Add(trans.Data.ToString("g"), _data.GetProductName(trans.ProdutoId), trans.Tipo, trans.Quantidade, trans.PrecoUnitario.ToString("C2"), trans.Usuario, trans.Observacao);
                    }
                    break;
                case "Relatório de vendas":
                    table.Columns.Add("Produto");
                    table.Columns.Add("Quantidade vendida");
                    table.Columns.Add("Faturamento");
                    table.Columns.Add("Última venda");
                    var vendas = _data.Transactions.Where(t => t.Tipo == TransactionType.Venda)
                        .GroupBy(t => t.ProdutoId)
                        .Select(g => new
                        {
                            Produto = _data.GetProductName(g.Key),
                            Quantidade = g.Sum(x => x.Quantidade),
                            Fat = g.Sum(x => x.Quantidade * x.PrecoUnitario),
                            Ultima = g.Max(x => x.Data)
                        });
                    foreach (var item in vendas.OrderByDescending(x => x.Fat))
                        table.Rows.Add(item.Produto, item.Quantidade, item.Fat.ToString("C2"), item.Ultima.ToString("g"));
                    break;
                case "Produtos sem venda":
                    table.Columns.Add("Produto");
                    table.Columns.Add("Última venda");
                    table.Columns.Add("Dias sem venda");
                    foreach (var produto in _data.Products.OrderBy(p => p.Nome))
                    {
                        var ultima = _data.Transactions.Where(t => t.ProdutoId == produto.Id && t.Tipo == TransactionType.Venda).OrderByDescending(t => t.Data).FirstOrDefault()?.Data;
                        var texto = ultima?.ToString("g") ?? "Nunca vendido";
                        var dias = ultima.HasValue ? (DateTime.Now - ultima.Value).Days : -1;
                        table.Rows.Add(produto.Nome, texto, dias < 0 ? "Nunca" : dias.ToString());
                    }
                    break;
                case "Atividade por usuário":
                    table.Columns.Add("Usuário");
                    table.Columns.Add("Ações realizadas");
                    table.Columns.Add("Última ação");
                    foreach (var grupo in _data.Transactions.GroupBy(t => t.Usuario).OrderByDescending(g => g.Count()))
                    {
                        table.Rows.Add(grupo.Key, grupo.Count(), grupo.Max(t => t.Data).ToString("g"));
                    }
                    break;
                case "Estoque baixo":
                    table.Columns.Add("Produto");
                    table.Columns.Add("Estoque atual");
                    table.Columns.Add("Categoria");
                    table.Columns.Add("Última alteração");
                    foreach (var produto in _data.Products.Where(p => p.Quantidade <= 5).OrderBy(p => p.Quantidade))
                    {
                        table.Rows.Add(produto.Nome, produto.Quantidade, produto.Categoria, produto.UltimaAlteracao.ToString("g"));
                    }
                    break;
                default:
                    table.Columns.Add("Mensagem");
                    table.Rows.Add("Tipo de relatório inválido.");
                    break;
            }

            return table;
        }

        private void ExportarCsv()
        {
            if (_tabelaRelatorios.Rows.Count == 0)
            {
                MostrarStatus("Gere um relatório antes de exportar.", true);
                return;
            }

            using var dialog = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "relatorio.csv" };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            var colunas = _tabelaRelatorios.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
            sb.AppendLine(string.Join(";", colunas));
            foreach (DataRow row in _tabelaRelatorios.Rows)
            {
                var valores = row.ItemArray.Select(item => item?.ToString()?.Replace(";", ",") ?? string.Empty);
                sb.AppendLine(string.Join(";", valores));
            }
            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
            MostrarStatus($"Exportado CSV: {Path.GetFileName(dialog.FileName)}", false);
        }

        private void ExportarPdf()
        {
            if (_tabelaRelatorios.Rows.Count == 0)
            {
                MostrarStatus("Gere um relatório antes de exportar.", true);
                return;
            }

            using var dialog = new SaveFileDialog { Filter = "PDF|*.pdf", FileName = "relatorio.pdf" };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            GerarPdf(dialog.FileName, _cmbRelatorio.SelectedItem?.ToString() ?? "Relatório", _tabelaRelatorios);
            MostrarStatus($"Exportado PDF: {Path.GetFileName(dialog.FileName)}", false);
        }

        private void GerarPdf(string caminho, string titulo, DataTable tabela)
        {
            using var documento = new PdfDocument();
            documento.Info.Title = titulo;
            var pagina = documento.AddPage();
            var gfx = XGraphics.FromPdfPage(pagina);
            var fonteTitulo = new XFont("Arial", 16, XFontStyle.Bold);
            var fonteLinha = new XFont("Arial", 10, XFontStyle.Regular);
            var margin = 40;
            var y = margin;
            gfx.DrawString(titulo, fonteTitulo, XBrushes.Black, new XRect(margin, y, pagina.Width - 2 * margin, 30), XStringFormats.TopLeft);
            y += 30;

            var header = string.Join(" | ", tabela.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
            gfx.DrawString(header, fonteLinha, XBrushes.DarkBlue, new XRect(margin, y, pagina.Width - 2 * margin, 20), XStringFormats.TopLeft);
            y += 20;

            foreach (DataRow row in tabela.Rows)
            {
                var linha = string.Join(" | ", row.ItemArray.Select(item => item?.ToString()));
                gfx.DrawString(linha, fonteLinha, XBrushes.Black, new XRect(margin, y, pagina.Width - 2 * margin, 15), XStringFormats.TopLeft);
                y += 15;
                if (y > pagina.Height - margin)
                {
                    pagina = documento.AddPage();
                    gfx = XGraphics.FromPdfPage(pagina);
                    y = margin;
                }
            }

            documento.Save(caminho);
        }

        private void SalvarBackup()
        {
            var pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            var destino = Path.Combine(pasta, $"backup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
            _data.BackupDatabase(destino);
            MostrarStatus($"Backup salvo em: {Path.GetFileName(destino)}", false);
        }

        private void MostrarEstoque()
        {
            OcultarTodosPainéis();
            _painelEstoque.Visible = true;
            AtualizarBindingEstoque();
            MostrarStatus("Painel de estoque carregado", false);
        }

        private void MostrarCadastro()
        {
            OcultarTodosPainéis();
            _painelCadastro.Visible = true;
            MostrarStatus("Painel de cadastro carregado", false);
        }

        private void MostrarFornecedores()
        {
            OcultarTodosPainéis();
            _painelFornecedores.Visible = true;
            MostrarStatus("Painel de fornecedores carregado", false);
        }

        private void MostrarCompras()
        {
            OcultarTodosPainéis();
            _painelCompras.Visible = true;
            AtualizarDados();
            MostrarStatus("Painel de compras carregado", false);
        }

        private void MostrarUsuarios()
        {
            OcultarTodosPainéis();
            _painelUsuarios.Visible = true;
            _gridUsuarios.DataSource = null;
            _gridUsuarios.DataSource = _data.Users;
            MostrarStatus("Painel de usuários carregado", false);
        }

        private void CarregarUsuarioSelecionado()
        {
            if (_gridUsuarios.CurrentRow?.DataBoundItem is User usuario)
            {
                _txtUsuarioNome.Text = usuario.Nome;
                _txtUsuarioLogin.Text = usuario.Login;
                _txtUsuarioSenha.Text = string.Empty;
                MostrarStatus($"Usuário selecionado: {usuario.Nome}", false);
            }
        }

        private void SalvarUsuario()
        {
            var nome = _txtUsuarioNome.Text.Trim();
            var login = _txtUsuarioLogin.Text.Trim();
            var senha = _txtUsuarioSenha.Text;
            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(login))
            {
                MostrarStatus("Nome e login são obrigatórios.", true);
                return;
            }

            var existente = _data.Users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
            if (existente is not null && _gridUsuarios.CurrentRow?.DataBoundItem is User selecionado && selecionado.Id != existente.Id)
            {
                MostrarStatus("Já existe usuário com este login.", true);
                return;
            }

            User usuario;
            if (_gridUsuarios.CurrentRow?.DataBoundItem is User selecionadoUsuario)
            {
                usuario = selecionadoUsuario;
                usuario.Nome = nome;
                usuario.Login = login;
                if (!string.IsNullOrWhiteSpace(senha))
                    usuario.SenhaHash = DataService.ComputeHash(senha);
                _data.SaveUser(usuario);
            }
            else
            {
                usuario = new User { Nome = nome, Login = login, SenhaHash = DataService.ComputeHash(senha) };
                _data.AddUser(usuario);
            }

            _txtUsuarioNome.Text = string.Empty;
            _txtUsuarioLogin.Text = string.Empty;
            _txtUsuarioSenha.Text = string.Empty;
            _gridUsuarios.DataSource = null;
            _gridUsuarios.DataSource = _data.Users;
            MostrarStatus($"Usuário '{nome}' salvo com sucesso.", false);
        }

        private void RemoverUsuario()
        {
            if (_gridUsuarios.CurrentRow?.DataBoundItem is not User usuario)
            {
                MostrarStatus("Selecione um usuário para remover.", true);
                return;
            }

            var confirma = MessageBox.Show($"Remover usuário '{usuario.Nome}'?", "Confirmar remoção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirma != DialogResult.Yes)
                return;

            _data.DeleteUser(usuario.Id);
            _gridUsuarios.DataSource = null;
            _gridUsuarios.DataSource = _data.Users;
            MostrarStatus($"Usuário '{usuario.Nome}' removido.", false);
        }

        private void ImportarEstoqueAnterior()
        {
            using var dialog = new OpenFileDialog { Filter = "CSV|*.csv", Title = "Importar estoque anterior" };
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var linhas = File.ReadAllLines(dialog.FileName, Encoding.UTF8).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
            if (linhas.Length < 2)
            {
                MostrarStatus("Arquivo CSV vazio ou inválido.", true);
                return;
            }

            var colunas = linhas[0].Split(';').Select(h => h.Trim().ToLowerInvariant()).ToArray();
            var idxNome = Array.IndexOf(colunas, "nome");
            var idxCategoria = Array.IndexOf(colunas, "categoria");
            var idxQuantidade = Array.IndexOf(colunas, "quantidade");
            var idxPreco = Array.IndexOf(colunas, "preco");
            if (idxNome < 0 || idxQuantidade < 0 || idxPreco < 0)
            {
                MostrarStatus("O CSV deve conter as colunas Nome, Quantidade e Preco.", true);
                return;
            }

            var importados = 0;
            var atualizados = 0;
            for (var i = 1; i < linhas.Length; i++)
            {
                var partes = linhas[i].Split(';');
                if (partes.Length <= Math.Max(Math.Max(idxNome, idxCategoria), Math.Max(idxQuantidade, idxPreco)))
                    continue;

                var nome = partes[idxNome].Trim();
                if (string.IsNullOrWhiteSpace(nome))
                    continue;

                var categoria = idxCategoria >= 0 ? partes[idxCategoria].Trim() : "Sem categoria";
                if (!int.TryParse(partes[idxQuantidade].Trim(), out var quantidade))
                    quantidade = 0;
                if (!decimal.TryParse(partes[idxPreco].Trim().Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var preco))
                    preco = 0;

                var produto = _data.Products.FirstOrDefault(p => p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
                if (produto is null)
                {
                    _data.AdicionarProduto(new Product(nome, categoria, quantidade, preco, _usuario.Login));
                    importados++;
                }
                else
                {
                    produto.Categoria = categoria;
                    produto.Quantidade = quantidade;
                    produto.Preco = preco;
                    produto.UltimoUsuario = _usuario.Login;
                    produto.UltimaAlteracao = DateTime.Now;
                    _data.SaveProduct(produto);
                    atualizados++;
                }
            }

            AtualizarDados();
            MostrarStatus($"Importação concluída: {importados} novos, {atualizados} atualizados.", false);
        }

        private void ToggleTema()
        {
            _temaEscuro = !_temaEscuro;
            AplicarTema();
        }

        private void AplicarTema()
        {
            var background = _temaEscuro ? Color.FromArgb(18, 24, 38) : Color.FromArgb(245, 247, 250);
            var panelBack = _temaEscuro ? Color.FromArgb(24, 30, 45) : Color.White;
            var sideBack = _temaEscuro ? Color.FromArgb(15, 22, 35) : Color.FromArgb(28, 37, 58);
            var text = _temaEscuro ? Color.White : Color.Black;
            var accent = _temaEscuro ? Color.FromArgb(45, 125, 255) : Color.FromArgb(34, 120, 220);

            BackColor = background;
            _panelContent.BackColor = background;
            foreach (Control control in Controls)
                AtualizarTema(control, background, panelBack, sideBack, text, accent);

            var botaoTema = Controls.Find("btnTema", true).FirstOrDefault() as Button;
            if (botaoTema is not null)
                botaoTema.Text = _temaEscuro ? "Tema: Dark" : "Tema: Light";
        }

        private void AtualizarTema(Control control, Color background, Color panelBack, Color sideBack, Color text, Color accent)
        {
            if (control is Panel)
                control.BackColor = panelBack;
            if (control is Button button)
            {
                button.BackColor = accent;
                button.ForeColor = Color.White;
            }
            if (control is Label label)
                label.ForeColor = text;
            foreach (Control child in control.Controls)
                AtualizarTema(child, background, panelBack, sideBack, text, accent);
        }

        private void MostrarRelatorios()
        {
            OcultarTodosPainéis();
            _painelRelatorios.Visible = true;
            MostrarStatus("Painel de relatórios carregado", false);
        }

        private void MostrarDashboard()
        {
            OcultarTodosPainéis();
            _painelDashboard.Visible = true;
            var lblResumo = (Label)_painelDashboard.Controls.OfType<Label>().First(l => l.Location.Y == 70);
            var lblAlertas = (Label)_painelDashboard.Controls.OfType<Label>().First(l => l.Location.Y == 220);
            var gridBaixo = (DataGridView)_painelDashboard.Controls.OfType<DataGridView>().First();
            var chartCategoria = (Chart)_painelDashboard.Controls.OfType<Chart>().First(c => c.Location.X == 20);
            var chartValor = (Chart)_painelDashboard.Controls.OfType<Chart>().First(c => c.Location.X == 420);
            AtualizarResumoDashboard(lblResumo, lblAlertas, gridBaixo, chartCategoria, chartValor);
            MostrarStatus("Dashboard carregado", false);
        }

        private void OcultarTodosPainéis()
        {
            _painelDashboard.Visible = false;
            _painelEstoque.Visible = false;
            _painelCadastro.Visible = false;
            _painelFornecedores.Visible = false;
            _painelCompras.Visible = false;
            _painelRelatorios.Visible = false;
        }

        private void MostrarStatus(string mensagem, bool erro)
        {
            _lblStatus.Text = mensagem;
            _lblStatus.ForeColor = erro ? Color.DarkRed : Color.DarkGreen;
        }
    }

    internal class DataService
    {
        private const string DatabaseFileName = "estoque.db";
        private const string DataFolder = "data";
        private readonly string _databasePath;

        public BindingList<Product> Products { get; } = new();
        public BindingList<Supplier> Suppliers { get; } = new();
        public BindingList<Transaction> Transactions { get; } = new();
        public BindingList<User> Users { get; } = new();

        public DataService()
        {
            Directory.CreateDirectory(DataFolder);
            _databasePath = Path.Combine(DataFolder, DatabaseFileName);
            InitializeDatabase();
        }

        public void LoadAll()
        {
            Products.Clear();
            Suppliers.Clear();
            Transactions.Clear();

            using var connection = GetConnection();
            connection.Open();

            using (var prodCmd = connection.CreateCommand())
            {
                prodCmd.CommandText = "SELECT Id, Codigo, Nome, Categoria, Quantidade, Preco, DataCadastro, UltimaAlteracao, UltimoUsuario FROM Products ORDER BY Nome";
                using var reader = prodCmd.ExecuteReader();
                while (reader.Read())
                {
                    Products.Add(new Product
                    {
                        Id = reader.GetInt32(0),
                        Codigo = reader.GetString(1),
                        Nome = reader.GetString(2),
                        Categoria = reader.GetString(3),
                        Quantidade = reader.GetInt32(4),
                        Preco = reader.GetDecimal(5),
                        DataCadastro = DateTime.Parse(reader.GetString(6)),
                        UltimaAlteracao = DateTime.Parse(reader.GetString(7)),
                        UltimoUsuario = reader.GetString(8),
                    });
                }
            }

            using (var supCmd = connection.CreateCommand())
            {
                supCmd.CommandText = "SELECT Id, Nome, Contato, Email, Telefone FROM Suppliers ORDER BY Nome";
                using var reader = supCmd.ExecuteReader();
                while (reader.Read())
                {
                    Suppliers.Add(new Supplier
                    {
                        Id = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        Contato = reader.GetString(2),
                        Email = reader.GetString(3),
                        Telefone = reader.GetString(4),
                    });
                }
            }

            using (var transCmd = connection.CreateCommand())
            {
                transCmd.CommandText = "SELECT Id, ProductId, SupplierId, Type, Quantity, UnitPrice, Date, UserName, Notes FROM Transactions ORDER BY Date DESC";
                using var reader = transCmd.ExecuteReader();
                while (reader.Read())
                {
                    Transactions.Add(new Transaction
                    {
                        Id = reader.GetInt32(0),
                        ProdutoId = reader.GetInt32(1),
                        SupplierId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                        Tipo = Enum.Parse<TransactionType>(reader.GetString(3)),
                        Quantidade = reader.GetInt32(4),
                        PrecoUnitario = reader.GetDecimal(5),
                        Data = DateTime.Parse(reader.GetString(6)),
                        Usuario = reader.GetString(7),
                        Observacao = reader.GetString(8),
                    });
                }
            }

            using (var userCmd = connection.CreateCommand())
            {
                userCmd.CommandText = "SELECT Id, Nome, Login, SenhaHash FROM Users ORDER BY Nome";
                using var reader = userCmd.ExecuteReader();
                while (reader.Read())
                {
                    Users.Add(new User
                    {
                        Id = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        Login = reader.GetString(2),
                        SenhaHash = reader.GetString(3),
                    });
                }
            }

            if (Users.Count == 0)
            {
                AddUser(new User { Nome = "Administrador", Login = "admin", SenhaHash = ComputeHash("1234") });
                AddUser(new User { Nome = "Operador", Login = "estoque", SenhaHash = ComputeHash("senha123") });
            }

            if (Products.Count == 0 && Suppliers.Count == 0)
            {
                AdicionarFornecedor(new Supplier("Fornecedor Padrão", "Atendimento", "contato@fornecedor.com", "+55 11 99999-9999"));
                AdicionarProduto(new Product("Parafuso 3/8", "Ferramentas", 102, 0.25m, "admin"));
                AdicionarProduto(new Product("Adesivo Spray", "Colas", 18, 19.90m, "admin"));
                AdicionarProduto(new Product("Pincel 2", "Pintura", 6, 7.50m, "admin"));
                AdicionarProduto(new Product("Luvas nitrílicas", "EPIs", 4, 32.00m, "admin"));
                AdicionarProduto(new Product("Fita isolante", "Elétrica", 23, 4.20m, "admin"));
            }
        }

        private SqliteConnection GetConnection() => new SqliteConnection($"Data Source={_databasePath}");

        private void InitializeDatabase()
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Codigo TEXT NOT NULL DEFAULT '',
                    Nome TEXT NOT NULL,
                    Categoria TEXT NOT NULL,
                    Quantidade INTEGER NOT NULL,
                    Preco REAL NOT NULL,
                    DataCadastro TEXT NOT NULL,
                    UltimaAlteracao TEXT NOT NULL,
                    UltimoUsuario TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Suppliers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome TEXT NOT NULL,
                    Contato TEXT,
                    Email TEXT,
                    Telefone TEXT
                );
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    SupplierId INTEGER,
                    Type TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    Date TEXT NOT NULL,
                    UserName TEXT NOT NULL,
                    Notes TEXT,
                    FOREIGN KEY(ProductId) REFERENCES Products(Id),
                    FOREIGN KEY(SupplierId) REFERENCES Suppliers(Id)
                );
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome TEXT NOT NULL,
                    Login TEXT NOT NULL UNIQUE,
                    SenhaHash TEXT NOT NULL
                );";
            command.ExecuteNonQuery();

            // Migration: Add Codigo column if it doesn't exist
            try
            {
                using var migrationCmd = connection.CreateCommand();
                migrationCmd.CommandText = "ALTER TABLE Products ADD COLUMN Codigo TEXT NOT NULL DEFAULT ''";
                migrationCmd.ExecuteNonQuery();
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                // Column already exists, ignore error
            }
        }

        public void SaveProduct(Product product)
        {
            if (product.Id == 0)
            {
                AdicionarProduto(product);
                return;
            }

            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Products
                SET Codigo = @codigo,
                    Nome = @nome,
                    Categoria = @categoria,
                    Quantidade = @quantidade,
                    Preco = @preco,
                    UltimaAlteracao = @alteracao,
                    UltimoUsuario = @usuario
                WHERE Id = @id";
            command.Parameters.AddWithValue("@codigo", product.Codigo);
            command.Parameters.AddWithValue("@nome", product.Nome);
            command.Parameters.AddWithValue("@categoria", product.Categoria);
            command.Parameters.AddWithValue("@quantidade", product.Quantidade);
            command.Parameters.AddWithValue("@preco", product.Preco);
            command.Parameters.AddWithValue("@alteracao", product.UltimaAlteracao.ToString("o"));
            command.Parameters.AddWithValue("@usuario", product.UltimoUsuario);
            command.Parameters.AddWithValue("@id", product.Id);
            command.ExecuteNonQuery();
            var item = Products.FirstOrDefault(p => p.Id == product.Id);
            if (item is not null)
            {
                item.Codigo = product.Codigo;
                item.Nome = product.Nome;
                item.Categoria = product.Categoria;
                item.Quantidade = product.Quantidade;
                item.Preco = product.Preco;
                item.UltimaAlteracao = product.UltimaAlteracao;
                item.UltimoUsuario = product.UltimoUsuario;
            }
        }

        public void AdicionarProduto(Product product)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Products (Codigo, Nome, Categoria, Quantidade, Preco, DataCadastro, UltimaAlteracao, UltimoUsuario)
                VALUES (@codigo, @nome, @categoria, @quantidade, @preco, @dataCadastro, @alteracao, @usuario);
                SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("@codigo", product.Codigo);
            command.Parameters.AddWithValue("@nome", product.Nome);
            command.Parameters.AddWithValue("@categoria", product.Categoria);
            command.Parameters.AddWithValue("@quantidade", product.Quantidade);
            command.Parameters.AddWithValue("@preco", product.Preco);
            command.Parameters.AddWithValue("@dataCadastro", product.DataCadastro.ToString("o"));
            command.Parameters.AddWithValue("@alteracao", product.UltimaAlteracao.ToString("o"));
            command.Parameters.AddWithValue("@usuario", product.UltimoUsuario);
            var productIdValue = command.ExecuteScalar();
            if (productIdValue is long productIdLong)
                product.Id = (int)productIdLong;
            Products.Add(product);
        }

        public void DeleteProduct(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Products WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            var item = Products.FirstOrDefault(p => p.Id == id);
            if (item is not null)
                Products.Remove(item);
        }

        public void SaveSupplier(Supplier supplier)
        {
            if (supplier.Id == 0)
            {
                AdicionarFornecedor(supplier);
                return;
            }

            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Suppliers
                SET Nome = @nome,
                    Contato = @contato,
                    Email = @email,
                    Telefone = @telefone
                WHERE Id = @id";
            command.Parameters.AddWithValue("@nome", supplier.Nome);
            command.Parameters.AddWithValue("@contato", supplier.Contato);
            command.Parameters.AddWithValue("@email", supplier.Email);
            command.Parameters.AddWithValue("@telefone", supplier.Telefone);
            command.Parameters.AddWithValue("@id", supplier.Id);
            command.ExecuteNonQuery();
            var item = Suppliers.FirstOrDefault(s => s.Id == supplier.Id);
            if (item is not null)
            {
                item.Nome = supplier.Nome;
                item.Contato = supplier.Contato;
                item.Email = supplier.Email;
                item.Telefone = supplier.Telefone;
            }
        }

        public void AdicionarFornecedor(Supplier supplier)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Suppliers (Nome, Contato, Email, Telefone)
                VALUES (@nome, @contato, @email, @telefone);
                SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("@nome", supplier.Nome);
            command.Parameters.AddWithValue("@contato", supplier.Contato);
            command.Parameters.AddWithValue("@email", supplier.Email);
            command.Parameters.AddWithValue("@telefone", supplier.Telefone);
            var supplierIdValue = command.ExecuteScalar();
            if (supplierIdValue is long supplierIdLong)
                supplier.Id = (int)supplierIdLong;
            Suppliers.Add(supplier);
        }

        public void DeleteSupplier(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Suppliers WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            var item = Suppliers.FirstOrDefault(s => s.Id == id);
            if (item is not null)
                Suppliers.Remove(item);
        }

        public void AddTransaction(Transaction transaction)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Transactions (ProductId, SupplierId, Type, Quantity, UnitPrice, Date, UserName, Notes)
                VALUES (@prodId, @supplierId, @type, @quantity, @unitPrice, @date, @userName, @notes);
                SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("@prodId", transaction.ProdutoId);
            command.Parameters.AddWithValue("@supplierId", transaction.SupplierId == 0 ? DBNull.Value : (object)transaction.SupplierId);
            command.Parameters.AddWithValue("@type", transaction.Tipo.ToString());
            command.Parameters.AddWithValue("@quantity", transaction.Quantidade);
            command.Parameters.AddWithValue("@unitPrice", transaction.PrecoUnitario);
            command.Parameters.AddWithValue("@date", transaction.Data.ToString("o"));
            command.Parameters.AddWithValue("@userName", transaction.Usuario);
            command.Parameters.AddWithValue("@notes", transaction.Observacao);
            var transactionIdValue = command.ExecuteScalar();
            if (transactionIdValue is long transactionIdLong)
                transaction.Id = (int)transactionIdLong;
            Transactions.Add(transaction);
        }

        public string GetProductName(int productId) => Products.FirstOrDefault(p => p.Id == productId)?.Nome ?? "Produto removido";

        public void BackupDatabase(string destino)
        {
            File.Copy(_databasePath, destino, true);
        }

        public User? ValidateUser(string login, string senha)
        {
            var hash = ComputeHash(senha);
            return Users.FirstOrDefault(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase) && u.SenhaHash == hash);
        }

        public void SaveUser(User user)
        {
            if (user.Id == 0)
            {
                AddUser(user);
                return;
            }

            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Users
                SET Nome = @nome,
                    Login = @login,
                    SenhaHash = @senhaHash
                WHERE Id = @id";
            command.Parameters.AddWithValue("@nome", user.Nome);
            command.Parameters.AddWithValue("@login", user.Login);
            command.Parameters.AddWithValue("@senhaHash", user.SenhaHash);
            command.Parameters.AddWithValue("@id", user.Id);
            command.ExecuteNonQuery();
            var item = Users.FirstOrDefault(u => u.Id == user.Id);
            if (item is not null)
            {
                item.Nome = user.Nome;
                item.Login = user.Login;
                item.SenhaHash = user.SenhaHash;
            }
        }

        public void AddUser(User user)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Users (Nome, Login, SenhaHash)
                VALUES (@nome, @login, @senhaHash);
                SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("@nome", user.Nome);
            command.Parameters.AddWithValue("@login", user.Login);
            command.Parameters.AddWithValue("@senhaHash", user.SenhaHash);
            var idValue = command.ExecuteScalar();
            if (idValue is long userIdLong)
                user.Id = (int)userIdLong;
            Users.Add(user);
        }

        public void DeleteUser(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Users WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
            var item = Users.FirstOrDefault(u => u.Id == id);
            if (item is not null)
                Users.Remove(item);
        }

        public static string ComputeHash(string text)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text ?? string.Empty));
            return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
        }
    }

    internal class Product
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime UltimaAlteracao { get; set; }
        public string UltimoUsuario { get; set; } = string.Empty;

        public Product() { }

        public Product(string nome, string categoria, int quantidade, decimal preco, string usuario)
        {
            Codigo = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Nome = nome;
            Categoria = string.IsNullOrWhiteSpace(categoria) ? "Sem categoria" : categoria;
            Quantidade = quantidade;
            Preco = preco;
            DataCadastro = DateTime.Now;
            UltimaAlteracao = DateTime.Now;
            UltimoUsuario = usuario;
        }
    }

    internal class Supplier
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Contato { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        public Supplier() { }

        public Supplier(string nome, string contato, string email, string telefone)
        {
            Nome = nome;
            Contato = contato;
            Email = email;
            Telefone = telefone;
        }
    }

    internal class Transaction
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public int SupplierId { get; set; }
        public TransactionType Tipo { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public DateTime Data { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;

        public Transaction() { }

        public Transaction(int produtoId, TransactionType tipo, int quantidade, decimal precoUnitario, string usuario, string observacao)
        {
            ProdutoId = produtoId;
            Tipo = tipo;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
            Data = DateTime.Now;
            Usuario = usuario;
            Observacao = observacao;
        }
    }

    internal class PurchaseView
    {
        public int Id { get; }
        public string ProdutoNome { get; }
        public string FornecedorNome { get; }
        public int Quantidade { get; }
        public decimal PrecoUnitario { get; }
        public DateTime Data { get; }

        public PurchaseView(Transaction transaction, DataService data)
        {
            Id = transaction.Id;
            Quantidade = transaction.Quantidade;
            PrecoUnitario = transaction.PrecoUnitario;
            Data = transaction.Data;
            ProdutoNome = data.GetProductName(transaction.ProdutoId);
            FornecedorNome = data.Suppliers.FirstOrDefault(s => s.Id == transaction.SupplierId)?.Nome ?? "Fornecedor removido";
        }
    }

    internal enum TransactionType
    {
        Entrada,
        Saida,
        Venda,
        Compra,
        Ajuste
    }

    internal class User
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;

        public User() { }

        public User(string nome, string login, string senhaHash)
        {
            Nome = nome;
            Login = login;
            SenhaHash = senhaHash;
        }
    }

    internal static class LoginService
    {
        private static readonly User[] Usuarios = new[]
        {
            new User("Administrador", "admin", DataService.ComputeHash("1234")),
            new User("Operador", "estoque", DataService.ComputeHash("senha123")),
        };

        public static User? ValidarUsuario(string usuario, string senha)
        {
            var hash = DataService.ComputeHash(senha);
            return Usuarios.FirstOrDefault(u => string.Equals(u.Login, usuario, StringComparison.OrdinalIgnoreCase) && u.SenhaHash == hash);
        }
    }
}
