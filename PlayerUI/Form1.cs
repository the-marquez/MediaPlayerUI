using PlayerUI.Views;

namespace PlayerUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            customizeDesign();
        }

        #region SubMenu Design and Functionality

        private void customizeDesign()
        {
            panelMediaSubMenu.Visible = false;
            panelPlaylistSubMenu.Visible = false;
            panelToolsSubMenu.Visible = false;
        }

        private void hideSubMenu()
        {
            if (panelMediaSubMenu.Visible == true)
                panelMediaSubMenu.Visible = false;
            if (panelPlaylistSubMenu.Visible == true)
                panelPlaylistSubMenu.Visible = false;
            if (panelToolsSubMenu.Visible == true)
                panelToolsSubMenu.Visible = false;
        }

        private void showSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                hideSubMenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        #endregion

        #region Media SubMenu

        private void btnMedia_Click(object sender, EventArgs e)
        {
            showSubMenu(panelMediaSubMenu);
        }

        private void btnMediaRecently_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnMediaFavorites_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnMediaAllMedia_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnMediaAlbumsAndArtists_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        #endregion

        #region Playlist SubMenu
        private void btnPlaylist_Click(object sender, EventArgs e)
        {
            showSubMenu(panelPlaylistSubMenu);
        }

        private void btnPmNewPlaylist_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnPmMyPlaylists_Click(object sender, EventArgs e)
        {
            openChildForm(new PlaylistForm());
            hideSubMenu();
        }

        private void btnPmImportPlaylist_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnPmExportPlaylist_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        #endregion

        #region Equalizer Function
        private void btnEqualizer_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        #endregion

        #region Tools SubMenu
        private void btnTools_Click(object sender, EventArgs e)
        {
            showSubMenu(panelToolsSubMenu);
        }

        private void btnToolsSettings_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnToolsTagEditor_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnToolsSleepTimer_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        private void btnToolsConverter_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        #endregion

        #region Help Function
        private void btnHelp_Click(object sender, EventArgs e)
        {
            hideSubMenu();
        }

        #endregion

        #region Open Child Form

        private Form activeForm = null;

        private void openChildForm(Form childForm)
        {
            if(activeForm != null)
                activeForm.Close();

            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelChildForm.Controls.Add(childForm);
            panelChildForm.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        #endregion

    }
} 
