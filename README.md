# 🎮 Games API - AWS App Runner (Referência)

---

## 🎯 Objetivo

Deployar uma ASP.NET Core Minimal API no **AWS App Runner** usando uma imagem Docker do ECR com deploy automático a cada novo push.

---

## 🏗️ O que é AWS App Runner?

Serviço totalmente gerenciado para containers — mais simples que ECS Fargate, pois AWS gerencia automaticamente:
- Load Balancing
- Auto Scaling
- SSL/HTTPS
- Health Checks

| Serviço | Complexidade | Gerenciamento |
|---------|-------------|---------------|
| EC2 | Alta | Você gerencia tudo |
| ECS Fargate | Média | AWS gerencia infraestrutura |
| **App Runner** | **Baixa** | **AWS gerencia tudo** |

---

## 📁 API

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var games = new[] { "Call of Duty", "Free Fire", "Doom", "Half Life", "Apex Legends" };

app.MapGet("/", () => "Hello World!");
app.MapGet("/api/games", () => games);

app.Run();
```

---

## 🚀 Processo de Deploy (quando disponível)

### 1. Build e Push para ECR

```bash
cd src/GamesAPI

aws ecr get-login-password --region us-east-1 | \
  sudo docker login --username AWS --password-stdin \
  <account-id>.dkr.ecr.us-east-1.amazonaws.com

sudo docker build -t gamesapi -f Dockerfile ../../
sudo docker tag gamesapi:latest <account-id>.dkr.ecr.us-east-1.amazonaws.com/gamesapi:latest
sudo docker push <account-id>.dkr.ecr.us-east-1.amazonaws.com/gamesapi:latest
```

### 2. Criar App Runner Service

**Console AWS → App Runner → Create service**
- Source: **Container registry → Amazon ECR**
- Image: `gamesapi:latest`
- Deployment trigger: **Automatic** (redeploy a cada novo push)
- ECR access role: Create new service role
- Port: `8080`
- CPU: 1 vCPU / Memory: 2 GB

### 3. Testar

Após ~3 minutos, App Runner gera uma URL HTTPS pública automaticamente:
```
https://xxxxxxxxxx.us-east-1.awsapprunner.com/api/games
```

---

## 🔑 Pontos-Chave

- **Deploy automático** — novo push na imagem ECR → App Runner redeploya automaticamente
- **HTTPS incluso** — certificado SSL gerenciado pela AWS
- **Zero downtime** — containers antigos só são removidos após os novos estarem healthy

