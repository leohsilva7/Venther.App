using System;
using System.Collections.Generic;
using Venther.App.Models;

namespace Venther.App.Helpers;

public record AlertCatalogEntry(
    string Title,
    string Description,
    string RecommendedAction,
    AlertSeverity Severity = AlertSeverity.Critical);

public static class AlertCatalog
{
    private static readonly Dictionary<string, AlertCatalogEntry> Catalog = new(StringComparer.OrdinalIgnoreCase)
    {
        ["NORMAL"] = new(
            "Operação Normal",
            "Equipamento operando dentro dos parâmetros esperados.",
            "Nenhuma ação necessária.",
            AlertSeverity.Warning),
        ["GAS_LEAK"] = new(
            "Vazamento de Gás Refrigerante",
            "Queda acentuada na pressão de sucção indicando perda de fluido.",
            "Inspecionar tubulações e conexões com detector, reparar vazamento e recarregar o fluido.",
            AlertSeverity.Critical),
        ["LOW_GAS_PRESSURE"] = new(
            "Vazamento de Gás Refrigerante",
            "Queda acentuada na pressão de sucção indicando perda de fluido.",
            "Inspecionar tubulações e conexões com detector, reparar vazamento e recarregar o fluido.",
            AlertSeverity.Critical),
        ["HIGH_PRESSURE"] = new(
            "Alta Pressão no Sistema",
            "Pressão da linha acima do limite seguro de operação.",
            "Verificar ventilador da condensadora, excesso de carga de gás ou obstrução na linha.",
            AlertSeverity.Critical),
        ["HIGH_PRESSURE_CUTOUT"] = new(
            "Alta Pressão no Sistema",
            "Pressão da linha acima do limite seguro de operação.",
            "Verificar ventilador da condensadora, excesso de carga de gás ou obstrução na linha.",
            AlertSeverity.Critical),
        ["DIRTY_FILTER"] = new(
            "Filtro de Ar Sujo / Obstruído",
            "Diferencial de pressão elevado na evaporadora por restrição de ar.",
            "Realizar limpeza ou substituição imediata dos filtros de ar.",
            AlertSeverity.Warning),
        ["AIR_RESTRICTION_EVAPORATOR"] = new(
            "Filtro de Ar Sujo / Obstruído",
            "Diferencial de pressão elevado na evaporadora por restrição de ar.",
            "Realizar limpeza ou substituição imediata dos filtros de ar.",
            AlertSeverity.Warning),
        ["DIRTY_CONDENSER"] = new(
            "Condensadora Suja / Obstruída",
            "Troca térmica comprometida na unidade externa elevando a temperatura.",
            "Efetuar limpeza da serpentina da condensadora e verificar obstruções no fluxo de ar.",
            AlertSeverity.Warning),
        ["FREEZING"] = new(
            "Risco de Congelamento",
            "Temperatura da serpentina abaixo do limite seguro com risco de bloqueio por gelo.",
            "Verificar fluxo de ar, limpeza do filtro/evaporadora e carga de fluido refrigerante.",
            AlertSeverity.Critical),
        ["FREEZING_RISK"] = new(
            "Risco de Congelamento",
            "Temperatura da serpentina abaixo do limite seguro com risco de bloqueio por gelo.",
            "Verificar fluxo de ar, limpeza do filtro/evaporadora e carga de fluido refrigerante.",
            AlertSeverity.Critical),
        ["COMPRESSOR_FAIL"] = new(
            "Falha no Compressor",
            "Compressor não partiu ou desarmou por proteção térmica/elétrica.",
            "Testar bobinas, capacitor, contatora e corrente de trabalho do compressor.",
            AlertSeverity.Critical),
        ["COMPRESSOR_FAILURE"] = new(
            "Falha no Compressor",
            "Compressor não partiu ou desarmou por proteção térmica/elétrica.",
            "Testar bobinas, capacitor, contatora e corrente de trabalho do compressor.",
            AlertSeverity.Critical),
        ["UNDER_VOLTAGE"] = new(
            "Subtensão Elétrica",
            "Tensão de alimentação abaixo do nível nominal suportado.",
            "Medir tensão nas fases de entrada e verificar estabilidade da rede elétrica.",
            AlertSeverity.Warning),
        ["POWER_OUTAGE"] = new(
            "Queda de Energia",
            "Interrupção no fornecimento de energia elétrica para o equipamento.",
            "Verificar quadro geral, disjuntores e retorno da energia antes de religar.",
            AlertSeverity.Critical),
        ["NO_VOLTAGE"] = new(
            "Ausência de Tensão",
            "Circuito de comando ou potência sem leitura de tensão elétrica.",
            "Checar disjuntor dedicado, fusíveis, contatora e bornes de alimentação da placa.",
            AlertSeverity.Critical),
        ["POWER_SUPPLY_FAULT"] = new(
            "Falha de Alimentação Elétrica",
            "Tensão de alimentação fora da faixa nominal.",
            "Verificar disjuntores, contatores, bornes e estabilidade da rede elétrica.",
            AlertSeverity.Critical),
        ["OUTDOOR_EXTREME"] = new(
            "Temperatura Externa Extrema",
            "Ambiente externo operando em condição térmica severa.",
            "Monitorar rendimento térmico e verificar ventilação ao redor da condensadora.",
            AlertSeverity.Warning),
        ["OUTDOOR_TEMPERATURE_OUT_OF_BOUNDS"] = new(
            "Temp. Externa Fora dos Limites",
            "Leitura externa fora da faixa operacional esperada ou falha no sensor.",
            "Conferir temperatura ambiente e testar resistência/conexão do sensor NTC externo.",
            AlertSeverity.Warning),
        ["OFFLINE"] = new(
            "Equipamento Offline",
            "A placa controladora deixou de enviar pacotes de telemetria.",
            "Verificar alimentação elétrica da placa IoT, sinal Wi-Fi e roteador local.",
            AlertSeverity.Warning)
    };

    public static AlertCatalogEntry Resolve(string? rawCode)
    {
        if (string.IsNullOrWhiteSpace(rawCode))
        {
            return new AlertCatalogEntry(
                "Alerta Operacional",
                "Anomalia operacional detectada pelo monitoramento contínuo.",
                "Inspecionar o equipamento no local e verificar os parâmetros de telemetria.",
                AlertSeverity.Warning);
        }

        var key = rawCode.Trim().ToUpperInvariant();
        if (Catalog.TryGetValue(key, out var entry))
            return entry;

        var formatted = key.Replace('_', ' ').ToLowerInvariant();
        if (formatted.Length > 0)
            formatted = char.ToUpper(formatted[0]) + formatted[1..];

        return new AlertCatalogEntry(
            formatted,
            $"Ocorrência registrada pelo sensor ({key}).",
            "Verificar as leituras em tempo real do equipamento e inspecionar os componentes relacionados.",
            AlertSeverity.Warning);
    }
}
