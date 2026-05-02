using TheirVoiceServer.Enums;

namespace TheirVoiceServer.Entities;

public partial class Prompt
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public EndConvoAbility EndConvoAbility { get; set; }

    public bool ActiveIfAvailable { get; set; }

    public bool IsSystemPrompt => Name.StartsWith('_');

    public virtual ICollection<PromptLoc> PromptLocs { get; set; } = new List<PromptLoc>();

    public virtual ICollection<PromptTestLogging> PromptTestLoggings { get; set; } = new List<PromptTestLogging>();
}
