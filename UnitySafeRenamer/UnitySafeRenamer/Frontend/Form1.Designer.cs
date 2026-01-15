namespace UnitySafeRenamer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties1 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties2 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties3 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuTextBox.StateProperties stateProperties4 = new Bunifu.UI.WinForms.BunifuTextBox.StateProperties();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges2 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges1 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            bunifuFormDrag1 = new Bunifu.UI.WinForms.BunifuFormDrag();
            filePathTextBox = new Bunifu.UI.WinForms.BunifuTextBox();
            enterFilePath = new Bunifu.UI.WinForms.BunifuLabel();
            topBar = new Bunifu.UI.WinForms.BunifuPanel();
            minimizeButton = new Bunifu.UI.WinForms.BunifuLabel();
            exitButton = new Bunifu.UI.WinForms.BunifuLabel();
            bunifuLabel2 = new Bunifu.UI.WinForms.BunifuLabel();
            renameButton = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            bunifuButton1 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            topBar.SuspendLayout();
            SuspendLayout();
            // 
            // bunifuFormDrag1
            // 
            bunifuFormDrag1.AllowOpacityChangesWhileDragging = true;
            bunifuFormDrag1.ContainerControl = this;
            bunifuFormDrag1.DockIndicatorsOpacity = 0.5D;
            bunifuFormDrag1.DockingIndicatorsColor = Color.FromArgb(202, 215, 233);
            bunifuFormDrag1.DockingOptions.DockAll = true;
            bunifuFormDrag1.DockingOptions.DockBottomLeft = true;
            bunifuFormDrag1.DockingOptions.DockBottomRight = true;
            bunifuFormDrag1.DockingOptions.DockFullScreen = true;
            bunifuFormDrag1.DockingOptions.DockLeft = true;
            bunifuFormDrag1.DockingOptions.DockRight = true;
            bunifuFormDrag1.DockingOptions.DockTopLeft = true;
            bunifuFormDrag1.DockingOptions.DockTopRight = true;
            bunifuFormDrag1.DragOpacity = 0.9D;
            bunifuFormDrag1.Enabled = true;
            bunifuFormDrag1.ParentForm = this;
            bunifuFormDrag1.ShowCursorChanges = true;
            bunifuFormDrag1.ShowDockingIndicators = true;
            bunifuFormDrag1.TitleBarOptions.BunifuFormDrag = bunifuFormDrag1;
            bunifuFormDrag1.TitleBarOptions.DoubleClickToExpandWindow = true;
            bunifuFormDrag1.TitleBarOptions.Enabled = true;
            bunifuFormDrag1.TitleBarOptions.TitleBarControl = this;
            bunifuFormDrag1.TitleBarOptions.UseBackColorOnDockingIndicators = false;
            // 
            // filePathTextBox
            // 
            filePathTextBox.AcceptsReturn = false;
            filePathTextBox.AcceptsTab = false;
            filePathTextBox.AnimationSpeed = 200;
            filePathTextBox.AutoCompleteMode = AutoCompleteMode.None;
            filePathTextBox.AutoCompleteSource = AutoCompleteSource.None;
            filePathTextBox.AutoSizeHeight = true;
            filePathTextBox.BackColor = Color.Transparent;
            filePathTextBox.BackgroundImage = (Image)resources.GetObject("filePathTextBox.BackgroundImage");
            filePathTextBox.BorderColorActive = Color.FromArgb(14, 14, 14);
            filePathTextBox.BorderColorDisabled = Color.FromArgb(14, 14, 14);
            filePathTextBox.BorderColorHover = Color.FromArgb(105, 181, 255);
            filePathTextBox.BorderColorIdle = Color.FromArgb(14, 14, 14);
            filePathTextBox.BorderRadius = 1;
            filePathTextBox.BorderThickness = 1;
            filePathTextBox.CharacterCase = Bunifu.UI.WinForms.BunifuTextBox.CharacterCases.Normal;
            filePathTextBox.CharacterCasing = CharacterCasing.Normal;
            filePathTextBox.DefaultFont = new Font("Segoe UI", 9.25F);
            filePathTextBox.DefaultText = "";
            filePathTextBox.FillColor = Color.FromArgb(14, 14, 14);
            filePathTextBox.HideSelection = true;
            filePathTextBox.IconLeft = null;
            filePathTextBox.IconLeftCursor = Cursors.IBeam;
            filePathTextBox.IconPadding = 10;
            filePathTextBox.IconRight = null;
            filePathTextBox.IconRightCursor = Cursors.IBeam;
            filePathTextBox.Location = new Point(304, 255);
            filePathTextBox.MaxLength = 32767;
            filePathTextBox.MinimumSize = new Size(1, 1);
            filePathTextBox.Modified = false;
            filePathTextBox.Multiline = false;
            filePathTextBox.Name = "filePathTextBox";
            stateProperties1.BorderColor = Color.FromArgb(14, 14, 14);
            stateProperties1.FillColor = Color.Empty;
            stateProperties1.ForeColor = Color.Empty;
            stateProperties1.PlaceholderForeColor = Color.Empty;
            filePathTextBox.OnActiveState = stateProperties1;
            stateProperties2.BorderColor = Color.FromArgb(14, 14, 14);
            stateProperties2.FillColor = Color.FromArgb(240, 240, 240);
            stateProperties2.ForeColor = Color.FromArgb(109, 109, 109);
            stateProperties2.PlaceholderForeColor = Color.DarkGray;
            filePathTextBox.OnDisabledState = stateProperties2;
            stateProperties3.BorderColor = Color.FromArgb(105, 181, 255);
            stateProperties3.FillColor = Color.Empty;
            stateProperties3.ForeColor = Color.Empty;
            stateProperties3.PlaceholderForeColor = Color.Empty;
            filePathTextBox.OnHoverState = stateProperties3;
            stateProperties4.BorderColor = Color.FromArgb(14, 14, 14);
            stateProperties4.FillColor = Color.FromArgb(14, 14, 14);
            stateProperties4.ForeColor = Color.Empty;
            stateProperties4.PlaceholderForeColor = Color.Empty;
            filePathTextBox.OnIdleState = stateProperties4;
            filePathTextBox.Padding = new Padding(3);
            filePathTextBox.PasswordChar = '\0';
            filePathTextBox.PlaceholderForeColor = Color.White;
            filePathTextBox.PlaceholderText = "FIlePath...";
            filePathTextBox.ReadOnly = false;
            filePathTextBox.ScrollBars = ScrollBars.None;
            filePathTextBox.SelectedText = "";
            filePathTextBox.SelectionLength = 0;
            filePathTextBox.SelectionStart = 0;
            filePathTextBox.ShortcutsEnabled = true;
            filePathTextBox.Size = new Size(260, 39);
            filePathTextBox.Style = Bunifu.UI.WinForms.BunifuTextBox._Style.Bunifu;
            filePathTextBox.TabIndex = 0;
            filePathTextBox.TextAlign = HorizontalAlignment.Center;
            filePathTextBox.TextMarginBottom = 0;
            filePathTextBox.TextMarginLeft = 3;
            filePathTextBox.TextMarginTop = 1;
            filePathTextBox.TextPlaceholder = "FIlePath...";
            filePathTextBox.UseSystemPasswordChar = false;
            filePathTextBox.WordWrap = true;
            // 
            // enterFilePath
            // 
            enterFilePath.AllowParentOverrides = false;
            enterFilePath.AutoEllipsis = false;
            enterFilePath.CursorType = Cursors.Default;
            enterFilePath.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            enterFilePath.ForeColor = Color.White;
            enterFilePath.Location = new Point(380, 228);
            enterFilePath.Name = "enterFilePath";
            enterFilePath.RightToLeft = RightToLeft.No;
            enterFilePath.Size = new Size(110, 21);
            enterFilePath.TabIndex = 1;
            enterFilePath.Text = "Enter File Path";
            enterFilePath.TextAlignment = ContentAlignment.TopLeft;
            enterFilePath.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            enterFilePath.Click += bunifuLabel1_Click;
            // 
            // topBar
            // 
            topBar.BackgroundColor = Color.FromArgb(14, 14, 14);
            topBar.BackgroundImage = (Image)resources.GetObject("topBar.BackgroundImage");
            topBar.BackgroundImageLayout = ImageLayout.Stretch;
            topBar.BorderColor = Color.FromArgb(14, 14, 14);
            topBar.BorderRadius = 3;
            topBar.BorderThickness = 1;
            topBar.Controls.Add(minimizeButton);
            topBar.Controls.Add(exitButton);
            topBar.Controls.Add(bunifuLabel2);
            topBar.Location = new Point(-2, -1);
            topBar.Name = "topBar";
            topBar.ShowBorders = true;
            topBar.Size = new Size(906, 43);
            topBar.TabIndex = 2;
            // 
            // minimizeButton
            // 
            minimizeButton.AllowParentOverrides = false;
            minimizeButton.AutoEllipsis = false;
            minimizeButton.CursorType = Cursors.Default;
            minimizeButton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            minimizeButton.ForeColor = Color.White;
            minimizeButton.Location = new Point(855, 13);
            minimizeButton.Name = "minimizeButton";
            minimizeButton.RightToLeft = RightToLeft.No;
            minimizeButton.Size = new Size(15, 17);
            minimizeButton.TabIndex = 4;
            minimizeButton.Text = "---";
            minimizeButton.TextAlignment = ContentAlignment.TopLeft;
            minimizeButton.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            minimizeButton.Click += bunifuLabel4_Click;
            // 
            // exitButton
            // 
            exitButton.AllowParentOverrides = false;
            exitButton.AutoEllipsis = false;
            exitButton.CursorType = Cursors.Default;
            exitButton.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exitButton.ForeColor = Color.White;
            exitButton.Location = new Point(879, 13);
            exitButton.Name = "exitButton";
            exitButton.RightToLeft = RightToLeft.No;
            exitButton.Size = new Size(9, 17);
            exitButton.TabIndex = 3;
            exitButton.Text = "X";
            exitButton.TextAlignment = ContentAlignment.TopLeft;
            exitButton.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            exitButton.Click += bunifuLabel3_Click;
            // 
            // bunifuLabel2
            // 
            bunifuLabel2.AllowParentOverrides = false;
            bunifuLabel2.AutoEllipsis = false;
            bunifuLabel2.CursorType = Cursors.Default;
            bunifuLabel2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bunifuLabel2.ForeColor = Color.White;
            bunifuLabel2.Location = new Point(14, 13);
            bunifuLabel2.Name = "bunifuLabel2";
            bunifuLabel2.RightToLeft = RightToLeft.No;
            bunifuLabel2.Size = new Size(210, 17);
            bunifuLabel2.TabIndex = 2;
            bunifuLabel2.Text = "Unity Safe Renamer - Made By F_0";
            bunifuLabel2.TextAlignment = ContentAlignment.TopLeft;
            bunifuLabel2.TextFormat = Bunifu.UI.WinForms.BunifuLabel.TextFormattingOptions.Default;
            // 
            // renameButton
            // 
            renameButton.AllowAnimations = true;
            renameButton.AllowMouseEffects = true;
            renameButton.AllowToggling = false;
            renameButton.AnimationSpeed = 200;
            renameButton.AutoGenerateColors = false;
            renameButton.AutoRoundBorders = false;
            renameButton.AutoSizeLeftIcon = true;
            renameButton.AutoSizeRightIcon = true;
            renameButton.BackColor = Color.Transparent;
            renameButton.BackColor1 = Color.FromArgb(51, 122, 183);
            renameButton.BackgroundImage = (Image)resources.GetObject("renameButton.BackgroundImage");
            renameButton.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            renameButton.ButtonText = "Rename";
            renameButton.ButtonTextMarginLeft = 0;
            renameButton.ColorContrastOnClick = 45;
            renameButton.ColorContrastOnHover = 45;
            borderEdges2.BottomLeft = true;
            borderEdges2.BottomRight = true;
            borderEdges2.TopLeft = true;
            borderEdges2.TopRight = true;
            renameButton.CustomizableEdges = borderEdges2;
            renameButton.DialogResult = DialogResult.None;
            renameButton.DisabledBorderColor = Color.FromArgb(191, 191, 191);
            renameButton.DisabledFillColor = Color.Empty;
            renameButton.DisabledForecolor = Color.Empty;
            renameButton.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            renameButton.Font = new Font("Segoe UI", 9F);
            renameButton.ForeColor = Color.White;
            renameButton.IconLeft = null;
            renameButton.IconLeftAlign = ContentAlignment.MiddleLeft;
            renameButton.IconLeftCursor = Cursors.Default;
            renameButton.IconLeftPadding = new Padding(11, 3, 3, 3);
            renameButton.IconMarginLeft = 11;
            renameButton.IconPadding = 10;
            renameButton.IconRight = null;
            renameButton.IconRightAlign = ContentAlignment.MiddleRight;
            renameButton.IconRightCursor = Cursors.Default;
            renameButton.IconRightPadding = new Padding(3, 3, 7, 3);
            renameButton.IconSize = 25;
            renameButton.IdleBorderColor = Color.Empty;
            renameButton.IdleBorderRadius = 0;
            renameButton.IdleBorderThickness = 0;
            renameButton.IdleFillColor = Color.Empty;
            renameButton.IdleIconLeftImage = null;
            renameButton.IdleIconRightImage = null;
            renameButton.IndicateFocus = false;
            renameButton.Location = new Point(354, 300);
            renameButton.Name = "renameButton";
            renameButton.OnDisabledState.BorderColor = Color.FromArgb(14, 14, 14);
            renameButton.OnDisabledState.BorderRadius = 1;
            renameButton.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            renameButton.OnDisabledState.BorderThickness = 1;
            renameButton.OnDisabledState.FillColor = Color.FromArgb(14, 14, 14);
            renameButton.OnDisabledState.ForeColor = Color.FromArgb(14, 14, 14);
            renameButton.OnDisabledState.IconLeftImage = null;
            renameButton.OnDisabledState.IconRightImage = null;
            renameButton.onHoverState.BorderColor = Color.FromArgb(30, 150, 255);
            renameButton.onHoverState.BorderRadius = 1;
            renameButton.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            renameButton.onHoverState.BorderThickness = 1;
            renameButton.onHoverState.FillColor = Color.FromArgb(30, 150, 255);
            renameButton.onHoverState.ForeColor = Color.White;
            renameButton.onHoverState.IconLeftImage = null;
            renameButton.onHoverState.IconRightImage = null;
            renameButton.OnIdleState.BorderColor = Color.FromArgb(14, 14, 14);
            renameButton.OnIdleState.BorderRadius = 1;
            renameButton.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            renameButton.OnIdleState.BorderThickness = 1;
            renameButton.OnIdleState.FillColor = Color.FromArgb(14, 14, 14);
            renameButton.OnIdleState.ForeColor = Color.White;
            renameButton.OnIdleState.IconLeftImage = null;
            renameButton.OnIdleState.IconRightImage = null;
            renameButton.OnPressedState.BorderColor = Color.FromArgb(40, 96, 144);
            renameButton.OnPressedState.BorderRadius = 1;
            renameButton.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            renameButton.OnPressedState.BorderThickness = 1;
            renameButton.OnPressedState.FillColor = Color.FromArgb(40, 96, 144);
            renameButton.OnPressedState.ForeColor = Color.White;
            renameButton.OnPressedState.IconLeftImage = null;
            renameButton.OnPressedState.IconRightImage = null;
            renameButton.Size = new Size(150, 39);
            renameButton.TabIndex = 3;
            renameButton.TextAlign = ContentAlignment.MiddleCenter;
            renameButton.TextAlignment = HorizontalAlignment.Center;
            renameButton.TextMarginLeft = 0;
            renameButton.TextPadding = new Padding(0);
            renameButton.UseDefaultRadiusAndThickness = true;
            renameButton.Click += renameButton_Click;
            // 
            // bunifuButton1
            // 
            bunifuButton1.AllowAnimations = true;
            bunifuButton1.AllowMouseEffects = true;
            bunifuButton1.AllowToggling = false;
            bunifuButton1.AnimationSpeed = 200;
            bunifuButton1.AutoGenerateColors = false;
            bunifuButton1.AutoRoundBorders = false;
            bunifuButton1.AutoSizeLeftIcon = true;
            bunifuButton1.AutoSizeRightIcon = true;
            bunifuButton1.BackColor = Color.Transparent;
            bunifuButton1.BackColor1 = Color.FromArgb(51, 122, 183);
            bunifuButton1.BackgroundImage = (Image)resources.GetObject("bunifuButton1.BackgroundImage");
            bunifuButton1.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            bunifuButton1.ButtonText = "...";
            bunifuButton1.ButtonTextMarginLeft = 0;
            bunifuButton1.ColorContrastOnClick = 45;
            bunifuButton1.ColorContrastOnHover = 45;
            borderEdges1.BottomLeft = true;
            borderEdges1.BottomRight = true;
            borderEdges1.TopLeft = true;
            borderEdges1.TopRight = true;
            bunifuButton1.CustomizableEdges = borderEdges1;
            bunifuButton1.DialogResult = DialogResult.None;
            bunifuButton1.DisabledBorderColor = Color.FromArgb(191, 191, 191);
            bunifuButton1.DisabledFillColor = Color.Empty;
            bunifuButton1.DisabledForecolor = Color.Empty;
            bunifuButton1.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            bunifuButton1.Font = new Font("Segoe UI", 9F);
            bunifuButton1.ForeColor = Color.White;
            bunifuButton1.IconLeft = null;
            bunifuButton1.IconLeftAlign = ContentAlignment.MiddleLeft;
            bunifuButton1.IconLeftCursor = Cursors.Default;
            bunifuButton1.IconLeftPadding = new Padding(11, 3, 3, 3);
            bunifuButton1.IconMarginLeft = 11;
            bunifuButton1.IconPadding = 10;
            bunifuButton1.IconRight = null;
            bunifuButton1.IconRightAlign = ContentAlignment.MiddleRight;
            bunifuButton1.IconRightCursor = Cursors.Default;
            bunifuButton1.IconRightPadding = new Padding(3, 3, 7, 3);
            bunifuButton1.IconSize = 25;
            bunifuButton1.IdleBorderColor = Color.Empty;
            bunifuButton1.IdleBorderRadius = 0;
            bunifuButton1.IdleBorderThickness = 0;
            bunifuButton1.IdleFillColor = Color.Empty;
            bunifuButton1.IdleIconLeftImage = null;
            bunifuButton1.IdleIconRightImage = null;
            bunifuButton1.IndicateFocus = false;
            bunifuButton1.Location = new Point(570, 255);
            bunifuButton1.Name = "bunifuButton1";
            bunifuButton1.OnDisabledState.BorderColor = Color.FromArgb(14, 14, 14);
            bunifuButton1.OnDisabledState.BorderRadius = 1;
            bunifuButton1.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            bunifuButton1.OnDisabledState.BorderThickness = 1;
            bunifuButton1.OnDisabledState.FillColor = Color.FromArgb(14, 14, 14);
            bunifuButton1.OnDisabledState.ForeColor = Color.FromArgb(14, 14, 14);
            bunifuButton1.OnDisabledState.IconLeftImage = null;
            bunifuButton1.OnDisabledState.IconRightImage = null;
            bunifuButton1.onHoverState.BorderColor = Color.FromArgb(30, 150, 255);
            bunifuButton1.onHoverState.BorderRadius = 1;
            bunifuButton1.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            bunifuButton1.onHoverState.BorderThickness = 1;
            bunifuButton1.onHoverState.FillColor = Color.FromArgb(30, 150, 255);
            bunifuButton1.onHoverState.ForeColor = Color.White;
            bunifuButton1.onHoverState.IconLeftImage = null;
            bunifuButton1.onHoverState.IconRightImage = null;
            bunifuButton1.OnIdleState.BorderColor = Color.FromArgb(14, 14, 14);
            bunifuButton1.OnIdleState.BorderRadius = 1;
            bunifuButton1.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            bunifuButton1.OnIdleState.BorderThickness = 1;
            bunifuButton1.OnIdleState.FillColor = Color.FromArgb(14, 14, 14);
            bunifuButton1.OnIdleState.ForeColor = Color.White;
            bunifuButton1.OnIdleState.IconLeftImage = null;
            bunifuButton1.OnIdleState.IconRightImage = null;
            bunifuButton1.OnPressedState.BorderColor = Color.FromArgb(40, 96, 144);
            bunifuButton1.OnPressedState.BorderRadius = 1;
            bunifuButton1.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            bunifuButton1.OnPressedState.BorderThickness = 1;
            bunifuButton1.OnPressedState.FillColor = Color.FromArgb(40, 96, 144);
            bunifuButton1.OnPressedState.ForeColor = Color.White;
            bunifuButton1.OnPressedState.IconLeftImage = null;
            bunifuButton1.OnPressedState.IconRightImage = null;
            bunifuButton1.Size = new Size(52, 39);
            bunifuButton1.TabIndex = 4;
            bunifuButton1.TextAlign = ContentAlignment.MiddleCenter;
            bunifuButton1.TextAlignment = HorizontalAlignment.Center;
            bunifuButton1.TextMarginLeft = 0;
            bunifuButton1.TextPadding = new Padding(0);
            bunifuButton1.UseDefaultRadiusAndThickness = true;
            bunifuButton1.Click += bunifuButton1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(12, 12, 12);
            ClientSize = new Size(898, 540);
            Controls.Add(bunifuButton1);
            Controls.Add(renameButton);
            Controls.Add(topBar);
            Controls.Add(enterFilePath);
            Controls.Add(filePathTextBox);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = " ";
            topBar.ResumeLayout(false);
            topBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Bunifu.UI.WinForms.BunifuFormDrag bunifuFormDrag1;
        private Bunifu.UI.WinForms.BunifuLabel enterFilePath;
        private Bunifu.UI.WinForms.BunifuTextBox filePathTextBox;
        private Bunifu.UI.WinForms.BunifuPanel topBar;
        private Bunifu.UI.WinForms.BunifuLabel exitButton;
        private Bunifu.UI.WinForms.BunifuLabel bunifuLabel2;
        private Bunifu.UI.WinForms.BunifuLabel minimizeButton;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton renameButton;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton bunifuButton1;
    }
}
