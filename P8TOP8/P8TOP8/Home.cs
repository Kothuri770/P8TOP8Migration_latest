namespace P8TOP8
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Windows.Forms;
    using P8TOP8.Logger;
    using P8TOP8.Properties;
    public partial class Home : Form
    {
        #region 
        private Boolean _dragging=false;
        private Point _start_point = new Point(0, 0);
        #endregion
        private int borderSize = 1;
        private Size formSize;
      
        public Home()
        {
            InitializeComponent();
            this.Padding = new Padding(borderSize);//Border size
            //this.BackColor = Color.FromArgb(98, 102, 244);//Border color
            //this.FormBorderStyle = FormBorderStyle.None; // Remove borders
            //Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 30, 30));
        }
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,     // x-coordinate of upper-left corner
            int nTopRect,      // y-coordinate of upper-left corner
            int nRightRect,    // x-coordinate of lower-right corner
            int nBottomRect,   // y-coordinate of lower-right corner
            int nWidthEllipse, // height of ellipse
            int nHeightEllipse  // width of ellipse
        );

        void allButtons_Click(object sender, EventArgs e)
        {
            Button senderBtn = sender as Button;
            senderBtn.ForeColor = Color.White; // set the fore color of the button
            senderBtn.BackColor = Color.FromArgb(0, 120, 215); // set the back color of the button
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        /// <summary>
        /// Home Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Home_Load(object sender, EventArgs e)
         {
            try
            {
               
                hedlbl.Text = "Content Extraction";
                Loading objLoading = new Loading();
                objLoading.Show();
                //pbConfigurations.BackgroundImage = Resources.Configurations;
                //pbPropertyMapping.BackgroundImage = Resources.Property_Mapping;
                //pbDataExtraction.BackgroundImage = Resources.Data_Extraction_selected;
                //pbDataMigration.BackgroundImage = Resources.Content_Migration;
                //pbReports.BackgroundImage = Resources.Reports;

                if (pnlUserControls.Controls.Count > 0)
                {
                    pnlUserControls.Controls.Clear();
                }
                DataMigration objDataMigration = new DataMigration();
                //DataExtraction objDataExtraction= new DataExtraction();
                pnlUserControls.Controls.Add(objDataMigration);
                objDataMigration.Dock = DockStyle.Fill; 

                pbDataExtraction.BackColor = Color.FromArgb(40, 40, 40);
                pbConfigurations.BackColor = Color.FromArgb(40, 40, 40);
                pbReports.BackColor = Color.FromArgb(40, 40, 40);
                pbDataMigration.BackColor = Color.FromArgb(0, 120, 215);
                pbPropertyMapping.BackColor = Color.FromArgb(40, 40, 40);
                pbDbMigration.BackColor = Color.FromArgb(40, 40, 40);
                objLoading.Close();
                objLoading = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "Home_Load", "Home", 1);
            }
        }
        /// <summary>
        /// Configurations click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbConfigurations_Click(object sender, EventArgs e)
        {
            try
            {
                hedlbl.Text = "Settings";
                //pbConfigurations.BackgroundImage = Resources.Configurations_selected;
                //pbPropertyMapping.BackgroundImage = Resources.Property_Mapping;
                //pbDataExtraction.BackgroundImage = Resources.Data_Extraction;
                //pbDataMigration.BackgroundImage = Resources.Content_Migration;
                //pbReports.BackgroundImage = Resources.Reports;

                if (pnlUserControls.Controls.Count > 0)
                {
                    pnlUserControls.Controls.Clear();
                }
                Loading objLoding = new Loading();
                objLoding.Show();
                Configurations objConfigurations = new Configurations();
                pnlUserControls.Controls.Add(objConfigurations);
                objConfigurations.Dock = DockStyle.Fill;
                pbDataExtraction.BackColor = Color.FromArgb(40, 40, 40);
                pbConfigurations.BackColor = Color.FromArgb(0, 120, 215);
                pbReports.BackColor = Color.FromArgb(40, 40, 40);
                pbDataMigration.BackColor = Color.FromArgb(40, 40, 40);
                pbPropertyMapping.BackColor = Color.FromArgb(40, 40, 40);
                pbDbMigration.BackColor = Color.FromArgb(40, 40, 40);
                objLoding.Close();
                objLoding = null;
                objConfigurations = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "pbConfigurations_Click", "Home", 1);
            }
        }
        /// <summary>
        /// Property Mapping 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbPropertyMapping_Click(object sender, EventArgs e)
        {
            try
            {
                hedlbl.Text = "Mapping";
                //pbConfigurations.BackgroundImage = Resources.Configurations;
                //pbPropertyMapping.BackgroundImage = Resources.Property_Mapping_selected;
                //pbDataExtraction.BackgroundImage = Resources.Data_Extraction;
                //pbDataMigration.BackgroundImage = Resources.Content_Migration;
                //pbReports.BackgroundImage = Resources.Reports;

                if (pnlUserControls.Controls.Count > 0)
                {
                    pnlUserControls.Controls.Clear();
                }
                Loading objLoading = new Loading();
                objLoading.Show();
                PropertyMap objPropertyMap = new PropertyMap();
                pnlUserControls.Controls.Add(objPropertyMap);
                objPropertyMap.Dock = DockStyle.Fill;
                pbDataExtraction.BackColor = Color.FromArgb(40, 40, 40);
                pbConfigurations.BackColor = Color.FromArgb(40, 40, 40);
                pbReports.BackColor = Color.FromArgb(40, 40, 40);
                pbDataMigration.BackColor = Color.FromArgb(40, 40, 40);
                pbPropertyMapping.BackColor = Color.FromArgb(0, 120, 215);
                pbDbMigration.BackColor = Color.FromArgb(40, 40, 40);
                objLoading.Close();
                objLoading = null;
                objPropertyMap = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "pbPropertyMapping_Click", "Home", 1);
            }
        }
        /// <summary>
        /// Data Extraction
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbDataExtraction_Click(object sender, EventArgs e)
        {
            try{
                hedlbl.Text = "Content Extraction";
                //pbConfigurations.BackgroundImage = Resources.Configurations;
                //pbPropertyMapping.BackgroundImage = Resources.Property_Mapping;
                //pbDataExtraction.BackgroundImage = Resources.Data_Extraction_selected;
                //pbDataMigration.BackgroundImage = Resources.Content_Migration;
                //pbReports.BackgroundImage = Resources.Reports;

                if (pnlUserControls.Controls.Count > 0)
            {
                pnlUserControls.Controls.Clear();
            }
            Loading objLoading = new Loading();
            objLoading.Show();
            DataExtraction objDataExtraction = new DataExtraction();
            pnlUserControls.Controls.Add(objDataExtraction);
                objDataExtraction.Dock = DockStyle.Fill;
                pbDataExtraction.BackColor = Color.FromArgb(0, 120, 215);
                pbConfigurations.BackColor = Color.FromArgb(40, 40, 40);
                pbReports.BackColor = Color.FromArgb(40, 40, 40);
                pbDataMigration.BackColor = Color.FromArgb(40, 40, 40);
                pbPropertyMapping.BackColor = Color.FromArgb(40, 40, 40);
                pbDbMigration.BackColor = Color.FromArgb(40, 40, 40);
                objLoading.Close();
            objLoading = null;
            objDataExtraction = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "pbDataExtraction_Click", "Home", 1);
            }
        }
        /// <summary>
        /// Data Migration
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbDataMigration_Click(object sender, EventArgs e)
        {
            try{
                hedlbl.Text = "Content Import";
            //pbConfigurations.BackgroundImage = Resources.Configurations;
            //pbPropertyMapping.BackgroundImage = Resources.Property_Mapping;
            //pbDataExtraction.BackgroundImage = Resources.Data_Extraction;
            //pbDataMigration.BackgroundImage = Resources.Content_Migration_selected;
            //pbReports.BackgroundImage = Resources.Reports;

            if (pnlUserControls.Controls.Count > 0)
            {
                pnlUserControls.Controls.Clear();
            }
            Loading objLoading = new Loading();
            objLoading.Show();
            DataMigration objDataMigration = new DataMigration();
            pnlUserControls.Controls.Add(objDataMigration);
                objDataMigration.Dock = DockStyle.Fill;
                pbDataExtraction.BackColor = Color.FromArgb(40, 40, 40);
                pbConfigurations.BackColor = Color.FromArgb(40, 40, 40);
                pbReports.BackColor = Color.FromArgb(40, 40, 40);
                pbDataMigration.BackColor = Color.FromArgb(0, 120, 215);
                pbPropertyMapping.BackColor = Color.FromArgb(40, 40, 40);
                pbDbMigration.BackColor = Color.FromArgb(40, 40, 40);
                objLoading.Close();
            objLoading = null;
            objDataMigration = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "pbDataMigration_Click", "Home", 1);
            }
        }
        /// <summary>
        /// Reports
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbReports_Click(object sender, EventArgs e)
        {
            try{
                hedlbl.Text= "Reconciliation";
            //pbConfigurations.BackgroundImage = Resources.Configurations;
            //pbPropertyMapping.BackgroundImage = Resources.Property_Mapping;
            //pbDataExtraction.BackgroundImage = Resources.Data_Extraction;
            //pbDataMigration.BackgroundImage = Resources.Content_Migration;
            //pbReports.BackgroundImage = Resources.Reports_selected;
            if (pnlUserControls.Controls.Count > 0)
            {
                pnlUserControls.Controls.Clear();
            }
            Loading objLoading = new Loading();
            objLoading.Show();
            ReconReports objReconReports = new ReconReports();
            pnlUserControls.Controls.Add(objReconReports);
                objReconReports.Dock = DockStyle.Fill;
                pbDataExtraction.BackColor = Color.FromArgb(40, 40, 40);
                pbConfigurations.BackColor = Color.FromArgb(40, 40, 40);
                pbReports.BackColor = Color.FromArgb(0, 120, 215);
                pbDataMigration.BackColor = Color.FromArgb(40, 40, 40);
                pbPropertyMapping.BackColor = Color.FromArgb(40, 40, 40);
                pbDbMigration.BackColor = Color.FromArgb(40, 40, 40);
                objLoading.Close();
            objLoading = null;
            objReconReports = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "pbReports_Click", "Home", 1);
            }
        }
        /// <summary>
        /// Database Import Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbDbMigration_Click(object sender, EventArgs e)
        {
            try
            {
                hedlbl.Text = "Database Import";
                if (pnlUserControls.Controls.Count > 0)
                {
                    pnlUserControls.Controls.Clear();
                }
                Loading objLoading = new Loading();
                objLoading.Show();
                DbMigration objDbMigration = new DbMigration();
                pnlUserControls.Controls.Add(objDbMigration);
                objDbMigration.Dock = DockStyle.Fill;
                pbDataExtraction.BackColor = Color.FromArgb(40, 40, 40);
                pbConfigurations.BackColor = Color.FromArgb(40, 40, 40);
                pbReports.BackColor = Color.FromArgb(40, 40, 40);
                pbDataMigration.BackColor = Color.FromArgb(40, 40, 40);
                pbPropertyMapping.BackColor = Color.FromArgb(40, 40, 40);
                pbDbMigration.BackColor = Color.FromArgb(0, 120, 215);
                objLoading.Close();
                objLoading = null;
                objDbMigration = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "pbDbMigration_Click", "Home", 1);
            }
        }
        /// <summary>
        /// Minimize
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        /// <summary>
        /// Close
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void pbClose_Click(object sender, EventArgs e)
        {
          string info= Convert.ToString(MessageBox.Show("Do you want to Close", "Data_Migration", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning));
            if(info=="OK")
            this.Close();
        }
        /// <summary>
        /// Home Mouse
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Home_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                _dragging = true;
                _start_point = new Point(e.X, e.Y);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :"+ex.Message, "Home_MouseDown", "Home", 1);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Home_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Home_MouseMove(object sender, MouseEventArgs e)
        {
            try{
                if(_dragging)
            {
             Point p = PointToScreen(e.Location);
             Location = new Point(p.X - this._start_point.X, p.Y - this._start_point.Y);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "Home_MouseMove", "Home", 1);
            }
        }

        private void closbtn_Click(object sender, EventArgs e)
        {
            string info = Convert.ToString(MessageBox.Show("Do you want to Close", "Data_Migration", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning));
            if (info == "OK")
                Application.Exit();
        }

        private void maxbtn_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                formSize = this.ClientSize;
                this.WindowState = FormWindowState.Normal;
            }
            else if (this.WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
                //this.Size = formSize;
            }
        }

        private void minbtn_Click(object sender, EventArgs e)
        {
            formSize = this.ClientSize;
            this.WindowState = FormWindowState.Minimized;
        }

        private void CollapseMenu()
        {
            if (this.listpanl.Width > 100) //Collapse menu
            {
                listpanl.Width = 70;
                pictureBox1.Visible = false;
                listbutn.Dock = DockStyle.Top;
                foreach (Button menuButton in listpanl.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(0);
                }
            }
            else
            { //Expand menu
                listpanl.Width = 170;
                pictureBox1.Visible = true;
                listbutn.Dock = DockStyle.None;
                foreach (Button menuButton in listpanl.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.TopLeft;
                    menuButton.Padding = new Padding(10, 0, 0, 0);
                }
            }
        }
        private void listbutn_Click(object sender, EventArgs e)
        {
            CollapseMenu();
        }


        protected override void WndProc(ref Message m)
        {
            const int WM_NCCALCSIZE = 0x0083;//Standar Title Bar - Snap Window
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020; //Minimize form (Before)
            const int SC_RESTORE = 0xF120; //Restore form (Before)
            const int WM_NCHITTEST = 0x0084;//Win32, Mouse Input Notification: Determine what part of the window corresponds to a point, allows to resize the form.
            const int resizeAreaSize = 10;
            #region Form Resize
            // Resize/WM_NCHITTEST values
            const int HTCLIENT = 1; //Represents the client area of the window
            const int HTLEFT = 10;  //Left border of a window, allows resize horizontally to the left
            const int HTRIGHT = 11; //Right border of a window, allows resize horizontally to the right
            const int HTTOP = 12;   //Upper-horizontal border of a window, allows resize vertically up
            const int HTTOPLEFT = 13;//Upper-left corner of a window border, allows resize diagonally to the left
            const int HTTOPRIGHT = 14;//Upper-right corner of a window border, allows resize diagonally to the right
            const int HTBOTTOM = 15; //Lower-horizontal border of a window, allows resize vertically down
            const int HTBOTTOMLEFT = 16;//Lower-left corner of a window border, allows resize diagonally to the left
            const int HTBOTTOMRIGHT = 17;//Lower-right corner of a window border, allows resize diagonally to the right
            ///<Doc> More Information: https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest </Doc>
            if (m.Msg == WM_NCHITTEST)
            { //If the windows m is WM_NCHITTEST
                base.WndProc(ref m);
                if (this.WindowState == FormWindowState.Normal)//Resize the form if it is in normal state
                {
                    if ((int)m.Result == HTCLIENT)//If the result of the m (mouse pointer) is in the client area of the window
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32()); //Gets screen point coordinates(X and Y coordinate of the pointer)                           
                        Point clientPoint = this.PointToClient(screenPoint); //Computes the location of the screen point into client coordinates                          
                        if (clientPoint.Y <= resizeAreaSize)//If the pointer is at the top of the form (within the resize area- X coordinate)
                        {
                            if (clientPoint.X <= resizeAreaSize) //If the pointer is at the coordinate X=0 or less than the resizing area(X=10) in 
                                m.Result = (IntPtr)HTTOPLEFT; //Resize diagonally to the left
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize))//If the pointer is at the coordinate X=11 or less than the width of the form(X=Form.Width-resizeArea)
                                m.Result = (IntPtr)HTTOP; //Resize vertically up
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTTOPRIGHT;
                        }
                        else if (clientPoint.Y <= (this.Size.Height - resizeAreaSize)) //If the pointer is inside the form at the Y coordinate(discounting the resize area size)
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize horizontally to the left
                                m.Result = (IntPtr)HTLEFT;
                            else if (clientPoint.X > (this.Width - resizeAreaSize))//Resize horizontally to the right
                                m.Result = (IntPtr)HTRIGHT;
                        }
                        else
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize diagonally to the left
                                m.Result = (IntPtr)HTBOTTOMLEFT;
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize)) //Resize vertically down
                                m.Result = (IntPtr)HTBOTTOM;
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTBOTTOMRIGHT;
                        }
                    }
                }
                return;
            }
            #endregion
            //Remove border and keep snap window
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }
            //Keep form size when it is minimized and restored. Since the form is resized because it takes into account the size of the title bar and borders.
            if (m.Msg == WM_SYSCOMMAND)
            {
                /// <see cref="https://docs.microsoft.com/en-us/windows/win32/menurc/wm-syscommand"/>
                /// Quote:
                /// In WM_SYSCOMMAND messages, the four low - order bits of the wParam parameter 
                /// are used internally by the system.To obtain the correct result when testing 
                /// the value of wParam, an application must combine the value 0xFFF0 with the 
                /// wParam value by using the bitwise AND operator.
                int wParam = (m.WParam.ToInt32() & 0xFFF0);
                if (wParam == SC_MINIMIZE)  //Before
                    formSize = this.ClientSize;
                if (wParam == SC_RESTORE)// Restored form(Before)
                    this.Size = formSize;
            }
            base.WndProc(ref m);
        }

        private void toppanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

    }
}
