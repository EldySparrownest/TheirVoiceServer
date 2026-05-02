namespace TheirVoiceServer.Entities;

public partial class Language
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public virtual ICollection<PromptLoc> PromptLocs { get; set; } = new List<PromptLoc>();

    public virtual ICollection<PromptTestLogging> PromptTestLoggings { get; set; } = new List<PromptTestLogging>();
}
