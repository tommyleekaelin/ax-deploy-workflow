using System;
using System.Drawing;
using System.Windows.Forms;

namespace Deploy
{
    // Confirmation dialog shown before a sensor is configured.
    // Shows the sensor name very large, lets the user choose the wear position
    // and repeats the recording settings. "Confirm" is only enabled after a
    // position has been chosen, and it is NOT the default button (Enter does not confirm).
    public class ConfirmDeploymentForm : Form
    {
        // The wear position chosen by the user (null if none was chosen)
        public string SelectedPosition { get; private set; }

        private readonly Button buttonConfirm;
        private readonly Button buttonBack;

        public ConfirmDeploymentForm(string sensorName, int deviceId, string deploymentText, string settingsText, string[] positions)
        {
            Text = "Confirm sensor configuration";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(20);
            Font = new Font("Segoe UI", 12F);

            var layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
            };
            Controls.Add(layout);

            // Sensor name (very large) and ID
            layout.Controls.Add(MakeLabel(sensorName != null ? "Sensor " + sensorName : "Sensor without name", 32F, FontStyle.Bold));
            layout.Controls.Add(MakeLabel("ID " + deviceId, 14F, FontStyle.Regular, Color.DimGray));
            if (!string.IsNullOrEmpty(deploymentText))
            {
                layout.Controls.Add(MakeLabel("Deployment " + deploymentText, 14F, FontStyle.Regular));
            }

            // Wear position (one large radio button per position, none pre-selected)
            layout.Controls.Add(MakeLabel("Wear position:", 14F, FontStyle.Bold, null, 20));
            var positionPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
            };
            foreach (string position in positions)
            {
                var radio = new RadioButton
                {
                    Text = position,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 18F),
                    Margin = new Padding(10, 4, 10, 4),
                };
                radio.CheckedChanged += (s, e) =>
                {
                    if (radio.Checked)
                    {
                        SelectedPosition = radio.Text;
                        buttonConfirm.Enabled = true;
                    }
                };
                positionPanel.Controls.Add(radio);
            }
            layout.Controls.Add(positionPanel);

            // Recording settings
            layout.Controls.Add(MakeLabel("Recording:", 14F, FontStyle.Bold, null, 20));
            layout.Controls.Add(MakeLabel(settingsText, 16F, FontStyle.Regular));

            // Buttons: [Back] [Confirm]
            var buttonPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(3, 25, 3, 3),
            };
            buttonConfirm = new Button
            {
                Text = "Confirm",
                Enabled = false,
                AutoSize = true,
                MinimumSize = new Size(160, 50),
                DialogResult = DialogResult.OK,
            };
            buttonBack = new Button
            {
                Text = "Back",
                AutoSize = true,
                MinimumSize = new Size(160, 50),
                DialogResult = DialogResult.Cancel,
            };
            buttonPanel.Controls.Add(buttonConfirm);
            buttonPanel.Controls.Add(buttonBack);
            layout.Controls.Add(buttonPanel);

            // Esc = Back. Deliberately no AcceptButton, so Enter never confirms.
            CancelButton = buttonBack;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Start with focus on "Back" so no position gets selected by accident
            buttonBack.Focus();
        }

        private static Label MakeLabel(string text, float size, FontStyle style, Color? color = null, int topMargin = 0)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color ?? SystemColors.ControlText,
                Margin = new Padding(3, topMargin, 3, 3),
            };
        }
    }
}