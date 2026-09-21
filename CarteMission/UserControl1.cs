using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisualMission;

namespace CarteMission
{
    public partial class ucoCarteMission: UserControl
    {
        private string _nomRecus;
        private int _numRecus;

        private int m_num;

        public ucoCarteMission()
        {
            InitializeComponent();
        }

        public ucoCarteMission(int num,string planet, string budget, string dateDeb, string dateFin, string chef)
        {
            InitializeComponent();
            lblMission.Text = planet + num;
            lblBudget.Text = budget;
            lblChefMission.Text = chef;
            lblDateDebut.Text = dateDeb;
            lblDateFin.Text = dateFin;
            m_num = num;
            _nomRecus = planet;
            _numRecus = num;

            string cheminImage = @"img\" + _nomRecus + ".jpg";
            string cheminErreur = @"img\Error.png";

            if (System.IO.File.Exists(cheminImage))
            {
                try
                {
                    pboPlanet.Image = Image.FromFile(cheminImage);
                }
                catch (Exception)
                {
                    pboPlanet.Image = Image.FromFile(cheminErreur);
                }
            }
        }

        private void ucoCarteMission_Load(object sender, EventArgs e)
        {
            
        }

        private void ucoCarteMission_Click(object sender, EventArgs e)
        {
            formMission newMission = new formMission(_nomRecus, _numRecus);
            newMission.ShowDialog();
        }



        private void ucoCarteMission_Click_1(object sender, EventArgs e)
        {

        }
    }
}
