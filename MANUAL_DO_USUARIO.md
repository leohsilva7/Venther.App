# Manual do Usuário — Ecossistema Venther (Fase de Testes)

## 1. Boas-vindas e Objetivo do Teste

Bem-vindo(a) aos testes do **Venther**! O Venther é um sistema criado para acompanhar equipamentos de ar-condicionado à distância, avisando rapidamente quando algo sai do normal e organizando os atendimentos da equipe técnica.

Durante esta fase de testes, o seu papel é **usar o aplicativo no celular (como técnico em campo) e o painel no computador (como gestor no escritório)** para conferir se tudo funciona de forma simples, clara e sem travamentos no dia a dia.

---

## 2. Links de Acesso e Credenciais

Use os dados abaixo para entrar em cada parte do sistema:

| Perfil | Onde acessar | Link | Login | Senha |
| :--- | :--- | :--- | :--- | :--- |
| **Técnico (Campo)** | Aplicativo Android | [Baixar Aplicativo (Venther-v1.0.0.apk)](https://github.com/kayky-ctrl/Venther.App/releases/download/v1.0.0/Venther-v1.0.0.apk) | `rafael.martins@venther.com.br` | `Kay327001_` |
| **Gestor (Escritório)** | Painel Web (Computador) | [Acessar Painel Web](https://venther-web.vercel.app/) | `admin@gmail.com` | `Senai123_` |
| **Simulador de Falhas** | Navegador (Opcional) | [Abrir Simulador](https://simulador-placa-gagegre6bxgahadb.brazilsouth-01.azurewebsites.net/swagger/index.html) | *(Não precisa de login)* | *(Não precisa de senha)* |

> **Aviso Importante: Primeiro Acesso do Dia**
>
> Como esta é uma **fase de testes**, o sistema está funcionando em serviços gratuitos que entram em **modo de descanso** quando ficam algum tempo sem uso (por exemplo, de um dia para o outro).
>
> Por causa disso, na **primeira vez que você tentar fazer login no dia**, pode acontecer de o aplicativo ou o painel web demorar um pouco mais para carregar ou até mostrar um erro na primeira tentativa.
>
> **Isso é totalmente normal!** Basta aguardar alguns segundos e **tentar entrar novamente (umas 2 ou 3 vezes)** para "acordar" o sistema. Assim que ele acordar, o restante do uso volta a ficar rápido e normal. Na **versão final/oficial**, o sistema ficará ligado 24 horas por dia, sem esse tempo de espera.

---

## 3. Como Instalar o Aplicativo no Android (Passo a Passo)

1. Pelo celular Android, toque no link de download da tabela acima: `https://github.com/kayky-ctrl/Venther.App/releases/download/v1.0.0/Venther-v1.0.0.apk`.
2. Aguarde o arquivo `Venther-v1.0.0.apk` terminar de baixar e toque nele para abrir.
3. Se o celular mostrar um aviso de segurança pedindo permissão, toque em **Configurações** e ative a opção **Permitir desta fonte** (ou **Instalar de fontes desconhecidas**).
4. Volte e toque em **Instalar**.
5. Quando terminar, abra o aplicativo **Venther** e entre usando o login e a senha de **Técnico** da tabela acima *(lembre-se do aviso do primeiro acesso do dia caso demore na primeira tentativa)*.

---

## 4. Guia Rápido do Aplicativo (Técnico em Campo)

Na parte inferior da tela do aplicativo, você encontra três abas principais: **Início**, **Alertas** e **Chamados**.

### 4.1. Tela Inicial e Lista de Equipamentos (**Início**)
1. Ao entrar, você vê a lista de empresas/clientes atendidos. Toque em uma empresa para abrir os equipamentos dela.
2. Na lista de equipamentos, os aparelhos com problemas mais graves aparecem primeiro para facilitar a sua prioridade.
3. Use a **barra de busca** no topo para encontrar rapidamente um equipamento pelo nome ou código.

### 4.2. Painel ao Vivo e Gráficos
Ao tocar em um equipamento, você entra na tela de detalhes, que possui duas abas: **Telemetria Real** e **Histórico**.

Na aba **Telemetria Real**, você acompanha as **4 medições principais** em tempo real:
- **Temp Insuflamento**: temperatura do ar que está saindo do aparelho.
- **Temp Retorno**: temperatura do ar que está entrando no aparelho.
- **Linha de Gás**: pressão do gás refrigerante.
- **Delta P Evap.**: diferença de pressão na evaporadora (ajuda a perceber sujeira ou obstrução).

Logo abaixo das medições, o gráfico **Tendência Térmica** mostra a variação da temperatura ao longo do tempo. Você pode alternar a visualização entre **1h**, **12h** e **24h**.

### 4.3. Central de Alertas (**Alertas**)
- Mostra todos os avisos dos equipamentos já traduzidos para o português e agrupados para facilitar a leitura.
- Toque em um alerta para ver o que está acontecendo e qual equipamento precisa de atenção.

### 4.4. Ordens de Serviço (**Chamados**)
- Lista os atendimentos abertos para você acompanhar o andamento e registrar o serviço realizado.

### 4.5. Uso em Locais com Sinal Fraco
- Se você estiver em uma casa de máquinas ou local com internet fraca ou sem sinal, o aplicativo continua exibindo os últimos dados carregados e salva suas ações para sincronizar assim que a conexão voltar.

---

## 5. Guia Rápido do Painel Web (Gestor no Escritório)

Acesse `https://venther-web.vercel.app/` pelo navegador do computador e entre com o login de **Admin** *(se for o primeiro acesso do dia e demorar ou falhar na primeira tentativa, aguarde alguns segundos e tente novamente, conforme o aviso acima)*. No menu lateral esquerdo, você encontra:

- **Dashboard**: visão geral da operação em tempo real, com mapa da frota, indicadores principais e alertas recentes.
- **Clientes & Frota**: onde você cadastra e gerencia clientes, locais de instalação e as placas/equipamentos vinculados a cada um.
- **Central de Alertas**: lista completa de alertas para acompanhar, filtrar por gravidade e registrar atendimentos.
- **Relatórios**: consulta de histórico dos aparelhos por região ou cliente, com opção de visualizar o relatório completo e gerar/exportar o documento em **PDF**.
- **Funcionarios**: gerenciamento da equipe e dos acessos ao sistema.

---

## 6. Guia Opcional: Como Simular Falhas no Ar-Condicionado

Como você pode testar o sistema sem estar na frente de um aparelho físico, preparamos um **Simulador de Placa** no navegador. Com ele, você pode provocar uma falha em uma placa virtual e ver o alerta aparecer na hora no Aplicativo e no Painel Web.

### 6.1. Placas Virtuais Já Cadastradas
Escolha e copie um dos códigos abaixo para usar nos testes:
1. `7e4e74c2-c839-43fa-8a3c-2ef8e4bb3205`
2. `66e30db2-e45b-4d2d-83b1-62e258230adf`
3. `36d27e3d-6c0f-4c63-afc0-a63bb4cd3ebd`
4. `4190a3f0-4c7d-4eeb-9d4f-e1712ab767be`

### 6.2. Como Consultar a Lista Atualizada de Placas
1. Abra o link do Simulador: `https://simulador-placa-gagegre6bxgahadb.brazilsouth-01.azurewebsites.net/swagger/index.html`.
2. Clique na faixa azul escrita **`GET /api/Simulator/devices`**.
3. Clique no botão **`Try it out`** (no canto direito).
4. Clique no botão azul **`Execute`**.
5. Logo abaixo, na área de resposta, aparecerá a lista com os códigos de todas as placas disponíveis no momento.

### 6.3. Como Simular uma Falha (Passo a Passo)
1. Na mesma página do Simulador, procure e clique na faixa verde escrita **`POST /api/Simulator/{deviceId}/preset/{presetName}`**.
2. Clique no botão **`Try it out`**.
3. No campo **`deviceId`**, cole o código de uma das placas virtuais (por exemplo: `7e4e74c2-c839-43fa-8a3c-2ef8e4bb3205`).
4. No campo **`presetName`**, digite exatamente um dos cenários abaixo (em letras maiúsculas):
   - `GAS_LEAK` — Simula falta de gás refrigerante.
   - `HIGH_PRESSURE` — Simula sobrecarga de alta pressão.
   - `DIRTY_FILTER` — Simula filtro de ar muito sujo / obstruído.
   - `DIRTY_CONDENSER` — Simula condensadora obstruída ou ventilador fraco.
   - `FREEZING` — Simula risco de congelamento da serpentina.
   - `COMPRESSOR_FAIL` — Simula falha mecânica do compressor.
   - `UNDER_VOLTAGE` — Simula queda de tensão na rede elétrica.
   - `POWER_OUTAGE` — Simula falta total de energia.
5. Clique no botão azul **`Execute`** e aguarde alguns segundos. O alerta aparecerá no Aplicativo e no Painel Web!
6. **Para voltar ao normal:** repita os passos acima usando a mesma placa em `deviceId` e digitando **`NORMAL`** no campo `presetName`, depois clique em **`Execute`**.

---

## 7. O Que Observar e Como Reportar Problemas

Durante os seus testes, observe se:
- [ ] O login funcionou normalmente no aplicativo e no painel web.
- [ ] Os números de temperatura e pressão atualizam sem demora.
- [ ] Ao simular uma falha, o alerta aparece traduzido em português no aplicativo e no painel web.
- [ ] Ao voltar para `NORMAL` no simulador, o equipamento volta ao estado normal.
- [ ] Os filtros, buscas e a geração de relatório em PDF funcionam sem erros.

### Encontrou algum erro ou tem uma sugestão?
Tire um **print da tela** (ou grave um vídeo curto) e envie junto com uma breve explicação do que você estava tentando fazer para:
- **WhatsApp / Contato da Equipe Venther:** `*(Insira aqui o número ou link do grupo de testes)*`

Obrigado por ajudar a construir o **Venther**!
