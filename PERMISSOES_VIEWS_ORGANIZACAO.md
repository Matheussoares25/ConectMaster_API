# Organização de Views e Permissões - ConectMaster API

## Resumo

As Views e Permissões foram reorganizadas em **grupos temáticos** e **ordem alfabética** dentro de cada grupo, facilitando manutenção e localização.

---

## 📋 Views Organizadas

### 1️⃣ CHAMADOS TI
- `Id = 1, Name = "visual.abrirchamado"`
- `Id = 2, Name = "visual.historicochamados"`
- `Id = 9, Name = "visual.logs"`

### 2️⃣ CHAMADOS COMPRAS
- `Id = 15, Name = "visual.abrirchamadocompras"`
- `Id = 16, Name = "visual.historicochamadocompras"`
- `Id = 17, Name = "visual.historicostandby"`

### 3️⃣ CONFIGURAÇÕES E ADMIN
- `Id = 3, Name = "visual.ordemservico"`
- `Id = 4, Name = "visual.painelcontrole"`
- `Id = 5, Name = "visual.abriruber"`
- `Id = 6, Name = "visual.geralusuarios"`
- `Id = 7, Name = "visual.permissoes"`
- `Id = 8, Name = "visual.relatorios"`
- `Id = 10, Name = "visual.configuracoes"`
- `Id = 11, Name = "visual.servicosgeral"`
- `Id = 13, Name = "visual.estoques"`
- `Id = 14, Name = "visual.departamentos"`

### 4️⃣ PORTARIA E ACESSOS
- `Id = 12, Name = "visual.portaria"`
- `Id = 31, Name = "visual.portaria"` (duplicado)

### 5️⃣ CADASTROS
- `Id = 33, Name = "visual.cadastroemail"`
- `Id = 34, Name = "visual.listaemails"`
- `Id = 35, Name = "visual.cadastrodpmovel"`
- `Id = 36, Name = "visual.listadpmovel"`
- `Id = 32, Name = "visual.dpmoveis"`

### 6️⃣ DEPARTAMENTOS (Acesso por Visão)
- `Id = 18, Name = "visual.adm"`
- `Id = 19, Name = "visual.compras"`
- `Id = 20, Name = "visual.ti"`
- `Id = 21, Name = "visual.sgdt"`
- `Id = 22, Name = "visual.representantes"`
- `Id = 23, Name = "visual.comercial"`
- `Id = 24, Name = "visual.im"`
- `Id = 25, Name = "visual.limpeza"`
- `Id = 26, Name = "visual.qualidade"`
- `Id = 27, Name = "visual.pcp"`
- `Id = 28, Name = "visual.fatum"`
- `Id = 29, Name = "visual.expedicao"`
- `Id = 30, Name = "visual.estoque"`

---

## 🔐 Permissões Organizadas

### 1️⃣ ACESSOS
- `Id = 46, Name = "Visualizar acessos"`

### 2️⃣ CHAMADOS COMPRAS
- `Id = 30, Name = "Abrir chamado Compras"`
- `Id = 32, Name = "Editar chamados Compras"`
- `Id = 31, Name = "Visualizar chamados Compras"`
- `Id = 33, Name = "Apagar chamados Compras"`
- `Id = 34, Name = "Aprovar chamados e cotacao Compras"`

### 2️⃣A COMERCIAL
- `Id = 50, Name = "Visualizar formulários representantes"`
- `Id = 51, Name = "Criar formulários representantes"`
- `Id = 52, Name = "Editar formulários representantes"`
- `Id = 53, Name = "Apagar formulários representantes"`

### 3️⃣ CHAMADOS TI
- `Id = 1, Name = "Visualizar chamados"`
- `Id = 2, Name = "Criar chamados"`
- `Id = 3, Name = "Editar chamados"`
- `Id = 4, Name = "Apagar chamados"`

### 4️⃣ DEPARTAMENTOS
- `Id = 26, Name = "Visualizar departamentos"`
- `Id = 27, Name = "Criar departamentos"`
- `Id = 28, Name = "Editar departamentos"`
- `Id = 29, Name = "Apagar departamentos"`

### 5️⃣ DP MOVEIS
- `Id = 42, Name = "Visualizar DpMoveis"`
- `Id = 43, Name = "Criar DpMoveis"`
- `Id = 44, Name = "Editar DpMoveis"`
- `Id = 45, Name = "Apagar DpMoveis"`

### 6️⃣ EMAILS
- `Id = 38, Name = "Visualizar emails"`
- `Id = 39, Name = "Criar emails"`
- `Id = 40, Name = "Editar emails"`
- `Id = 41, Name = "Apagar emails"`

### 7️⃣ ESTOQUES
- `Id = 25, Name = "Visualizar estoques"`
- `Id = 47, Name = "Visualizar itens estoque"`

### 8️⃣ LOGS
- `Id = 48, Name = "Visualizar logs"`

### 9️⃣ PERMISSÕES
- `Id = 5, Name = "Visualizar permissoes"`
- `Id = 6, Name = "Criar permissoes"`
- `Id = 7, Name = "Editar permissoes"`
- `Id = 8, Name = "Apagar permissoes"`

### 🔟 PERFIS
- `Id = 9, Name = "Visualizar perfis"`
- `Id = 10, Name = "Criar perfis"`
- `Id = 11, Name = "Editar perfis"`
- `Id = 12, Name = "Apagar perfis"`

### 1️⃣1️⃣ PERFIL PERMISSÕES
- `Id = 49, Name = "Criar formularios"`

### 1️⃣2️⃣ PERFIL VIEWS
- `Id = 17, Name = "Visualizar perfilviews"`
- `Id = 18, Name = "Criar usuarioviews"`
- `Id = 19, Name = "Apagar perfilviews"`
- `Id = 20, Name = "Apagar usuarioviws"`

### 1️⃣3️⃣ SERVIÇOS
- `Id = 22, Name = "Criar servico"`
- `Id = 23, Name = "Visualizar servicos"`
- `Id = 24, Name = "Autorizar ou Negar OS"`

### 1️⃣4️⃣ USUÁRIOS
- `Id = 13, Name = "Visualizar usuarios"`
- `Id = 14, Name = "Criar Usuario"`
- `Id = 15, Name = "Editar usuarios"`
- `Id = 16, Name = "Apagar usuarios"`

### 1️⃣5️⃣ VEÍCULOS
- `Id = 35, Name = "Inserir veiculo"`
- `Id = 36, Name = "Editar veiculo"`
- `Id = 37, Name = "Apagar veiculo"`

### 1️⃣6️⃣ VIEWS
- `Id = 21, Name = "Visualizar views"`

---

## ✨ Padrão Utilizado

Cada grupo de permissões segue o padrão **CRUD**:
1. **Visualizar** (Read)
2. **Criar** (Create)
3. **Editar** (Update)
4. **Apagar** (Delete)

Dentro de cada grupo, as permissões estão em **ordem alfabética**.

---

## 📝 Notas
- Total de **53 permissões** organizadas
- Total de **36 views** organizadas
- Todas as permissões estão vinculadas ao perfil **Administrador**
- O arquivo foi atualizado em: `Bancodedados/AppDbContext.cs`

