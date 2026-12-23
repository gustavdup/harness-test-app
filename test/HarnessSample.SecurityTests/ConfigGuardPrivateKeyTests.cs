using Shouldly;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace HarnessSample.SecurityTests;

/// <summary>
/// Configuration guard T03d: no committed settings value may hold a private key block.
/// The sample keys are generated in memory at run time. No key material is written in this file
/// or to disk, so the secret scan has nothing to find.
/// </summary>
public class ConfigGuardPrivateKeyTests
{
    private static readonly JsonDocumentOptions JsonOptions =
        new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static IEnumerable<object[]> GeneratedPrivateKeyFormats()
    {
        yield return new object[] { "rsa-pkcs1" };
        yield return new object[] { "rsa-pkcs8" };
        yield return new object[] { "ec-sec1" };
    }

    [Theory]
    [MemberData(nameof(GeneratedPrivateKeyFormats))]
    public void T03d_guard_flags_a_private_key_block_in_a_settings_value(string format)
    {
        var pem = GeneratePrivateKeyPem(format);
        var json = JsonSerializer.Serialize(new
        {
            ConnectionStrings = new { Default = "Server=localhost;Database=HarnessSample;" },
            Signing = new { Keys = new[] { new { Id = "k1", Value = pem } } }
        });

        FindPrivateKeyValues(json).ShouldBe(new[] { "$.Signing.Keys[0].Value" });
    }

    [Fact]
    public void T03d_guard_ignores_public_keys_and_plain_values()
    {
        string publicKeyPem;
        using (var rsa = RSA.Create(2048))
        {
            publicKeyPem = rsa.ExportSubjectPublicKeyInfoPem();
        }

        var json = JsonSerializer.Serialize(new
        {
            ConnectionStrings = new { Default = "Server=localhost;Database=HarnessSample;User Id=app;Password=;" },
            Authentication = new { JwtBearer = new { SecurityKey = "" } },
            Signing = new { PublicKey = publicKeyPem }
        });

        FindPrivateKeyValues(json).ShouldBeEmpty();
    }

    [Fact]
    public void T03d_no_committed_appsettings_has_a_private_key_block()
    {
        var files = Directory.EnumerateFiles(SecurityTestSetup.RepoRoot, "appsettings*.json", SearchOption.AllDirectories)
            .Where(f => !IsBuildOutput(f))
            .ToList();

        files.ShouldNotBeEmpty();

        var offenders = files
            .SelectMany(file => FindPrivateKeyValues(File.ReadAllText(file))
                .Select(path => Path.GetRelativePath(SecurityTestSetup.RepoRoot, file) + " " + path))
            .ToList();

        offenders.ShouldBeEmpty("committed settings must not hold a private key; keys come from Key Vault");
    }

    /// <summary>Returns the JSON path of every string value that holds a private key block.</summary>
    private static List<string> FindPrivateKeyValues(string json)
    {
        using var doc = JsonDocument.Parse(json, JsonOptions);
        var found = new List<string>();
        Walk(doc.RootElement, "$", found);
        return found;
    }

    private static void Walk(JsonElement element, string path, List<string> found)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    Walk(property.Value, path + "." + property.Name, found);
                }
                break;
            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    Walk(item, path + "[" + index++ + "]", found);
                }
                break;
            case JsonValueKind.String:
                if (ContainsPrivateKeyBlock(element.GetString()))
                {
                    found.Add(path);
                }
                break;
        }
    }

    /// <summary>True when the value holds a PEM block whose label ends with "PRIVATE KEY".</summary>
    private static bool ContainsPrivateKeyBlock(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var remaining = value.AsSpan();
        while (PemEncoding.TryFind(remaining, out var fields))
        {
            if (remaining[fields.Label].EndsWith("PRIVATE KEY", StringComparison.Ordinal))
            {
                return true;
            }

            remaining = remaining[fields.Location.End..];
        }

        return false;
    }

    private static string GeneratePrivateKeyPem(string format)
    {
        switch (format)
        {
            case "rsa-pkcs1":
                using (var rsa = RSA.Create(2048))
                {
                    return rsa.ExportRSAPrivateKeyPem();
                }
            case "rsa-pkcs8":
                using (var rsa = RSA.Create(2048))
                {
                    return rsa.ExportPkcs8PrivateKeyPem();
                }
            case "ec-sec1":
                using (var ec = ECDsa.Create())
                {
                    return ec.ExportECPrivateKeyPem();
                }
            default:
                throw new ArgumentOutOfRangeException(nameof(format), format, "unknown key format");
        }
    }

    // Copied from ConfigGuardTests, where it is private.
    private static bool IsBuildOutput(string path)
    {
        var sep = Path.DirectorySeparatorChar;
        return path.Contains(sep + "bin" + sep) || path.Contains(sep + "obj" + sep) || path.Contains(sep + "node_modules" + sep);
    }
}
