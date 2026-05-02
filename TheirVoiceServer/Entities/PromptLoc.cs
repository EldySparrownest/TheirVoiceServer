namespace TheirVoiceServer.Entities;

public partial class PromptLoc
{
    public int Id { get; set; }

    public int PromptId { get; set; }

    public int LangId { get; set; }

    public string Text { get; set; } = string.Empty;

    public bool Available { get; set; } = false;

    public virtual Language? Lang { get; set; }

    public virtual Prompt? Prompt { get; set; }
}
