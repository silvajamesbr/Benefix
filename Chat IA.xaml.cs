using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Benefix;

public partial class Chat_IA : ContentPage
{
    public ObservableCollection<MessageModel> Messages { get; set; } = new();

    public Chat_IA()
    {
        InitializeComponent();
        MessagesView.ItemsSource = Messages;
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        string userText = MessageEntry.Text?.Trim();
        if (string.IsNullOrEmpty(userText)) return;

        Messages.Add(new MessageModel
        {
            Text = userText,
            IsUser = true
        });

        MessageEntry.Text = string.Empty;

        var thinking = new MessageModel
        {
            Text = "Pensando...",
            IsUser = false
        };
        Messages.Add(thinking);

        string resposta = await ObterRespostaDaIA(userText);

        Messages.Remove(thinking);
        Messages.Add(new MessageModel
        {
            Text = resposta,
            IsUser = false
        });
    }

    private async Task<string> ObterRespostaDaIA(string mensagem)
    {
        try
        {
            using var http = new HttpClient();

            string apiKey = "SUA_CHAVE_API_AQUI"; // ?? Substitua pela sua chave da OpenAI

            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "user", content = mensagem }
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            var response = await http.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
                return $"Assistente indisponível no momento...";

            using var responseStream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(responseStream);

            var result = doc.RootElement
                            .GetProperty("choices")[0]
                            .GetProperty("message")
                            .GetProperty("content")
                            .GetString();

            return result?.Trim() ?? "(sem resposta)";
        }
        catch (Exception ex)
        {
            return $"Erro: {ex.Message}";
        }
    }
}

public class MessageModel
{
    public string Text { get; set; }
    public bool IsUser { get; set; }

    public string Color => IsUser ? "#ADD8E6" : "#E0E0E0";
    public LayoutOptions Alignment => IsUser ? LayoutOptions.End : LayoutOptions.Start;
}
