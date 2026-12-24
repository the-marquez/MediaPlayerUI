namespace PlayerUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelSideMenu = new Panel();
            btnHelp = new Button();
            panelToolsSubMenu = new Panel();
            btnToolsConverter = new Button();
            btnToolsSleepTimer = new Button();
            btnToolsTagEditor = new Button();
            btnToolsSettings = new Button();
            btnTools = new Button();
            btnEqualizer = new Button();
            panelPlaylistSubMenu = new Panel();
            btnPmExportPlaylist = new Button();
            btnPmImportPlaylist = new Button();
            btnPmMyPlaylists = new Button();
            btnPmNewPlaylist = new Button();
            btnPlaylist = new Button();
            panelMediaSubMenu = new Panel();
            btnMediaAlbumsAndArtists = new Button();
            btnMediaAllMedia = new Button();
            btnMediaFavorites = new Button();
            btnMediaRecently = new Button();
            btnMedia = new Button();
            panelLogo = new Panel();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            panelPlayer = new Panel();
            panelChildForm = new Panel();
            pictureBox1 = new PictureBox();
            panelSideMenu.SuspendLayout();
            panelToolsSubMenu.SuspendLayout();
            panelPlaylistSubMenu.SuspendLayout();
            panelMediaSubMenu.SuspendLayout();
            panelChildForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelSideMenu
            // 
            panelSideMenu.AutoScroll = true;
            panelSideMenu.BackColor = Color.FromArgb(11, 7, 17);
            panelSideMenu.Controls.Add(btnHelp);
            panelSideMenu.Controls.Add(panelToolsSubMenu);
            panelSideMenu.Controls.Add(btnTools);
            panelSideMenu.Controls.Add(btnEqualizer);
            panelSideMenu.Controls.Add(panelPlaylistSubMenu);
            panelSideMenu.Controls.Add(btnPlaylist);
            panelSideMenu.Controls.Add(panelMediaSubMenu);
            panelSideMenu.Controls.Add(btnMedia);
            panelSideMenu.Controls.Add(panelLogo);
            panelSideMenu.Dock = DockStyle.Left;
            panelSideMenu.Location = new Point(0, 0);
            panelSideMenu.Name = "panelSideMenu";
            panelSideMenu.Size = new Size(250, 561);
            panelSideMenu.TabIndex = 0;
            // 
            // btnHelp
            // 
            btnHelp.Dock = DockStyle.Top;
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.ForeColor = Color.Gainsboro;
            btnHelp.Location = new Point(0, 775);
            btnHelp.Name = "btnHelp";
            btnHelp.Padding = new Padding(10, 0, 0, 0);
            btnHelp.Size = new Size(233, 45);
            btnHelp.TabIndex = 9;
            btnHelp.Text = "Help";
            btnHelp.TextAlign = ContentAlignment.MiddleLeft;
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // panelToolsSubMenu
            // 
            panelToolsSubMenu.BackColor = Color.FromArgb(35, 32, 37);
            panelToolsSubMenu.Controls.Add(btnToolsConverter);
            panelToolsSubMenu.Controls.Add(btnToolsSleepTimer);
            panelToolsSubMenu.Controls.Add(btnToolsTagEditor);
            panelToolsSubMenu.Controls.Add(btnToolsSettings);
            panelToolsSubMenu.Dock = DockStyle.Top;
            panelToolsSubMenu.Location = new Point(0, 610);
            panelToolsSubMenu.Name = "panelToolsSubMenu";
            panelToolsSubMenu.Size = new Size(233, 165);
            panelToolsSubMenu.TabIndex = 8;
            // 
            // btnToolsConverter
            // 
            btnToolsConverter.Dock = DockStyle.Top;
            btnToolsConverter.FlatAppearance.BorderSize = 0;
            btnToolsConverter.FlatStyle = FlatStyle.Flat;
            btnToolsConverter.ForeColor = Color.LightGray;
            btnToolsConverter.Location = new Point(0, 120);
            btnToolsConverter.Name = "btnToolsConverter";
            btnToolsConverter.Padding = new Padding(35, 0, 0, 0);
            btnToolsConverter.Size = new Size(233, 40);
            btnToolsConverter.TabIndex = 3;
            btnToolsConverter.Text = "Converter";
            btnToolsConverter.TextAlign = ContentAlignment.MiddleLeft;
            btnToolsConverter.UseVisualStyleBackColor = true;
            btnToolsConverter.Click += btnToolsConverter_Click;
            // 
            // btnToolsSleepTimer
            // 
            btnToolsSleepTimer.Dock = DockStyle.Top;
            btnToolsSleepTimer.FlatAppearance.BorderSize = 0;
            btnToolsSleepTimer.FlatStyle = FlatStyle.Flat;
            btnToolsSleepTimer.ForeColor = Color.LightGray;
            btnToolsSleepTimer.Location = new Point(0, 80);
            btnToolsSleepTimer.Name = "btnToolsSleepTimer";
            btnToolsSleepTimer.Padding = new Padding(35, 0, 0, 0);
            btnToolsSleepTimer.Size = new Size(233, 40);
            btnToolsSleepTimer.TabIndex = 2;
            btnToolsSleepTimer.Text = "Sleep Timer";
            btnToolsSleepTimer.TextAlign = ContentAlignment.MiddleLeft;
            btnToolsSleepTimer.UseVisualStyleBackColor = true;
            btnToolsSleepTimer.Click += btnToolsSleepTimer_Click;
            // 
            // btnToolsTagEditor
            // 
            btnToolsTagEditor.Dock = DockStyle.Top;
            btnToolsTagEditor.FlatAppearance.BorderSize = 0;
            btnToolsTagEditor.FlatStyle = FlatStyle.Flat;
            btnToolsTagEditor.ForeColor = Color.LightGray;
            btnToolsTagEditor.Location = new Point(0, 40);
            btnToolsTagEditor.Name = "btnToolsTagEditor";
            btnToolsTagEditor.Padding = new Padding(35, 0, 0, 0);
            btnToolsTagEditor.Size = new Size(233, 40);
            btnToolsTagEditor.TabIndex = 1;
            btnToolsTagEditor.Text = "Tag Editor";
            btnToolsTagEditor.TextAlign = ContentAlignment.MiddleLeft;
            btnToolsTagEditor.UseVisualStyleBackColor = true;
            btnToolsTagEditor.Click += btnToolsTagEditor_Click;
            // 
            // btnToolsSettings
            // 
            btnToolsSettings.Dock = DockStyle.Top;
            btnToolsSettings.FlatAppearance.BorderSize = 0;
            btnToolsSettings.FlatStyle = FlatStyle.Flat;
            btnToolsSettings.ForeColor = Color.LightGray;
            btnToolsSettings.Location = new Point(0, 0);
            btnToolsSettings.Name = "btnToolsSettings";
            btnToolsSettings.Padding = new Padding(35, 0, 0, 0);
            btnToolsSettings.Size = new Size(233, 40);
            btnToolsSettings.TabIndex = 0;
            btnToolsSettings.Text = "Settings";
            btnToolsSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnToolsSettings.UseVisualStyleBackColor = true;
            btnToolsSettings.Click += btnToolsSettings_Click;
            // 
            // btnTools
            // 
            btnTools.Dock = DockStyle.Top;
            btnTools.FlatAppearance.BorderSize = 0;
            btnTools.FlatStyle = FlatStyle.Flat;
            btnTools.ForeColor = Color.Gainsboro;
            btnTools.Location = new Point(0, 565);
            btnTools.Name = "btnTools";
            btnTools.Padding = new Padding(10, 0, 0, 0);
            btnTools.Size = new Size(233, 45);
            btnTools.TabIndex = 7;
            btnTools.Text = "Tools";
            btnTools.TextAlign = ContentAlignment.MiddleLeft;
            btnTools.UseVisualStyleBackColor = true;
            btnTools.Click += btnTools_Click;
            // 
            // btnEqualizer
            // 
            btnEqualizer.Dock = DockStyle.Top;
            btnEqualizer.FlatAppearance.BorderSize = 0;
            btnEqualizer.FlatStyle = FlatStyle.Flat;
            btnEqualizer.ForeColor = Color.Gainsboro;
            btnEqualizer.Location = new Point(0, 520);
            btnEqualizer.Name = "btnEqualizer";
            btnEqualizer.Padding = new Padding(10, 0, 0, 0);
            btnEqualizer.Size = new Size(233, 45);
            btnEqualizer.TabIndex = 5;
            btnEqualizer.Text = "Equalizer";
            btnEqualizer.TextAlign = ContentAlignment.MiddleLeft;
            btnEqualizer.UseVisualStyleBackColor = true;
            btnEqualizer.Click += btnEqualizer_Click;
            // 
            // panelPlaylistSubMenu
            // 
            panelPlaylistSubMenu.BackColor = Color.FromArgb(35, 32, 37);
            panelPlaylistSubMenu.Controls.Add(btnPmExportPlaylist);
            panelPlaylistSubMenu.Controls.Add(btnPmImportPlaylist);
            panelPlaylistSubMenu.Controls.Add(btnPmMyPlaylists);
            panelPlaylistSubMenu.Controls.Add(btnPmNewPlaylist);
            panelPlaylistSubMenu.Dock = DockStyle.Top;
            panelPlaylistSubMenu.Location = new Point(0, 355);
            panelPlaylistSubMenu.Name = "panelPlaylistSubMenu";
            panelPlaylistSubMenu.Size = new Size(233, 165);
            panelPlaylistSubMenu.TabIndex = 4;
            // 
            // btnPmExportPlaylist
            // 
            btnPmExportPlaylist.Dock = DockStyle.Top;
            btnPmExportPlaylist.FlatAppearance.BorderSize = 0;
            btnPmExportPlaylist.FlatStyle = FlatStyle.Flat;
            btnPmExportPlaylist.ForeColor = Color.LightGray;
            btnPmExportPlaylist.Location = new Point(0, 120);
            btnPmExportPlaylist.Name = "btnPmExportPlaylist";
            btnPmExportPlaylist.Padding = new Padding(35, 0, 0, 0);
            btnPmExportPlaylist.Size = new Size(233, 40);
            btnPmExportPlaylist.TabIndex = 3;
            btnPmExportPlaylist.Text = "Export";
            btnPmExportPlaylist.TextAlign = ContentAlignment.MiddleLeft;
            btnPmExportPlaylist.UseVisualStyleBackColor = true;
            btnPmExportPlaylist.Click += btnPmExportPlaylist_Click;
            // 
            // btnPmImportPlaylist
            // 
            btnPmImportPlaylist.Dock = DockStyle.Top;
            btnPmImportPlaylist.FlatAppearance.BorderSize = 0;
            btnPmImportPlaylist.FlatStyle = FlatStyle.Flat;
            btnPmImportPlaylist.ForeColor = Color.LightGray;
            btnPmImportPlaylist.Location = new Point(0, 80);
            btnPmImportPlaylist.Name = "btnPmImportPlaylist";
            btnPmImportPlaylist.Padding = new Padding(35, 0, 0, 0);
            btnPmImportPlaylist.Size = new Size(233, 40);
            btnPmImportPlaylist.TabIndex = 2;
            btnPmImportPlaylist.Text = "Import";
            btnPmImportPlaylist.TextAlign = ContentAlignment.MiddleLeft;
            btnPmImportPlaylist.UseVisualStyleBackColor = true;
            btnPmImportPlaylist.Click += btnPmImportPlaylist_Click;
            // 
            // btnPmMyPlaylists
            // 
            btnPmMyPlaylists.Dock = DockStyle.Top;
            btnPmMyPlaylists.FlatAppearance.BorderSize = 0;
            btnPmMyPlaylists.FlatStyle = FlatStyle.Flat;
            btnPmMyPlaylists.ForeColor = Color.LightGray;
            btnPmMyPlaylists.Location = new Point(0, 40);
            btnPmMyPlaylists.Name = "btnPmMyPlaylists";
            btnPmMyPlaylists.Padding = new Padding(35, 0, 0, 0);
            btnPmMyPlaylists.Size = new Size(233, 40);
            btnPmMyPlaylists.TabIndex = 1;
            btnPmMyPlaylists.Text = "My Playlists";
            btnPmMyPlaylists.TextAlign = ContentAlignment.MiddleLeft;
            btnPmMyPlaylists.UseVisualStyleBackColor = true;
            btnPmMyPlaylists.Click += btnPmMyPlaylists_Click;
            // 
            // btnPmNewPlaylist
            // 
            btnPmNewPlaylist.Dock = DockStyle.Top;
            btnPmNewPlaylist.FlatAppearance.BorderSize = 0;
            btnPmNewPlaylist.FlatStyle = FlatStyle.Flat;
            btnPmNewPlaylist.ForeColor = Color.LightGray;
            btnPmNewPlaylist.Location = new Point(0, 0);
            btnPmNewPlaylist.Name = "btnPmNewPlaylist";
            btnPmNewPlaylist.Padding = new Padding(35, 0, 0, 0);
            btnPmNewPlaylist.Size = new Size(233, 40);
            btnPmNewPlaylist.TabIndex = 0;
            btnPmNewPlaylist.Text = "New Playlist";
            btnPmNewPlaylist.TextAlign = ContentAlignment.MiddleLeft;
            btnPmNewPlaylist.UseVisualStyleBackColor = true;
            btnPmNewPlaylist.Click += btnPmNewPlaylist_Click;
            // 
            // btnPlaylist
            // 
            btnPlaylist.Dock = DockStyle.Top;
            btnPlaylist.FlatAppearance.BorderSize = 0;
            btnPlaylist.FlatStyle = FlatStyle.Flat;
            btnPlaylist.ForeColor = Color.Gainsboro;
            btnPlaylist.Location = new Point(0, 310);
            btnPlaylist.Name = "btnPlaylist";
            btnPlaylist.Padding = new Padding(10, 0, 0, 0);
            btnPlaylist.Size = new Size(233, 45);
            btnPlaylist.TabIndex = 3;
            btnPlaylist.Text = "Playlist Management";
            btnPlaylist.TextAlign = ContentAlignment.MiddleLeft;
            btnPlaylist.UseVisualStyleBackColor = true;
            btnPlaylist.Click += btnPlaylist_Click;
            // 
            // panelMediaSubMenu
            // 
            panelMediaSubMenu.BackColor = Color.FromArgb(35, 32, 37);
            panelMediaSubMenu.Controls.Add(btnMediaAlbumsAndArtists);
            panelMediaSubMenu.Controls.Add(btnMediaAllMedia);
            panelMediaSubMenu.Controls.Add(btnMediaFavorites);
            panelMediaSubMenu.Controls.Add(btnMediaRecently);
            panelMediaSubMenu.Dock = DockStyle.Top;
            panelMediaSubMenu.Location = new Point(0, 145);
            panelMediaSubMenu.Name = "panelMediaSubMenu";
            panelMediaSubMenu.Size = new Size(233, 165);
            panelMediaSubMenu.TabIndex = 2;
            // 
            // btnMediaAlbumsAndArtists
            // 
            btnMediaAlbumsAndArtists.Dock = DockStyle.Top;
            btnMediaAlbumsAndArtists.FlatAppearance.BorderSize = 0;
            btnMediaAlbumsAndArtists.FlatStyle = FlatStyle.Flat;
            btnMediaAlbumsAndArtists.ForeColor = Color.LightGray;
            btnMediaAlbumsAndArtists.Location = new Point(0, 120);
            btnMediaAlbumsAndArtists.Name = "btnMediaAlbumsAndArtists";
            btnMediaAlbumsAndArtists.Padding = new Padding(35, 0, 0, 0);
            btnMediaAlbumsAndArtists.Size = new Size(233, 40);
            btnMediaAlbumsAndArtists.TabIndex = 3;
            btnMediaAlbumsAndArtists.Text = "Albums / Artists";
            btnMediaAlbumsAndArtists.TextAlign = ContentAlignment.MiddleLeft;
            btnMediaAlbumsAndArtists.UseVisualStyleBackColor = true;
            btnMediaAlbumsAndArtists.Click += btnMediaAlbumsAndArtists_Click;
            // 
            // btnMediaAllMedia
            // 
            btnMediaAllMedia.Dock = DockStyle.Top;
            btnMediaAllMedia.FlatAppearance.BorderSize = 0;
            btnMediaAllMedia.FlatStyle = FlatStyle.Flat;
            btnMediaAllMedia.ForeColor = Color.LightGray;
            btnMediaAllMedia.Location = new Point(0, 80);
            btnMediaAllMedia.Name = "btnMediaAllMedia";
            btnMediaAllMedia.Padding = new Padding(35, 0, 0, 0);
            btnMediaAllMedia.Size = new Size(233, 40);
            btnMediaAllMedia.TabIndex = 2;
            btnMediaAllMedia.Text = "All Media";
            btnMediaAllMedia.TextAlign = ContentAlignment.MiddleLeft;
            btnMediaAllMedia.UseVisualStyleBackColor = true;
            btnMediaAllMedia.Click += btnMediaAllMedia_Click;
            // 
            // btnMediaFavorites
            // 
            btnMediaFavorites.Dock = DockStyle.Top;
            btnMediaFavorites.FlatAppearance.BorderSize = 0;
            btnMediaFavorites.FlatStyle = FlatStyle.Flat;
            btnMediaFavorites.ForeColor = Color.LightGray;
            btnMediaFavorites.Location = new Point(0, 40);
            btnMediaFavorites.Name = "btnMediaFavorites";
            btnMediaFavorites.Padding = new Padding(35, 0, 0, 0);
            btnMediaFavorites.Size = new Size(233, 40);
            btnMediaFavorites.TabIndex = 1;
            btnMediaFavorites.Text = "Favorites";
            btnMediaFavorites.TextAlign = ContentAlignment.MiddleLeft;
            btnMediaFavorites.UseVisualStyleBackColor = true;
            btnMediaFavorites.Click += btnMediaFavorites_Click;
            // 
            // btnMediaRecently
            // 
            btnMediaRecently.Dock = DockStyle.Top;
            btnMediaRecently.FlatAppearance.BorderSize = 0;
            btnMediaRecently.FlatStyle = FlatStyle.Flat;
            btnMediaRecently.ForeColor = Color.LightGray;
            btnMediaRecently.Location = new Point(0, 0);
            btnMediaRecently.Name = "btnMediaRecently";
            btnMediaRecently.Padding = new Padding(35, 0, 0, 0);
            btnMediaRecently.Size = new Size(233, 40);
            btnMediaRecently.TabIndex = 0;
            btnMediaRecently.Text = "Recently";
            btnMediaRecently.TextAlign = ContentAlignment.MiddleLeft;
            btnMediaRecently.UseVisualStyleBackColor = true;
            btnMediaRecently.Click += btnMediaRecently_Click;
            // 
            // btnMedia
            // 
            btnMedia.Dock = DockStyle.Top;
            btnMedia.FlatAppearance.BorderSize = 0;
            btnMedia.FlatStyle = FlatStyle.Flat;
            btnMedia.ForeColor = Color.Gainsboro;
            btnMedia.Location = new Point(0, 100);
            btnMedia.Name = "btnMedia";
            btnMedia.Padding = new Padding(10, 0, 0, 0);
            btnMedia.Size = new Size(233, 45);
            btnMedia.TabIndex = 1;
            btnMedia.Text = "Media";
            btnMedia.TextAlign = ContentAlignment.MiddleLeft;
            btnMedia.UseVisualStyleBackColor = true;
            btnMedia.Click += btnMedia_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(11, 7, 17);
            panelLogo.BackgroundImage = (Image)resources.GetObject("panelLogo.BackgroundImage");
            panelLogo.BackgroundImageLayout = ImageLayout.Zoom;
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Padding = new Padding(0, 10, 0, 10);
            panelLogo.Size = new Size(233, 100);
            panelLogo.TabIndex = 0;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.Location = new Point(0, 40);
            button3.Name = "button3";
            button3.Size = new Size(250, 40);
            button3.TabIndex = 1;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Top;
            button4.Location = new Point(0, 80);
            button4.Name = "button4";
            button4.Size = new Size(250, 40);
            button4.TabIndex = 2;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Dock = DockStyle.Top;
            button5.Location = new Point(0, 120);
            button5.Name = "button5";
            button5.Size = new Size(250, 40);
            button5.TabIndex = 3;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // panelPlayer
            // 
            panelPlayer.BackColor = Color.FromArgb(30, 30, 30);
            panelPlayer.Dock = DockStyle.Bottom;
            panelPlayer.Location = new Point(250, 461);
            panelPlayer.Name = "panelPlayer";
            panelPlayer.Size = new Size(684, 100);
            panelPlayer.TabIndex = 1;
            // 
            // panelChildForm
            // 
            panelChildForm.BackColor = Color.FromArgb(35, 35, 35);
            panelChildForm.Controls.Add(pictureBox1);
            panelChildForm.Dock = DockStyle.Fill;
            panelChildForm.Location = new Point(250, 0);
            panelChildForm.Name = "panelChildForm";
            panelChildForm.Size = new Size(684, 461);
            panelChildForm.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(106, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(454, 408);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 561);
            Controls.Add(panelChildForm);
            Controls.Add(panelPlayer);
            Controls.Add(panelSideMenu);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(950, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Media Player UI";
            panelSideMenu.ResumeLayout(false);
            panelToolsSubMenu.ResumeLayout(false);
            panelPlaylistSubMenu.ResumeLayout(false);
            panelMediaSubMenu.ResumeLayout(false);
            panelChildForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSideMenu;

        private Panel panelLogo;

        private Button btnMedia;

        private Panel panelMediaSubMenu;

        private Button button3;
        private Button button5;
        private Button button4;
        private Button btnMediaRecently;
        private Button btnMediaAlbumsAndArtists;

        private Panel panelPlaylistSubMenu;

        private Button btnMediaAllMedia;
        private Button btnMediaFavorites;
        private Button button15;

        private Panel panelChildForm; //views

        private Button btnPmExportPlaylist;
        private Button btnPmImportPlaylist;
        private Button btnPmMyPlaylists;
        private Button btnPmNewPlaylist;
        private Button btnPlaylist;
        private Button button13;
        private Button btnEqualizer;

        private Panel panelToolsSubMenu;

        private Button btnToolsConverter;
        private Button btnToolsSleepTimer;
        private Button btnToolsTagEditor;
        private Button btnToolsSettings;
        private Button btnTools;
        private Button btnHelp;

        private Panel panelPlayer;
        private PictureBox pictureBox1;
    }
}
