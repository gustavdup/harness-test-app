using System;

namespace HarnessSample;

public class HarnessSampleConsts
{
    public const string LocalizationSourceName = "HarnessSample";

    /// <summary>Name of the default connection string in appsettings.json.</summary>
    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;

    /// <summary>
    /// Name of the environment variable that supplies the SimpleStringCipher pass phrase.
    /// In Azure it is an App Service setting that references a Key Vault secret.
    /// </summary>
    public const string PassPhraseEnvironmentVariable = "HARNESSSAMPLE_PASSPHRASE";

    /// <summary>
    /// Pass phrase for SimpleStringCipher decrypt/encrypt operations.
    /// Never committed: it comes from Key Vault through the environment. Empty when not supplied;
    /// HarnessSampleCoreModule then uses a per-process random value outside Production, and
    /// HarnessSampleWebCoreModule refuses to start in Production.
    /// </summary>
    public static readonly string DefaultPassPhrase =
        Environment.GetEnvironmentVariable(PassPhraseEnvironmentVariable) ?? string.Empty;
}
