using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace Stringer.Tests
{
    /// <summary>
    /// Checks the project's hard limits on content (Game/CLAUDE.md "Hard limits"):
    /// no children in the game, and nothing borrowed from the film that inspired it.
    /// Scans asset file names and object names inside scenes and prefabs.
    /// </summary>
    public class HardLimitTests
    {
        // Whole-word matches, case-insensitive. Props that only imply a child are allowed
        // (teddy, car seat, small shoe), so those words are not listed.
        static readonly string[] ChildWords =
        {
            "child", "children", "kid", "kids", "baby", "babies", "toddler", "infant",
            "boy", "girl", "schoolkid", "newborn"
        };

        // Names from the film Nightcrawler (2014): characters and its fictional station.
        static readonly string[] FilmWords =
        {
            "nightcrawler", "lou bloom", "louis bloom", "bloom", "nina romina", "romina",
            "rick carey", "joe loder", "kwla", "video production news", "frontinni"
        };

        static IEnumerable<string> AssetFiles()
        {
            foreach (var path in Directory.EnumerateFiles(Application.dataPath, "*", SearchOption.AllDirectories))
            {
                if (path.EndsWith(".meta")) continue;
                if (path.Replace('\\', '/').Contains("/Tests/")) continue; // this file lists the words
                yield return path;
            }
        }

        static IEnumerable<(string where, string name)> NamesToCheck()
        {
            var objectName = new Regex(@"^\s*m_Name:\s*(.+)$", RegexOptions.Multiline);
            foreach (var path in AssetFiles())
            {
                var rel = "Assets" + path.Substring(Application.dataPath.Length).Replace('\\', '/');
                yield return (rel, Path.GetFileNameWithoutExtension(path));
                if (path.EndsWith(".unity") || path.EndsWith(".prefab"))
                    foreach (Match m in objectName.Matches(File.ReadAllText(path)))
                        yield return (rel, m.Groups[1].Value.Trim());
            }
        }

        static List<string> Offenders(string[] words)
        {
            var hits = new List<string>();
            foreach (var (where, name) in NamesToCheck())
            {
                var spaced = Regex.Replace(name, "([a-z])([A-Z])", "$1 $2").Replace('_', ' ').Replace('-', ' ');
                foreach (var w in words)
                    if (Regex.IsMatch(spaced, $@"\b{Regex.Escape(w)}\b", RegexOptions.IgnoreCase))
                        hits.Add($"{where}: '{name}' matches '{w}'");
            }
            return hits;
        }

        [Test]
        public void NoChildrenInAssetOrObjectNames()
        {
            var hits = Offenders(ChildWords);
            Assert.IsEmpty(hits, "Hard limit: no children in the game.\n" + string.Join("\n", hits));
        }

        [Test]
        public void NothingFromTheFilmInAssetOrObjectNames()
        {
            var hits = Offenders(FilmWords);
            Assert.IsEmpty(hits, "Hard limit: original names only.\n" + string.Join("\n", hits));
        }
    }
}
