# 📱 Venther.App — Aplicativo Mobile do Técnico de Climatização (HVAC)

[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/apps/maui)
[![Android](https://img.shields.io/badge/Platform-Android%20(API%2021%2B)-3DDC84?logo=android&logoColor=white)](https://developer.android.com/)
[![SignalR](https://img.shields.io/badge/SignalR-Real--Time-orange?logo=signalr)](https://dotnet.microsoft.com/apps/aspnet/signalr)
[![Release](https://img.shields.io/badge/Release-v1.0.0-blue?logo=github)](https://github.com/kayky-ctrl/Venther.App/releases/latest)

O **Venther.App** é o aplicativo móvel oficial do ecossistema **Venther**, desenvolvido em **.NET MAUI (C# / XAML)** para dispositivos Android. Projetado para técnicos e engenheiros de climatização (HVAC) em campo, permite o monitoramento contínuo por empresa e equipamento, recebimento instantâneo de alertas traduzidos e atendimento a ordens de serviço.

---

## 📲 Download e Instalação (APK)

1. Acesse a aba **[Releases do GitHub](https://github.com/kayky-ctrl/Venther.App/releases/latest)**.
2. Baixe o arquivo `.apk` da versão **`v1.0.0`** diretamente no seu dispositivo Android.
3. Autorize a instalação de fontes desconhecidas quando solicitado e abra o aplicativo.

---

## 📑 Sumário

- [1. Visão Geral e Arquitetura](#1-visão-geral-e-arquitetura)
- [2. Stack Tecnológica e Dependências](#2-stack-tecnológica-e-dependências)
- [3. Estrutura de Pastas do Projeto](#3-estrutura-de-pastas-do-projeto)
- [4. Configuração de Rede (`ApiConfig.cs`)](#4-configuração-de-rede-apiconfigcs)
- [5. Build, Publish e Testes (Debug / Release / ADB)](#5-build-publish-e-testes-debug--release--adb)
- [6. Principais Funcionalidades](#6-principais-funcionalidades)
- [7. Mapa de Integração (REST e SignalR)](#7-mapa-de-integração-rest-e-signalr)

---

## 1. Visão Geral e Arquitetura

```mermaid
flowchart LR
    A["AcBoardSimulator.Api / ESP32"] -->|"MQTT (TLS:8883)"| B("HiveMQ Cloud Broker")
    B -->|"Ingestão MQTT"| C["Venther.Api (Azure / :5084)"]
    C -->|"EF Core / SQL Server"| D[("VentherDb")]
    C -->|"REST + SignalR (/hubs/telemetry)"| E["Venther.App (Android)"]
```

- **MVVM Reativo:** `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) com compilação XAML nativa (`SourceGen`).
- **Tempo Real:** SignalR (`/hubs/telemetry`) com assinatura automática de placas pós-conexão e notificações locais (`Plugin.LocalNotification`).
- **Autenticação:** `AuthHeaderHandler` injeta `Authorization: Bearer <token>` armazenado no `SecureStorage`.

---

## 2. Stack Tecnológica e Dependências (`Venther.App.csproj`)

| Pacote NuGet | Versão | Responsabilidade |
| :--- | :--- | :--- |
| **`Microsoft.Maui.Core`** | `10.0.20` | Core do framework .NET MAUI |
| **`Microsoft.Maui.Controls`** | `$(MauiVersion)` | Controles, layouts e navegação Shell |
| **`CommunityToolkit.Mvvm`** | `8.4.2` | Infraestrutura MVVM |
| **`CommunityToolkit.Maui`** | `10.0.0` | Popups, behaviors e utilitários nativos |
| **`Microsoft.AspNetCore.SignalR.Client`** | `11.0.0` | Cliente WebSocket/SignalR em tempo real |
| **`Plugin.LocalNotification`** | `14.2.0` | Notificações locais no Android (falhas e O.S.) |
| **`Microsoft.Extensions.Http`** | `10.0.0` | `IHttpClientFactory` e handlers HTTP |

---

## 3. Estrutura de Pastas do Projeto

```text
Venther.App/
├── App.xaml / App.xaml.cs                  # Estilos globais e inicialização
├── AppShell.xaml / AppShell.xaml.cs        # TabBar (Início, Alertas, Chamados) e rotas Shell
├── MauiProgram.cs                          # Container DI, HttpClient e manipuladores globais
├── Controls/                               # AlertCard, AppHeader, DeviceCard, MetricCard, StatusBadge
├── Converters/                             # Value Converters XAML
├── Helpers/
│   ├── AlertCatalog.cs                     # Tradução de códigos de falha e ações recomendadas (PT-BR)
│   ├── ApiConfig.cs                        # URLs da API/Simulador (Debug local vs Release Azure)
│   ├── Routes.cs                           # Constantes de rotas Shell
│   └── TrendChartDrawable.cs               # Gráfico vetorial de tendência térmica
├── Models/
│   ├── AlertItem.cs                        # Alerta com código, descrição, ação e contagem agrupada
│   ├── CompanyGroup.cs                     # Agrupamento de placas por empresa com KPIs
│   ├── Device.cs                           # Equipamento observável
│   └── WorkOrder.cs                        # Ordem de serviço
├── Platforms/Android/                      # AndroidManifest.xml, network_security_config.xml, MainActivity
├── Services/                               # ApiClient, AuthService, DeviceService, AlertService,
│                                           # WorkOrderService, TelemetryHubService, NotificationService
├── ViewModels/
│   ├── HomeViewModel.cs                    # Nível 1: Empresas e KPIs
│   ├── CompanyDevicesViewModel.cs          # Nível 2: Dispositivos paginados da empresa
│   ├── DeviceDetailViewModel.cs            # Telemetria ao vivo e histórico mensal
│   ├── AlertsViewModel.cs                  # Alertas agrupados + SignalR
│   ├── AlertDetailViewModel.cs             # Detalhes traduzidos e ação recomendada
│   └── WorkOrdersViewModel.cs              # Gestão de O.S.
└── Views/
    ├── Alerts/                             # AlertsPage.xaml, AlertDetailPage.xaml
    ├── Auth/                               # LoginPage, ForgotPasswordPage, ResetPasswordPage
    ├── Devices/                            # DeviceDetailPage, RegisterDevicePage
    ├── Home/                               # HomePage.xaml, CompanyDevicesPage.xaml
    └── WorkOrders/                         # WorkOrdersPage, WorkOrderDetailPage
```

---

## 4. Configuração de Rede (`ApiConfig.cs`)

Em [Helpers/ApiConfig.cs](file:///C:/Users/49207297825/Source/repos/Venther.App/Helpers/ApiConfig.cs):
- **Modo `Release` (`#else`):** Aponta automaticamente para a Azure (`https://venther-api-dsd3c5h4gjgzbues.brazilsouth-01.azurewebsites.net`) e limpa qualquer cache antigo de `localhost`/`10.0.2.2` salvo no `Preferences`.
- **Modo `Debug` (`#if DEBUG`):** Aponta para `http://localhost:5084` (ideal para túnel USB `adb reverse`).
- **Atalho Oculto:** Na tela de login (`LoginPage`), toque **5 vezes na logo da Venther** (ou pressione e segure) para alterar dinamicamente a URL da API.

---

## 5. Build, Publish e Testes (Debug / Release / ADB)

```powershell
# Localizar adb.exe automaticamente no Windows
$adb = Get-ChildItem "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
if (-not $adb) { $adb = "adb" }

# Túnel USB para desenvolvimento local (Debug)
& $adb reverse tcp:5084 tcp:5084

# Executar em Debug no celular conectado
dotnet run --project Venther.App\Venther.App.csproj -f net10.0-android

# Publicar APK em Release
dotnet publish Venther.App\Venther.App.csproj -c Release -f net10.0-android
```

---

## 6. Principais Funcionalidades

- **Dashboard por Empresas & KPIs (`HomePage`):** Agrupa os equipamentos por Empresa/Cliente com mini-cards de resumo (**Empresas**, **Operacionais**, **Com Alerta**), filtro interativo e busca por empresa ou dispositivo.
- **Lista de Dispositivos da Empresa (`CompanyDevicesPage`):** Ordenação automática por gravidade (`Crítico` > `Atenção` > `Normal` > `Offline`), busca multi-campo com debounce de 250ms (nome, local ou MAC sem acentos), chips de filtro com contagem e paginação incremental em lotes de **15 itens**.
- **Detalhes do Equipamento (`DeviceDetailPage`):** Leituras ao vivo de Temp. Insuflamento, Temp. Retorno, Linha de Gás (`PSI` / `°C`) e Delta P Evaporador (`Pa`), gráfico de tendência e fallback automático para `/api/boards/{id}/logs`.
- **Central de Alertas Inteligente (`AlertsPage` & `AlertDetailPage`):** Tradução automática de códigos de falha (`LOW_GAS_PRESSURE`, `FREEZING_RISK`, etc.) para Português com ação recomendada (`AlertCatalog`), agrupamento de alertas repetidos por dispositivo/código (`2x`, `3x`) e tela dedicada de detalhes com reconhecimento e atalho para o dispositivo.
- **Ordens de Serviço & Notificações:** Recebimento em tempo real via SignalR (`MaintenanceRequestCreated` e `FaultRaised`) com notificação local no Android e conclusão de chamados via `PUT /api/maintence_requests/{id}`.

---

## 7. Mapa de Integração (REST e SignalR)

- **REST (`Venther.Api`):** `/api/auth/login`, `/api/auth/forgot-password`, `/api/auth/reset-password`, `/api/boards`, `/api/boards/{id}`, `/api/boards/{id}/logs`, `/api/failures`, `/api/maintence_requests`.
- **SignalR (`/hubs/telemetry`):** `SubscribeToBoards`, `UnsubscribeFromBoards`, `TelemetryUpdated` (incluindo `activeFault`), `FaultRaised` e `MaintenanceRequestCreated`.
