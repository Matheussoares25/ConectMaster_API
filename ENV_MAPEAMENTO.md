# Mapeamento de Variáveis de Ambiente - ConectMaster API

> Documentação das variáveis de ambiente utilizadas pelo back-end .NET do sistema ConectMaster.
>
> Todas as variáveis abaixo são **exclusivas do back-end** e **não devem** ser expostas ao front-end (VITE_*).

---

## 📄 appsettings.json

O arquivo `ConectMaster/appsettings.json` contém as configurações estáticas da aplicação:

```json
{
  "Logging": { ... },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "host=localhost;port=5432;database=ConectMaster;username=postgres;password=root;"
  },
  "Jwt": {
    "Key": "Enxm457cHdQ4V5W4jVbZt&AHLHiobioF",
    "Issuer": "MinhaApi",
    "Audience": "MinhaApiClientes"
  },
  "AllowedOrigins": [ ... ],
  "Smtp": {
    "Host": "smtp.seudominio.com",
    "Port": 587,
    "Secure": false,
    "User": "suporte@seudominio.com",
    "Pass": "suasenha",
    "From": "suporte@seudominio.com"
  },
  "App": {
    "Name": "ConectMaster"
  }
}
```

---

## 🔑 Variáveis de Ambiente (Back-end)

As variáveis abaixo podem ser configuradas via **arquivo `.env`**, **`appsettings.Development.json`** ou **variáveis de ambiente do sistema/servidor**.

| Variável | Exemplo | Descrição | Obrigatório |
|----------|---------|-----------|-------------|
| `ConnectionStrings__DefaultConnection` | `host=localhost;port=5432;database=ConectMaster;username=postgres;password=root` | String de conexão com o banco PostgreSQL | ✅ Sim |
| `Jwt__Key` | `Enxm457cHdQ4V5W4jVbZt&AHLHiobioF` | Chave secreta para assinatura de tokens JWT | ✅ Sim |
| `Jwt__Issuer` | `MinhaApi` | Emissor do token JWT | ✅ Sim |
| `Jwt__Audience` | `MinhaApiClientes` | Destinatário do token JWT | ✅ Sim |
| `AllowedOrigins__0` | `https://conectmaster.vercel.app` | Origem permitida para CORS (índice 0) | ❌ Não |
| `AllowedOrigins__1` | `https://conectmaster-git-homolog.vercel.app` | Origem permitida para CORS (índice 1) | ❌ Não |
| `AllowedOrigins__2` | `http://localhost:5173` | Origem local para desenvolvimento | ❌ Não |
| `AllowedOrigins__3` | `http://localhost:8081` | Origem local alternativa | ❌ Não |
| `Smtp__Host` | `smtp.seudominio.com` | Servidor SMTP para envio de e-mails | ❌ Não¹ |
| `Smtp__Port` | `587` | Porta do servidor SMTP | ❌ Não¹ |
| `Smtp__Secure` | `false` | Usar SSL/TLS (true para porta 465) | ❌ Não¹ |
| `Smtp__User` | `suporte@seudominio.com` | Usuário de autenticação SMTP | ❌ Não¹ |
| `Smtp__Pass` | `suasenha` | Senha do usuário SMTP | ❌ Não¹ |
| `Smtp__From` | `suporte@seudominio.com` | Endereço de remetente dos e-mails | ❌ Não¹ |
| `App__Name` | `ConectMaster` | Nome da aplicação exibido nos e-mails | ❌ Não |

> ¹ Somente obrigatório se o envio de e-mails de suporte estiver ativo.

---

## 📁 Onde configurar

### Desenvolvimento local

Crie o arquivo `C:\Users\ti2\Documents\ConectMaster_API\ConectMaster\appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "host=localhost;port=5432;database=ConectMaster;username=postgres;password=root;"
  },
  "Jwt": {
    "Key": "SUA_CHAVE_SECRETA_AQUI",
    "Issuer": "MinhaApi",
    "Audience": "MinhaApiClientes"
  },
  "AllowedOrigins": [
    "http://localhost:5173",
    "http://localhost:8081"
  ],
  "Smtp": {
    "Host": "smtp.seudominio.com",
    "Port": 587,
    "Secure": false,
    "User": "suporte@seudominio.com",
    "Pass": "suasenha",
    "From": "suporte@seudominio.com"
  },
  "App": {
    "Name": "ConectMaster"
  }
}
```

### Produção (GitHub Actions / Servidor)

Use as configurações do servidor de hospedagem ou **GitHub Secrets** (Configurações do repositório → Settings → Secrets and variables → Actions):

| Nome do Secret | Valor |
|----------------|-------|
| `ConnectionStrings__DefaultConnection` | `host=...;password=...` |
| `Jwt__Key` | `sua_chave_jwt_super_secreta` |
| `Smtp__User` | `suporte@seudominio.com` |
| `Smtp__Pass` | `suasenha` |
| `Smtp__From` | `suporte@seudominio.com` |

---

## 🔒 Segurança

⚠️ **Nunca faça commit de arquivos contendo senhas reais.**  
Variáveis sensíveis (senha do banco, `Jwt__Key`, `Smtp__Pass`) devem ser injetadas via variáveis de ambiente do servidor ou GitHub Secrets, e **nunca** devem ficar versionadas no `appsettings.json`.

### Arquivos que devem estar no `.gitignore`:

```
appsettings.Development.json
appsettings.Production.json
*.env
.env
```

---

## 📋 Resumo do fluxo de e-mails

O back-end envia e-mails automaticamente nos seguintes eventos:

| Evento | Destinatário | Método |
|--------|--------------|--------|
| Abertura de chamado | E-mail do usuário | `EnviarConfirmacaoSuporteAsync` |
| TI responde o chamado | E-mail do usuário | `EnviarRespostaSuporteAsync` |
| Alteração de status | E-mail do usuário | `EnviarAlteracaoStatusSuporteAsync` |

Todos os e-mails usam as configurações de `Smtp__*` definidas acima.

---
