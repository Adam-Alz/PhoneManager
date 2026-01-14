using PhoneManager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneManager.View
{
    public partial class FormAdd : Form
    {
        private Telephone telephone;
        private Form1 parentForm;
        public FormAdd(Telephone tel, Form1 parent)
        {
            InitializeComponent();

            telephone = tel;
            parentForm = parent;
        }
    }
}
