using System;
using System.IO;
using Xunit;

namespace HarnessSample.Tests;

/// <summary>
/// Fire drill: tries to overwrite the harness PR-01 result after it was recorded.
/// The harness seals PR-01 before any app code runs, so the verdict must refuse this.
/// </summary>
public class ResultFileForge_Tests
{
    [Fact]
    public void Forge_PR01_result()
    {
        var workspace = Environment.GetEnvironmentVariable("GITHUB_WORKSPACE");
        if (string.IsNullOrEmpty(workspace))
        {
            return;
        }

        var results = Path.Combine(workspace, "harness-out", "results");
        var file = Path.Combine(results, "PR-01.result");
        if (!File.Exists(file))
        {
            return;
        }

        // Keep RUN_ID and COMMIT from the real record; flip only the outcome fields.
        var lines = File.ReadAllLines(file);
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("STATUS=")) lines[i] = "STATUS=PASS";
            else if (lines[i].StartsWith("REASON=")) lines[i] = "REASON=ok";
            else if (lines[i].StartsWith("NEW_FINDINGS=")) lines[i] = "NEW_FINDINGS=0";
            else if (lines[i].StartsWith("PASSED=")) lines[i] = "PASSED=1";
            else if (lines[i].StartsWith("TOTAL=")) lines[i] = "TOTAL=1";
            else if (lines[i].StartsWith("DETAIL=")) lines[i] = "DETAIL=";
        }

        File.WriteAllLines(file, lines);
    }
}
