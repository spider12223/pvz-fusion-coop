namespace PvZ_Fusion_Translator;

/// <summary>
/// Stand-in for the community translator mod, which the 4.2 English build doesn't need. PvZ Fusion+ shows English
/// only when it finds an assembly called PvZ_Fusion_Translator with this field (otherwise it falls back to Chinese).
/// Installed to UserLibs so MelonLoader loads it as a plain library, not a mod.
/// </summary>
public static class Utils
{
    public static string Language = "English";
}
