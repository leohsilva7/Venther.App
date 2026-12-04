using System;
using System.Collections.Generic;

namespace Venther.App.Helpers;

public record AlertCatalogEntry(string Title, string Description, string RecommendedAction);

public static class AlertCatalog
{
    private static readonly Dictionary<string, AlertCatalogEntry> Catalog = new(StringComparer.OrdinalIgnoreCase)
    {
        ["LOW_GAS_PRESSURE"] = new(
            "Baixa Pressão de Gás",
            "A pressão na linha de sucção caiu abaixo do limite operacional seguro, indicando possível vazamento de fluido refrigerante.",
            "Inspecionar tubulações, válvulas e conexões com detector de vazamento, corrigir o ponto de fuga e realizar recarga de gás."),
        ["HIGH_PRESSURE_CUTOUT"] = new(
            "Alta Pressão na Linha",
            "A pressão de descarga ultrapassou o limite máximo, acionando a proteção do sistema.",
            "Verificar obstrução na condensadora, funcionamento do ventilador externo e excesso de fluido refrigerante."),
        ["FREEZING_RISK"] = new(
            "Risco de Congelamento",
            "A temperatura de insuflamento ou da serpentina evaporadora está próxima ou abaixo de 0°C.",
            "Checar fluxo de ar, limpeza dos filtros, ventilador interno e carga de refrigerante."),
        ["AIR_RESTRICTION_EVAPORATOR"] = new(
            "Filtro de Ar Obstruído",
            "Queda de pressão elevada no evaporador indicando restrição severa de fluxo de ar.",
            "Realizar limpeza ou substituição imediata dos filtros de ar e verificar a serpentina evaporadora."),
        ["DIRTY_CONDENSER"] = new(
            "Condensadora Suja",
            "Troca térmica comprometida na unidade condensadora, elevando a temperatura de condensação.",
            "Efetuar lavagem química/mecânica da serpentina externa e desobstruir a passagem de ar."),
        ["COMPRESSOR_FAILURE"] = new(
            "Falha no Compressor",
            "Anomalia elétrica ou mecânica detectada no acionamento do compressor.",
            "Medir corrente, resistência dos enrolamentos, capacitor/inversor e verificar proteções térmicas."),
        ["POWER_SUPPLY_FAULT"] = new(
            "Falha de Alimentação Elétrica",
            "Tensão de alimentação fora da faixa nominal (subtensão, sobretensão ou falta de fase).",
            "Verificar disjuntores, contatores, bornes de alimentação e estabilidade da rede elétrica local."),
        ["OUTDOOR_TEMPERATURE_OUT_OF_BOUNDS"] = new(
            "Temperatura Externa Extrema",
            "A temperatura ambiente externa está fora da faixa operacional projetada para o equipamento.",
            "Avaliar ventilação do local de instalação e incidência solar direta na condensadora."),
        ["HIGH_TEMP"] = new(
            "Temperatura Elevada",
            "Temperatura acima do limite esperado para operação normal do equipamento.",
            "Verificar troca térmica, fluxo de ar e carga térmica do ambiente."),
        ["OFFLINE"] = new(
            "Equipamento Offline",
            "A placa controladora deixou de enviar pacotes de telemetria.",
            "Verificar alimentação elétrica da placa IoT, sinal Wi-Fi e roteador local.")
    };

    public static AlertCatalogEntry Resolve(string? rawCode)
    {
        if (string.IsNullOrWhiteSpace(rawCode))
        {
            return new AlertCatalogEntry(
                "Alerta Operacional",
                "Anomalia operacional detectada pelo monitoramento contínuo.",
                "Inspecionar o equipamento no local e verificar os parâmetros de telemetria.");
        }

        var key = rawCode.Trim();
        if (Catalog.TryGetValue(key, out var entry))
            return entry;

        var formatted = key.Replace('_', ' ').ToLowerInvariant();
        if (formatted.Length > 0)
            formatted = char.ToUpper(formatted[0]) + formatted[1..];

        return new AlertCatalogEntry(
            formatted,
            $"Ocorrência registrada pelo sensor ({key}).",
            "Verificar as leituras em tempo real do equipamento e inspecionar os componentes relacionados.");
    }
}
