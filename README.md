# 📦 EstoqueApp - Sistema Profissional de Gestão de Estoque

Um sistema completo de gestão de estoque desenvolvido em C# .NET 8.0 com Windows Forms, projetado para pequenas e médias empresas.

## ✨ Funcionalidades

### 🏠 Dashboard Interativo
- **Gráficos visuais** de distribuição de produtos por categoria
- **Análise de valor** total do estoque por categoria
- **Alertas automáticos** para produtos com estoque baixo
- **Resumo executivo** com métricas importantes

### 📊 Gestão de Produtos
- **Cadastro completo** com código, nome, categoria, quantidade e preço
- **Códigos únicos** gerados automaticamente para cada produto
- **Busca avançada** por nome, categoria ou código
- **Controle de estoque** em tempo real
- **Histórico de alterações** com usuário e data

### 👥 Gestão de Fornecedores
- **Cadastro de fornecedores** com dados completos
- **Integração com compras** e reposições
- **Histórico de transações** por fornecedor

### 💰 Controle de Compras e Vendas
- **Registro de compras** com fornecedor e preço
- **Controle de vendas** com baixa automática no estoque
- **Relatórios detalhados** de movimentação

### 👤 Sistema de Usuários
- **Autenticação segura** com hash de senhas
- **Controle de acesso** por usuário
- **Auditoria completa** de todas as operações

### 📈 Relatórios e Análises
- **Relatórios em PDF** com gráficos e tabelas
- **Exportação de dados** para análise externa
- **Filtros avançados** por período e categoria

### 🎨 Interface Moderna
- **Design profissional** com tema claro/escuro
- **Interface intuitiva** e responsiva
- **Navegação fluida** entre módulos

## 🚀 Tecnologias Utilizadas

- **C# .NET 8.0** - Linguagem principal
- **Windows Forms** - Interface gráfica
- **SQLite** - Banco de dados local
- **System.Windows.Forms.DataVisualization** - Gráficos
- **PdfSharpCore** - Geração de PDFs

## 📋 Pré-requisitos

- Windows 10 ou superior
- .NET 8.0 SDK instalado
- Visual Studio 2022 ou VS Code

## 🛠️ Como executar

### Opção 1: Via linha de comando
```bash
cd EstoqueApp
dotnet run
```

### Opção 2: Via Visual Studio
1. Abra o arquivo `EstoqueApp.csproj`
2. Pressione F5 para executar em modo debug

## 📁 Estrutura do Projeto

```
EstoqueApp/
├── Program.cs              # Código principal da aplicação
├── EstoqueApp.csproj       # Configuração do projeto
├── data/                   # Banco de dados SQLite
└── README.md              # Esta documentação
```

## 🔐 Usuários Padrão

- **Administrador**: login `admin`, senha `1234`
- **Operador**: login `estoque`, senha `senha123`

## 📊 Funcionalidades Técnicas

- **Persistência completa** em SQLite
- **Transações ACID** para integridade de dados
- **Migrações automáticas** de banco de dados
- **Tratamento de erros** robusto
- **Arquitetura modular** e extensível
- **Código limpo** e bem documentado

## 🎯 Casos de Uso

- **Lojas de varejo** - Controle de produtos e vendas
- **Oficinas** - Gestão de peças e materiais
- **Depósitos** - Controle de inventário
- **Empresas de distribuição** - Gestão de fornecedores e compras

## 📈 Roadmap

- [ ] Interface web responsiva
- [ ] API REST para integração
- [ ] Aplicativo móvel
- [ ] Relatórios avançados com BI
- [ ] Integração com sistemas ERP
- [ ] Suporte a múltiplos idiomas

## 🤝 Contribuição

Contribuições são bem-vindas! Sinta-se à vontade para:

- Reportar bugs
- Sugerir novas funcionalidades
- Enviar pull requests
- Melhorar a documentação

## 📄 Licença

Este projeto é distribuído sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

## 👨‍💻 Autor Felipe Mesquita

Desenvolvido para demonstrar habilidades em desenvolvimento C# e Windows Forms.

---

⭐ **Se este projeto foi útil, dê uma estrela no GitHub!**
