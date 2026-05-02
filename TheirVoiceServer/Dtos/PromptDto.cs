using TheirVoiceServer.Enums;

namespace TheirVoiceServer.Dtos;

public record PromptDto(int Id, string Name, EndConvoAbility EndConvoAbility, bool ActiveIfAvailable);
