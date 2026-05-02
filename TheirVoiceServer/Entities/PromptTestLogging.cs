namespace TheirVoiceServer.Entities;

public partial class PromptTestLogging
{
    public int Id { get; set; }

    public int PromptId { get; set; }

    public int LangId { get; set; }

    public bool FullLogNextTime { get; set; }

    public virtual Language? Lang { get; set; }

    public virtual Prompt? Prompt { get; set; }
}
