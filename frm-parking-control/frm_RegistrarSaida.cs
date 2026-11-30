using back_parking_control.Data.Repository;
using back_parking_control.Model.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frm_parking_control
{
    public partial class frm_RegistrarSaida : Form
    {
        private string numVaga;
        private int idVaga;

        public frm_RegistrarSaida()
        {
            InitializeComponent();
        }

        public frm_RegistrarSaida(string numVaga, int idVaga) : this() 
        {
            this.numVaga = numVaga;
            this.idVaga = idVaga;
        }

        private void frm_RegistrarSaida_Load(object sender, EventArgs e)
        {

        }
    }
}
