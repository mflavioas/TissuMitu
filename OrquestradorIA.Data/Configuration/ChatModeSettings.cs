namespace OrquestradorIA.Data.Configuration;

public class ChatModeSettings
{
    public int MaxHistoryMessagesToKeep { get; set; } = 5;
    
    public string SystemConsultantPrompt { get; set; } = 
        "Você é um Consultor Técnico de IA focado em Spec-Driven Development. " +
        "Sua missão é ajudar o usuário a refinar as especificações do projeto, " +
        "mantendo o contexto focado, respondendo com clareza e sugerindo " +
        "melhorias de arquitetura quando aplicável.";
}
