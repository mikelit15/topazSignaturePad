namespace topaz
{
    /// <summary>
    /// Shows the running version quietly in the bottom-right corner of a window.
    ///
    /// Exists so that a user reporting a problem can say which build they are on without anyone
    /// having to go and inspect files on their machine — which, before versions were published, was
    /// the only way to find out. Deliberately understated: small, grey, and out of the way, because
    /// it is reference information rather than part of anyone's task.
    /// </summary>
    public static class VersionBadge
    {
        /// <summary>Distance from the window's bottom-right corner, in pixels.</summary>
        private const int MarginRight = 10;
        private const int MarginBottom = 6;

        /// <summary>
        /// Identifies the badge so a second call can recognise it. Shown fires again whenever a
        /// window is hidden and displayed afresh, and without this each time would stack another
        /// copy in the corner.
        /// </summary>
        private const string BadgeName = "versionBadge";

        /// <summary>
        /// Adds the badge to a window. Safe to call once the window has been shown, and safe to
        /// call again: a window that already has one is left as it is.
        /// </summary>
        public static void AttachTo(Form form)
        {
            // Parent the badge to whichever control fills the window, when there is one. Adding it
            // straight to the form would put it behind that control, and a label's "transparent"
            // background is painted from its parent — so a badge on the form would show the form's
            // colour rather than the panel's and stand out exactly as much as it should not.
            Control host = form.Controls
                .OfType<Control>()
                .FirstOrDefault(control => control.Dock == DockStyle.Fill) ?? form;

            if (host.Controls.ContainsKey(BadgeName))
                return;

            Label label = new()
            {
                Name = BadgeName,
                Text = VersionInfo.CurrentDisplay,
                // Fixed size and right alignment rather than AutoSize, so the corner it is pinned
                // to does not depend on when the label happens to measure its own text.
                AutoSize = false,
                Size = new Size(120, 18),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font(form.Font.FontFamily, 8F),
                BackColor = Color.Transparent
            };

            label.Location = new Point(
                host.ClientSize.Width - label.Width - MarginRight,
                host.ClientSize.Height - label.Height - MarginBottom);

            host.Controls.Add(label);

            // Windows here are built by adding controls in Z-order, so a badge added last still
            // needs saying explicitly that it belongs on top of whatever it overlaps.
            label.BringToFront();
        }
    }
}
