using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Venther.App
{
    public partial class App : Application
    {
        private const string SimulatorWarmupUrl =
            "https://simulador-placa-gagegre6bxgahadb.brazilsouth-01.azurewebsites.net/api/Simulator/devices";

        private readonly IHttpClientFactory _httpClientFactory;
        private bool _hasWarmedUpSimulator;

        public App(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        protected override void OnStart()
        {
            base.OnStart();

            if (_hasWarmedUpSimulator)
                return;

            _hasWarmedUpSimulator = true;
            _ = Task.Run(WarmUpSimulatorAsync);
        }

        private async Task WarmUpSimulatorAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("SimulatorWarmup");
                using var response = await client.GetAsync(
                    SimulatorWarmupUrl,
                    HttpCompletionOption.ResponseHeadersRead);
                Debug.WriteLine($"[SimulatorWarmup] Status: {(int)response.StatusCode}");
            }
            catch (TaskCanceledException ex)
            {
                Debug.WriteLine($"[SimulatorWarmup] Timeout/Cancelado: {ex.Message}");
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"[SimulatorWarmup] Erro de rede: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[SimulatorWarmup] Erro inesperado: {ex.Message}");
            }
        }
    }
}