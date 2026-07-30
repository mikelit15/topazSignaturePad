using System.Reflection;

namespace topaz
{
    /// <summary>
    /// This program's version, as shown in the corner of its window.
    ///
    /// There is exactly one place a version is authored: <c>&lt;Version&gt;</c> in the .csproj. From
    /// there it reaches two places by different routes — the build stamps it into the assembly,
    /// which is what <see cref="Current"/> reads back, and a target in Directory.Build.props writes
    /// it to version.txt beside the executable, which is what the installer compares against the
    /// share.
    ///
    /// Unlike its sibling programs this one carries no update check of its own. It has never had
    /// one, and it has no copy of NetworkPathHelper to locate the share with; adding a tenth copy of
    /// that file to gain a prompt this program has always done without is not a trade worth making.
    /// Publishing version.txt is enough for the installer to list it as having an update available,
    /// which is how Signature Capture has always been updated.
    /// </summary>
    public static class VersionInfo
    {
        /// <summary>Name of the file carrying a published program's version.</summary>
        public const string VersionFileName = "version.txt";

        /// <summary>
        /// The running program's version, taken from its own assembly.
        ///
        /// Read from the informational version rather than the assembly version because that one
        /// carries exactly what the .csproj said — assembly version is always widened to four
        /// components, so "1.4.2" comes back as "1.4.2.0".
        /// </summary>
        public static Version Current { get; } = ReadCurrent();

        /// <summary>What the window shows, e.g. "v1.4.2".</summary>
        public static string CurrentDisplay => "v" + Format(Current);

        private static Version ReadCurrent()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            // Source control metadata is appended after a '+' when it is present, and is not part
            // of the version.
            string? informational = assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

            if (informational is { Length: > 0 })
            {
                string trimmed = informational.Split('+')[0];
                if (Version.TryParse(trimmed, out Version? parsed))
                    return Normalize(parsed);
            }

            return Normalize(assembly.GetName().Version ?? new Version(0, 0, 0));
        }

        /// <summary>
        /// Reduces a version to major.minor.build, so that a version read back from an assembly
        /// (always four components) compares equal to the three-component form it was authored as.
        /// </summary>
        private static Version Normalize(Version version) =>
            new(version.Major, version.Minor, Math.Max(version.Build, 0));

        /// <summary>Renders a version the way it is authored, without the trailing revision.</summary>
        public static string Format(Version version) =>
            $"{version.Major}.{version.Minor}.{version.Build}";
    }
}
