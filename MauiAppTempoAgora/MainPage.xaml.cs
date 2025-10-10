using System.Threading.Tasks;
using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            try
            {
                if(Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Sem conexão com a Internet", "Conecte-se a internet para saber a previsão do tempo", "OK");
                    return;
                }
                
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    // MOSTRA PARA O USUÁRIO QUE A BUSCA PELO NOME DA CIDADE ESTÁ SENDO REALIZADA
                    lbl_res.Text = "Buscando dados...";
                    btn_previsao.IsEnabled = false; // desabilita o botão de busca até que a busca seja concluída

                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text); // faz a requisição de busca de previsão sobre a cidade informada

                    btn_previsao.IsEnabled = true; // com o fim da busca da previsão volta a habilitar o botão de busca para uma nova busca ser feita


                    if (t != null)
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Descrição do clima: {t.description} \n" +
                                         $"Temperatura: {t.temp} °C \n" +
                                         $"Temperatura Máxima: {t.temp_max} \n" +
                                         $"Temperatura Mínima: {t.temp_min} \n" +
                                         $"Nascer do Sol: {t.sunrise} \n" +
                                         $"Por do Sol: {t.sunset} \n" +
                                         $"Visibilidade: {t.visibility} \n" +
                                         $"Velocidade do vento: {t.speed} \n";


                        lbl_res.Text = dados_previsao;

                        string mapa = $"https://embed.windy.com/embed.html? " +
                                      $"type=map&location=coordinates&metricRain=mm&metricTemp =°C " +
                                      $"& metricWind = km / h & zoom = 5 & overlay = wind & product = ecmwf & level = surface " +
                                      $"& lat = {t.lat} & lon = {t.lon} & detailLat = -23.522 & detailLon = -46.197";

                        wv_mapa.Source = mapa;

                    }
                    else
                    {
                        await DisplayAlert("Erro", "Cidade não encontrada. Verifique o nome digitado.", "OK");
                        lbl_res.Text = "Não foi possível obter a previsão.";
                    }
                }
                else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops, ocorreu um erro", ex.Message, "OK");
            }
        }

        private async void Button_Clicked_Localizacao(object sender, EventArgs e)
        {
            try
            {
                // CONFIGURAÇÕES DA REQUISIÇÃO DE GEOLOCALIZAÇÃO QUE SERÃO ARMAZENADAS NO OBJETO request
                GeolocationRequest request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                
                //ESTABELECE O MÉTODO DE BUSCA DE DADOS FEITA PELA REQUISIÇÃO DE GEOLOCALIZAÇÃO E ARMAZENA AS INFORMAÇÕES NO OBJETO local
                Location? local = await Geolocation.Default.GetLocationAsync(request);
                
                // VERIFICA SE EXISTEM DADOS NO OBEJTO local. SE EXISTIREM CAPTA AS INFORMAÇÕES DE LATITUDE E LONGITUDE
                if(local != null)
                {
                    string local_disp = $"Latitude: {local.Latitude} \n" +
                                        $"Longitude: {local.Longitude} \n";

                    lbl_coords.Text = local_disp;

                    // PEGA O NOME DA CIDADE  QUE ESTÁ NAS COORDENADAS OBTIDOS NO MÉTODO GETLOCATION E ARMAZENA NA VARIÁVEL local_disp, REPASANDO ESSA INFO PARA O MÉTODO GETCIDADE E ASSIM OBTENDO O NOME DA CIDADE
                    GetCidade(local.Latitude, local.Longitude);
                }
                else
                {
                    lbl_coords.Text = "Nenhuma localização";
                }
            } 

            // LISTA DE TRATAMENTO DE ERROS
            catch (FeatureNotSupportedException fnsEx) // dispositivo não suporta recurso de Geolocalização
            {
               await DisplayAlert("Erro: Dispositivo não suporta recurso de Geolocalização", fnsEx.Message, "OK");
            }

            catch (FeatureNotEnabledException fneEx) // dispositivo está com o recurso de localização desabilitado
            {
                await DisplayAlert("Erro: Localização Desabilitada", fneEx.Message, "OK");
            }

            catch (PermissionException pEx) // usuário negou a permissão de uso da localização do dispositivo
            {
                await DisplayAlert("Erro: Permissão da Localizaçção", pEx.Message, "OK");
            }

            catch (Exception ex) // qualquer outro erro que não foi pensado e que possa acontecer
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        // Método para capturar o nome da cidade que o usuário está a partir das coordenadas de latitude e longitude (placemark)
        private async void GetCidade(double lat, double lon)
        {
            try
            {
                IEnumerable<Placemark> places = await Geocoding.Default.GetPlacemarksAsync(lat, lon); //busca todos os placemarks possíveis para as coord informadas

                Placemark? place = places.FirstOrDefault();

                if (place != null)
                {
                    txt_cidade.Text = place.Locality;
                }
            } catch (Exception ex)
            {
                await DisplayAlert("Erro: obtenção do nome da Cidade", ex.Message, "OK");
            }
        }
    }
}


